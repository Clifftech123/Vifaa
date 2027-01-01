using System.Text.RegularExpressions;

namespace Vifaa.NotificationHubs.Internal;

/// <summary>
/// Checks tags and tag expressions against the rules of Notification Hubs. They travel in a request header.
/// https://learn.microsoft.com/azure/notification-hubs/notification-hubs-tags-segment-push-message
/// </summary>
internal static class NotificationHubsTagExpressions {
    private const int MaxTagLength = 120;
    private const int MaxTagsWithOnlyOr = 20;
    private const int MaxTagsWithOnlyAnd = 10;
    private const int MaxTagsOtherwise = 6;

    // Far more than the limits above need. They keep a hostile expression from exhausting the stack.
    private const int MaxExpressionLength = 4000;
    private const int MaxDepth = 32;

    private const string PlainTag = @"[A-Za-z0-9_@#.:\-]+";

    // The tags the service adds to installations.
    private const string SystemTag = @"\$(?:InstallationId|UserId):\{[A-Za-z0-9_@#.:=\-]+\}";

    private static readonly Regex s_tag = new(@"\A(?:" + SystemTag + "|" + PlainTag + @")\z", RegexOptions.CultureInvariant);

    private static readonly Regex s_token = new(@"\G *(&&|\|\||!|\(|\)|" + SystemTag + "|" + PlainTag + ")", RegexOptions.CultureInvariant);

    /// <summary>Turns a set of tags into the expression that reaches a device with any of them.</summary>
    internal static string FromTags(IEnumerable<string> tags, string name) {
        if (tags == null) throw new ArgumentNullException(name);
        var list = new List<string>();
        foreach (var tag in tags) {
            if (tag == null || tag.Length > MaxTagLength || !s_tag.IsMatch(tag))
                throw new ArgumentException(
                    "A tag has up to 120 letters, numbers and the characters _ @ # . : -, or is $InstallationId:{...} or $UserId:{...}.", name);
            list.Add(tag);
            if (list.Count > MaxTagsWithOnlyOr)
                throw new ArgumentException("One notification can target at most 20 tags.", name);
        }

        if (list.Count == 0) throw new ArgumentException("Set at least one tag.", name);
        return string.Join(" || ", list);
    }

    /// <summary>Requires an expression of tags, &amp;&amp;, ||, ! and parentheses within the limits of the service.</summary>
    internal static void RequireTag(string tag, string name) {
        if (tag == null || tag.Length > MaxTagLength || !s_tag.IsMatch(tag))
            throw new ArgumentException(
                "A tag has up to 120 letters, numbers and the characters _ @ # . : -, or is $InstallationId:{...} or $UserId:{...}.", name);
    }

    internal static void Require(string tagExpression, string name) {
        Guard.NotBlank(tagExpression, name);
        if (tagExpression.Length > MaxExpressionLength)
            throw new ArgumentException("The tag expression is too long.", name);

        var expression = tagExpression.TrimEnd(' ');
        var position = 0;
        var depth = 0;
        var tags = 0;
        var and = false;
        var or = false;
        var not = false;
        var expectsOperand = true;
        // The number of ! in a row.
        var negations = 0;

        while (position < expression.Length) {
            var match = s_token.Match(expression, position);
            if (!match.Success) throw Malformed(name);
            position = match.Index + match.Length;
            var token = match.Groups[1].Value;

            if (expectsOperand) {
                if (token == "!") {
                    not = true;
                    if (++negations > MaxDepth) throw Malformed(name);
                }
                else if (token == "(") {
                    negations = 0;
                    if (++depth > MaxDepth) throw Malformed(name);
                }
                else if (token is "&&" or "||" or ")") {
                    throw Malformed(name);
                }
                else {
                    if (token.Length > MaxTagLength) throw Malformed(name);
                    tags++;
                    negations = 0;
                    expectsOperand = false;
                }
            }
            else if (token is "&&" or "||") {
                and |= token == "&&";
                or |= token == "||";
                expectsOperand = true;
            }
            else if (token == ")" && depth > 0) {
                depth--;
            }
            else {
                throw Malformed(name);
            }
        }

        if (expectsOperand || depth != 0) throw Malformed(name);

        var limit = or && !and && !not ? MaxTagsWithOnlyOr : and && !or ? MaxTagsWithOnlyAnd : MaxTagsOtherwise;
        if (tags > limit)
            throw new ArgumentException(
                "A tag expression can use 20 tags with only ||, 10 with && and no ||, and 6 otherwise.", name);
    }

    private static ArgumentException Malformed(string name) =>
        new("The tag expression is not valid. Combine tags of up to 120 characters with &&, ||, ! and parentheses.", name);
}
