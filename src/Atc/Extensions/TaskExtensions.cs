// ReSharper disable AccessToDisposedClosure
// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="Task"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class TaskExtensions
{
    /// <param name="tasksToRun">The tasks to run.</param>
    extension(IEnumerable<Task> tasksToRun)
    {
        /// <summary>
        /// Starts the given tasks and waits for them to complete. This will run, at most, the specified number of tasks in parallel.
        /// <para>NOTE: If one of the given tasks has already been started, an exception will be thrown.</para>
        /// </summary>
        /// <param name="maxTasksToRunInParallel">The maximum number of tasks to run in parallel.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        public void StartAndWaitAllThrottled(
            int maxTasksToRunInParallel,
            CancellationToken cancellationToken = default)
        {
            StartAndWaitAllThrottled(tasksToRun, maxTasksToRunInParallel, -1, cancellationToken);
        }

        /// <summary>
        /// Starts the given tasks and waits for them to complete. This will run, at most, the specified number of tasks in parallel.
        /// <para>NOTE: If one of the given tasks has already been started, an exception will be thrown.</para>
        /// </summary>
        /// <param name="maxTasksToRunInParallel">The maximum number of tasks to run in parallel.</param>
        /// <param name="timeoutInMilliseconds">The maximum milliseconds we should allow the max tasks to run in parallel before allowing another task to start. Specify -1 to wait indefinitely.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        [SuppressMessage("Reliability", "CA2008:Do not create tasks without passing a TaskScheduler", Justification = "OK.")]
        public void StartAndWaitAllThrottled(
            int maxTasksToRunInParallel,
            int timeoutInMilliseconds,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(tasksToRun);

            if (maxTasksToRunInParallel < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxTasksToRunInParallel));
            }

            if (timeoutInMilliseconds is < -1 or 0)
            {
                throw new ArgumentOutOfRangeException(nameof(timeoutInMilliseconds));
            }

            // Convert to a list of tasks so that we don't enumerate over it multiple times needlessly.
            var tasks = tasksToRun.ToList();

            using var throttler = new SemaphoreSlim(maxTasksToRunInParallel);
            var postTaskTasks = new List<Task>();

            // Have each task notify the throttler when it completes so that it decrements the number of tasks currently running.
            tasks.ForEach(t => postTaskTasks.Add(t.ContinueWith(_ => throttler.Release(), cancellationToken)));

            // Start running each task.
            foreach (var task in tasks)
            {
                // Increment the number of tasks currently running and wait if too many are running.
                if (!throttler.Wait(timeoutInMilliseconds, cancellationToken))
                {
                    throw new TimeoutException($"Timed out after {timeoutInMilliseconds} ms waiting for a task slot to become available.");
                }

                cancellationToken.ThrowIfCancellationRequested();
                task.Start();
            }

            // Wait for all of the provided tasks to complete.
            // We wait on the list of "post" tasks instead of the original tasks, otherwise there is a potential race condition where the throttler's using block is exited
            // before some Tasks have had their "post" action completed, which references the throttler, resulting in an exception due to accessing a disposed object.
            Task.WaitAll(postTaskTasks.ToArray(), cancellationToken);
        }
    }

    /// <param name="task">The task to be forgotten.</param>
    extension(Task task)
    {
        /// <summary>
        /// Marks the provided task as 'forgotten', meaning its completion is intentionally unobserved.
        /// This method is used to explicitly denote that a task's result or exception is to be ignored.
        /// It should be used with caution, primarily in fire-and-forget scenarios where task exceptions are handled separately.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown if the task is null.</exception>
        public void Forget()
        {
            if (task is null)
            {
                throw new ArgumentNullException(nameof(task));
            }

            if (!task.IsCompleted || task.IsFaulted)
            {
                _ = ForgetAwaited(task);
            }
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    private static async Task ForgetAwaited(Task task)
    {
        try
        {
            await task.ConfigureAwait(false);
        }
        catch
        {
            // Nothing to do here
        }
    }
}