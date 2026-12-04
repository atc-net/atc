namespace Atc.Factories;

/// <summary>
/// Provides factory methods for creating instances of <see cref="IAsyncEnumerable{T}"/>.
/// </summary>
public static class AsyncEnumerableFactory
{
    /// <summary>
    /// Returns an empty <see cref="IAsyncEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <returns>An empty <see cref="IAsyncEnumerable{T}"/>.</returns>
    public static IAsyncEnumerable<T> Empty<T>()
        => EmptyAsyncEnumerable<T>.Instance;

    private static class EmptyAsyncEnumerable<T>
    {
        internal static readonly IAsyncEnumerable<T> Instance = CreateEmpty();

        private static async IAsyncEnumerable<T> CreateEmpty()
        {
            await Task.CompletedTask.ConfigureAwait(false);
            yield break;
        }
    }

    /// <summary>
    /// Converts a single item into an <see cref="IAsyncEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the item.</typeparam>
    /// <param name="item">The item to convert.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous iteration.</param>
    /// <returns>An <see cref="IAsyncEnumerable{T}"/> containing the single item.</returns>
    public static async IAsyncEnumerable<T> FromSingleItem<T>(
        T item,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        yield return item;
        await Task.CompletedTask;
    }

    /// <summary>
    /// Wraps an array of items as an <see cref="IAsyncEnumerable{T}"/>, yielding each item in order.
    /// </summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    /// <param name="items">The items to yield.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous iteration; checked before each item is yielded.</param>
    /// <returns>An <see cref="IAsyncEnumerable{T}"/> that yields each element of <paramref name="items"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="items"/> is <see langword="null"/>.</exception>
    public static IAsyncEnumerable<T> FromItems<T>(
        T[] items,
        CancellationToken cancellationToken = default)
    {
        if (items is null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        return FromItemsCore(items, cancellationToken);
    }

    /// <summary>
    /// Wraps an <see cref="IEnumerable{T}"/> as an <see cref="IAsyncEnumerable{T}"/>, yielding each element in order.
    /// </summary>
    /// <typeparam name="T">The type of the elements.</typeparam>
    /// <param name="source">The synchronous sequence to wrap.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous iteration; checked before each element is yielded.</param>
    /// <returns>An <see cref="IAsyncEnumerable{T}"/> that yields each element of <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/>.</exception>
    public static IAsyncEnumerable<T> FromEnumerable<T>(
        IEnumerable<T> source,
        CancellationToken cancellationToken = default)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return FromEnumerableCore(source, cancellationToken);
    }

    /// <summary>
    /// Creates an <see cref="IAsyncEnumerable{T}"/> that awaits the specified task and yields its result as a single element.
    /// </summary>
    /// <typeparam name="T">The type of the task result.</typeparam>
    /// <param name="task">The task whose result will be yielded.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation before the task is awaited.</param>
    /// <returns>An <see cref="IAsyncEnumerable{T}"/> that yields the single result of <paramref name="task"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="task"/> is <see langword="null"/>.</exception>
    public static IAsyncEnumerable<T> FromTask<T>(
        Task<T> task,
        CancellationToken cancellationToken = default)
    {
        if (task is null)
        {
            throw new ArgumentNullException(nameof(task));
        }

        return FromTaskCore(task, cancellationToken);
    }

    /// <summary>
    /// Creates an <see cref="IAsyncEnumerable{T}"/> that throws the specified exception when it is enumerated,
    /// e.g. to test how a consumer handles a stream that fails.
    /// </summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="exception">The exception to throw on the first <c>MoveNextAsync</c>.</param>
    /// <returns>An <see cref="IAsyncEnumerable{T}"/> that yields nothing and throws <paramref name="exception"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <see langword="null"/>.</exception>
    public static IAsyncEnumerable<T> FromException<T>(Exception exception)
    {
        if (exception is null)
        {
            throw new ArgumentNullException(nameof(exception));
        }

        return FromExceptionCore<T>(exception);
    }

    /// <summary>
    /// Turns an API that returns numbered pages into one stream of items: fetches the first page, yields its items,
    /// and fetches the next page while <paramref name="hasNextPage"/> says there is one.
    /// </summary>
    /// <remarks>
    /// Pages are fetched one at a time, only when the consumer asks for more items.
    /// </remarks>
    /// <typeparam name="TPage">The type of a page returned by the API.</typeparam>
    /// <typeparam name="TItem">The type of the items on a page.</typeparam>
    /// <param name="fetchPage">Fetches the page with the given number.</param>
    /// <param name="getItems">Returns the items on a page.</param>
    /// <param name="hasNextPage">Given a page and its number, returns whether there is a page after it; for example <c>(page, number) =&gt; number + 1 &lt; page.TotalPages</c>.</param>
    /// <param name="firstPage">The number of the first page; 0 by default, use 1 for APIs that count from one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items of all pages, in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fetchPage"/>, <paramref name="getItems"/> or <paramref name="hasNextPage"/> is <see langword="null"/>.</exception>
    public static IAsyncEnumerable<TItem> FromPages<TPage, TItem>(
        Func<int, CancellationToken, Task<TPage>> fetchPage,
        Func<TPage, IEnumerable<TItem>> getItems,
        Func<TPage, int, bool> hasNextPage,
        int firstPage = 0,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fetchPage);
        ArgumentNullException.ThrowIfNull(getItems);
        ArgumentNullException.ThrowIfNull(hasNextPage);

