namespace Vifaa.ServiceBus;

public partial class ServiceBusManagementClient {
    /// <inheritdoc/>
    public Task<RuleProperties> CreateRuleAsync(string topicName, string subscriptionName, CreateRuleOptions options, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        if (options == null) throw new ArgumentNullException(nameof(options));
        return SendAsync(() => _administrationClient.CreateRuleAsync(topicName, subscriptionName, options, cancellationToken),
            $"Failed to create rule '{options.Name}'.");
    }

    /// <inheritdoc/>
    public Task<bool> CreateRuleIfNotExistsAsync(string topicName, string subscriptionName, CreateRuleOptions options, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        if (options == null) throw new ArgumentNullException(nameof(options));
        return CreateIfNotExistsAsync(() => _administrationClient.CreateRuleAsync(topicName, subscriptionName, options, cancellationToken),
            $"Failed to create rule '{options.Name}'.");
    }

    /// <inheritdoc/>
    public Task<RuleProperties> GetRuleAsync(string topicName, string subscriptionName, string ruleName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        Guard.NotBlank(ruleName, nameof(ruleName));
        return SendAsync(() => _administrationClient.GetRuleAsync(topicName, subscriptionName, ruleName, cancellationToken),
            $"Failed to get rule '{ruleName}'.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<RuleProperties> GetRulesAsync(string topicName, string subscriptionName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return StreamAsync(_administrationClient.GetRulesAsync(topicName, subscriptionName, cancellationToken), "Failed to list rules.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RuleProperties> UpdateRuleAsync(string topicName, string subscriptionName, RuleProperties rule, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        if (rule == null) throw new ArgumentNullException(nameof(rule));
        return SendAsync(() => _administrationClient.UpdateRuleAsync(topicName, subscriptionName, rule, cancellationToken),
            $"Failed to update rule '{rule.Name}'.");
    }

    /// <inheritdoc/>
    public Task<bool> DeleteRuleAsync(string topicName, string subscriptionName, string ruleName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        Guard.NotBlank(ruleName, nameof(ruleName));
        return DeleteIfExistsAsync(() => _administrationClient.DeleteRuleAsync(topicName, subscriptionName, ruleName, cancellationToken),
            $"Failed to delete rule '{ruleName}'.");
    }

    /// <inheritdoc/>
    public Task<bool> RuleExistsAsync(string topicName, string subscriptionName, string ruleName, CancellationToken cancellationToken = default) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        Guard.NotBlank(ruleName, nameof(ruleName));
        return SendAsync(() => _administrationClient.RuleExistsAsync(topicName, subscriptionName, ruleName, cancellationToken),
            $"Failed to check whether rule '{ruleName}' exists.");
    }
}
