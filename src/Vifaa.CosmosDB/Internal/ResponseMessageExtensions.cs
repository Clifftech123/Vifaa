namespace Vifaa.CosmosDB.Internal;

/// <summary>Turns a failed stream response into the same exception as the typed operations throw.</summary>
internal static class ResponseMessageExtensions {
    internal static async Task<bool> EnsureSuccessAsync(this Task<ResponseMessage> request) {
        using var response = await request.ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return true;
    }
}