        return FromPagesCore(fetchPage, getItems, hasNextPage, firstPage, cancellationToken);
    }

    /// <summary>
    /// Turns an API that pages with continuation tokens into one stream of items: fetches the first page with a
    /// <see langword="null"/> token, yields its items, and fetches the next page with the page's continuation token
    /// until a page has none.
    /// </summary>
    /// <remarks>
    /// Pages are fetched one at a time, only when the consumer asks for more items.
    /// </remarks>
    /// <typeparam name="TPage">The type of a page returned by the API.</typeparam>
    /// <typeparam name="TItem">The type of the items on a page.</typeparam>
    /// <param name="fetchPage">Fetches the page for a continuation token; <see langword="null"/> for the first page.</param>
    /// <param name="getItems">Returns the items on a page.</param>
    /// <param name="getContinuationToken">Returns a page's continuation token; <see langword="null"/> or empty on the last page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items of all pages, in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fetchPage"/>, <paramref name="getItems"/> or <paramref name="getContinuationToken"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">While enumerating: a page returned the token it was fetched with, which would never end.</exception>
    public static IAsyncEnumerable<TItem> FromContinuationPages<TPage, TItem>(
        Func<string?, CancellationToken, Task<TPage>> fetchPage,
        Func<TPage, IEnumerable<TItem>> getItems,
        Func<TPage, string?> getContinuationToken,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fetchPage);
        ArgumentNullException.ThrowIfNull(getItems);
        ArgumentNullException.ThrowIfNull(getContinuationToken);

        return FromContinuationPagesCore(fetchPage, getItems, getContinuationToken, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "Generic element type only.")]
    private static async IAsyncEnumerable<T> FromExceptionCore<T>(
        Exception exception)
    {
        await Task.CompletedTask;
        throw exception;
#pragma warning disable CS0162 // Unreachable code: needed to make this an async iterator.
        yield break;
#pragma warning restore CS0162
    }

    private static async IAsyncEnumerable<T> FromItemsCore<T>(
        T[] items,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        foreach (var item in items)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return item;
        }

        await Task.CompletedTask;
    }

    private static async IAsyncEnumerable<T> FromEnumerableCore<T>(
        IEnumerable<T> source,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        foreach (var item in source)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return item;
        }

        await Task.CompletedTask;
    }

    private static async IAsyncEnumerable<TItem> FromPagesCore<TPage, TItem>(
        Func<int, CancellationToken, Task<TPage>> fetchPage,
        Func<TPage, IEnumerable<TItem>> getItems,
        Func<TPage, int, bool> hasNextPage,
        int firstPage,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var pageNumber = firstPage;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var page = await fetchPage(pageNumber, cancellationToken).ConfigureAwait(false);
            foreach (var item in getItems(page))
            {
                yield return item;
            }

            if (!hasNextPage(page, pageNumber))
            {
                yield break;
            }

            pageNumber++;
        }
    }

    private static async IAsyncEnumerable<TItem> FromContinuationPagesCore<TPage, TItem>(
        Func<string?, CancellationToken, Task<TPage>> fetchPage,
        Func<TPage, IEnumerable<TItem>> getItems,
        Func<TPage, string?> getContinuationToken,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        string? continuationToken = null;

        do
        {
            cancellationToken.ThrowIfCancellationRequested();
            var page = await fetchPage(continuationToken, cancellationToken).ConfigureAwait(false);
            foreach (var item in getItems(page))
            {
                yield return item;
            }

            var nextToken = getContinuationToken(page);
            if (nextToken is not null &&
                string.Equals(nextToken, continuationToken, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("The page returned the same continuation token it was fetched with, so paging would never end.");
            }

            continuationToken = nextToken;
        }
        while (!string.IsNullOrEmpty(continuationToken));
    }

    private static async IAsyncEnumerable<T> FromTaskCore<T>(
        Task<T> task,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

#if NET
        yield return await task.WaitAsync(cancellationToken).ConfigureAwait(false);
#else
        if (!task.IsCompleted && cancellationToken.CanBeCanceled)
        {
            var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using (cancellationToken.Register(() => cancelled.TrySetResult(true)))
            {
                if (await Task.WhenAny(task, cancelled.Task).ConfigureAwait(false) != task)
                {
                    throw new OperationCanceledException(cancellationToken);
                }
            }
        }

        yield return await task.ConfigureAwait(false);
#endif
    }
}