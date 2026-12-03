<div style='text-align: right'>

[References](Index.md)&nbsp;&nbsp;-&nbsp;&nbsp;[References extended](IndexExtended.md)
</div>

# Atc.Factories

<br />

## AsyncEnumerableFactory
Provides factory methods for creating instances of `System.Collections.Generic.IAsyncEnumerable`1`.

>```csharp
>public static class AsyncEnumerableFactory
>```

### Static Methods

#### Empty
>```csharp
>IAsyncEnumerable<T> Empty()
>```
><b>Summary:</b> Returns an empty `System.Collections.Generic.IAsyncEnumerable`1`.
>
><b>Returns:</b> An empty `System.Collections.Generic.IAsyncEnumerable`1`.
#### FromContinuationPages
>```csharp
>IAsyncEnumerable<TItem> FromContinuationPages(Func<string, CancellationToken, Task<TPage>> fetchPage, Func<TPage, IEnumerable<TItem>> getItems, Func<TPage, string> getContinuationToken, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Turns an API that pages with continuation tokens into one stream of items: fetches the first page with a <see langword="null" /> token, yields its items, and fetches the next page with the page's continuation token until a page has none.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fetchPage`&nbsp;&nbsp;-&nbsp;&nbsp;Fetches the page for a continuation token;  for the first page.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`getItems`&nbsp;&nbsp;-&nbsp;&nbsp;Returns the items on a page.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`getContinuationToken`&nbsp;&nbsp;-&nbsp;&nbsp;Returns a page's continuation token;  or empty on the last page.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;The cancellation token.<br />
>
><b>Returns:</b> The items of all pages, in order.
>
><b>Remarks:</b> Pages are fetched one at a time, only when the consumer asks for more items.
#### FromEnumerable
>```csharp
>IAsyncEnumerable<T> FromEnumerable(IEnumerable<T> source, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Wraps an `System.Collections.Generic.IEnumerable`1` as an `System.Collections.Generic.IAsyncEnumerable`1`, yielding each element in order.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`source`&nbsp;&nbsp;-&nbsp;&nbsp;The synchronous sequence to wrap.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous iteration; checked before each element is yielded.<br />
>
><b>Returns:</b> An `System.Collections.Generic.IAsyncEnumerable`1` that yields each element of `source`.
#### FromException
>```csharp
>IAsyncEnumerable<T> FromException(Exception exception)
>```
><b>Summary:</b> Creates an `System.Collections.Generic.IAsyncEnumerable`1` that throws the specified exception when it is enumerated, e.g. to test how a consumer handles a stream that fails.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`exception`&nbsp;&nbsp;-&nbsp;&nbsp;The exception to throw on the first MoveNextAsync.<br />
>
><b>Returns:</b> An `System.Collections.Generic.IAsyncEnumerable`1` that yields nothing and throws `exception`.
#### FromItems
>```csharp
>IAsyncEnumerable<T> FromItems(T[] items, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Wraps an array of items as an `System.Collections.Generic.IAsyncEnumerable`1`, yielding each item in order.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`items`&nbsp;&nbsp;-&nbsp;&nbsp;The items to yield.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous iteration; checked before each item is yielded.<br />
>
><b>Returns:</b> An `System.Collections.Generic.IAsyncEnumerable`1` that yields each element of `items`.
#### FromPages
>```csharp
>IAsyncEnumerable<TItem> FromPages(Func<int, CancellationToken, Task<TPage>> fetchPage, Func<TPage, IEnumerable<TItem>> getItems, Func<TPage, int, bool> hasNextPage, int firstPage = 0, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Turns an API that returns numbered pages into one stream of items: fetches the first page, yields its items, and fetches the next page while `hasNextPage` says there is one.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`fetchPage`&nbsp;&nbsp;-&nbsp;&nbsp;Fetches the page with the given number.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`getItems`&nbsp;&nbsp;-&nbsp;&nbsp;Returns the items on a page.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`hasNextPage`&nbsp;&nbsp;-&nbsp;&nbsp;Given a page and its number, returns whether there is a page after it; for example (page, number) => number + 1 < page.TotalPages.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`firstPage`&nbsp;&nbsp;-&nbsp;&nbsp;The number of the first page; 0 by default, use 1 for APIs that count from one.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;The cancellation token.<br />
>
><b>Returns:</b> The items of all pages, in order.
>
><b>Remarks:</b> Pages are fetched one at a time, only when the consumer asks for more items.
#### FromSingleItem
>```csharp
>IAsyncEnumerable<T> FromSingleItem(T item, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Converts a single item into an `System.Collections.Generic.IAsyncEnumerable`1`.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`item`&nbsp;&nbsp;-&nbsp;&nbsp;The item to convert.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous iteration.<br />
>
><b>Returns:</b> An `System.Collections.Generic.IAsyncEnumerable`1` containing the single item.
#### FromTask
>```csharp
>IAsyncEnumerable<T> FromTask(Task<T> task, CancellationToken cancellationToken = null)
>```
><b>Summary:</b> Creates an `System.Collections.Generic.IAsyncEnumerable`1` that awaits the specified task and yields its result as a single element.
>
><b>Parameters:</b><br>
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`task`&nbsp;&nbsp;-&nbsp;&nbsp;The task whose result will be yielded.<br />
>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;`cancellationToken`&nbsp;&nbsp;-&nbsp;&nbsp;A token to cancel the asynchronous operation before the task is awaited.<br />
>
><b>Returns:</b> An `System.Collections.Generic.IAsyncEnumerable`1` that yields the single result of `task`.
<hr /><div style='text-align: right'><i>Generated by MarkdownCodeDoc version 1.2</i></div>
