namespace Vifaa.ManagedRedis.Internal;

/// <summary>Adds cancellation to waiting for a task that cannot be cancelled itself.</summary>
internal static class RedisTaskExtensions {
    /// <summary>
    /// Waits for <paramref name="task"/> until <paramref name="cancellationToken"/> is cancelled. The task then goes
    /// on without the caller. Task.WaitAsync does the same, but .NET Standard 2.1 does not have it.
    /// </summary>
    internal static async Task<T> WaitForAsync<T>(this Task<T> task, CancellationToken cancellationToken) {
        if (!task.IsCompleted && cancellationToken.CanBeCanceled) {
            var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using (cancellationToken.Register(state => ((TaskCompletionSource<bool>)state!).TrySetResult(true), cancelled))
                if (await Task.WhenAny(task, cancelled.Task).ConfigureAwait(false) != task) {
                    // Nobody waits for the task any more, so its failure is looked at here.
                    _ = task.ContinueWith(abandoned => _ = abandoned.Exception, CancellationToken.None,
                        TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
                    throw new OperationCanceledException(cancellationToken);
                }
        }
        return await task.ConfigureAwait(false);
    }
}
