// ReSharper disable PossibleMultipleEnumeration
namespace Atc.Tests.Factories;

public class AsyncEnumerableFactoryTests
{
    [Fact]
    public async Task Empty_ReturnsEmptySequence()
    {
        // Arrange
        var result = new List<int>();

        // Act
        await foreach (var item in AsyncEnumerableFactory.Empty<int>())
        {
            result.Add(item);
        }

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task Empty_ReturnsEmptySequence_ForReferenceType()
    {
        // Arrange
        var result = new List<string>();

        // Act
        await foreach (var item in AsyncEnumerableFactory.Empty<string>())
        {
            result.Add(item);
        }

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task Empty_ReturnsEmptySequence_WhenEnumeratedMultipleTimes()
    {
        // Arrange & Act
        var emptyEnumerable = AsyncEnumerableFactory.Empty<int>();
        var firstResult = new List<int>();
        var secondResult = new List<int>();

        await foreach (var item in emptyEnumerable)
        {
            firstResult.Add(item);
        }

        await foreach (var item in emptyEnumerable)
        {
            secondResult.Add(item);
        }

        // Assert
        Assert.Empty(firstResult);
        Assert.Empty(secondResult);
    }

    [Fact]
    public async Task Empty_ReturnsEmptySequence_WithDifferentTypes()
    {
        // Arrange
        var intResult = new List<int>();

        // Act & Assert
        await foreach (var item in AsyncEnumerableFactory.Empty<int>())
        {
            intResult.Add(item);
        }

        var stringResult = new List<string>();

        await foreach (var item in AsyncEnumerableFactory.Empty<string>())
        {
            stringResult.Add(item);
        }

        var customTypeResult = new List<LogKeyValueItem>();

        await foreach (var item in AsyncEnumerableFactory.Empty<LogKeyValueItem>())
        {
            customTypeResult.Add(item);
        }

        Assert.Empty(intResult);
        Assert.Empty(stringResult);
        Assert.Empty(customTypeResult);
    }

    [Fact]
    public async Task FromSingleItem_ReturnsAsyncEnumerableWithSingleItem()
    {
        // Arrange
        const int item = 42;

        // Act
        var result = new List<int>();

        await foreach (var value in AsyncEnumerableFactory.FromSingleItem(item))
        {
            result.Add(value);
        }

        // Assert
        Assert.Single(result);
        Assert.Equal(item, result.First());
    }

    [Fact]
    public async Task FromSingleItem_ReturnsAsyncEnumerable_WithReferenceType()
    {
        // Arrange
        const string item = "TestString";

        // Act
        var result = new List<string>();

        await foreach (var value in AsyncEnumerableFactory.FromSingleItem(item))
        {
            result.Add(value);
        }

        // Assert
        Assert.Single(result);
        Assert.Equal(item, result.First());
    }

    [Fact]
    public async Task FromSingleItem_CanBeEnumeratedMultipleTimes()
    {
        // Arrange
        var item = 42;
        var asyncEnumerable = AsyncEnumerableFactory.FromSingleItem(item);

        // Act
        var firstEnumeration = new List<int>();

        await foreach (var value in asyncEnumerable)
        {
            firstEnumeration.Add(value);
        }

        var secondEnumeration = new List<int>();

        await foreach (var value in asyncEnumerable)
        {
            secondEnumeration.Add(value);
        }

        // Assert
        Assert.Single(firstEnumeration);
        Assert.Single(secondEnumeration);
        Assert.Equal(item, firstEnumeration.First());
        Assert.Equal(item, secondEnumeration.First());
    }

    [Fact]
    public async Task FromSingleItem_Cancelled_ThrowsOperationCanceledException()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var collected = new List<int>();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var item in AsyncEnumerableFactory.FromSingleItem(42).WithCancellation(cts.Token))
            {
                collected.Add(item);
            }
        });
    }

    [Fact]
    public async Task FromItems_ReturnsAllElements()
    {
        // Arrange
        var items = new[] { 1, 2, 3, 4, 5 };
        var result = new List<int>();

        // Act
        await foreach (var value in AsyncEnumerableFactory.FromItems(items))
        {
            result.Add(value);
        }

        // Assert
        Assert.Equal(items, result);
    }

    [Fact]
    public async Task FromItems_EmptyArray_ReturnsEmpty()
    {
        // Arrange
        var result = new List<int>();

        // Act
        await foreach (var value in AsyncEnumerableFactory.FromItems(Array.Empty<int>()))
        {
            result.Add(value);
        }

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task FromItems_Cancelled_ThrowsOperationCanceledException()
    {
        // Arrange
        var items = new[] { 1, 2, 3 };
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var collected = new List<int>();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var item in AsyncEnumerableFactory.FromItems(items).WithCancellation(cts.Token))
            {
                collected.Add(item);
            }
        });
    }

    [Fact]
    public async Task FromEnumerable_ReturnsAllElements()
    {
        // Arrange
        var source = new List<string> { "a", "b", "c" };
        var result = new List<string>();

        // Act
        await foreach (var value in AsyncEnumerableFactory.FromEnumerable(source))
        {
            result.Add(value);
        }

        // Assert
        Assert.Equal(source, result);
    }

    [Fact]
    public async Task FromEnumerable_Cancelled_ThrowsOperationCanceledException()
    {
        // Arrange
        var source = new[] { 1, 2, 3 };
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var collected = new List<int>();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var item in AsyncEnumerableFactory.FromEnumerable(source).WithCancellation(cts.Token))
            {
                collected.Add(item);
            }
        });
    }

    [Fact]
    public async Task FromException_ThrowsWhenEnumerated()
    {
        // Arrange
        var exception = new InvalidOperationException("Stream failed");
        var stream = AsyncEnumerableFactory.FromException<int>(exception);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await foreach (var unused in stream)
            {
                Assert.Fail("No items expected.");
            }
        });

        // Assert
        Assert.Same(exception, actual);
    }

    [Fact]
    public void FromException_ThrowsWhenTheExceptionIsNull()
        => Assert.Throws<ArgumentNullException>(() => AsyncEnumerableFactory.FromException<int>(null!));

    [Fact]
    public async Task FromTask_YieldsSingleResult()
    {
        // Arrange
        var task = Task.FromResult(42);

        // Act
        var result = new List<int>();

        await foreach (var value in AsyncEnumerableFactory.FromTask(task))
        {
            result.Add(value);
        }

        // Assert
        Assert.Single(result);
        Assert.Equal(42, result[0]);
    }

    [Fact]
    public async Task FromTask_CancelledWhileWaiting_StopsWaiting()
    {
        // Arrange
        var neverCompletes = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously).Task;
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        // Act
        var enumerate = Task.Run(
            async () =>
            {
                await foreach (var item in AsyncEnumerableFactory.FromTask(neverCompletes).WithCancellation(cts.Token))
                {
                    Assert.Fail($"Unexpected item {item}.");
                }
            },
            TestContext.Current.CancellationToken);

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => enumerate.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task FromTask_Cancelled_ThrowsOperationCanceledException()
    {
        // Arrange
        var task = Task.FromResult(42);
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var collected = new List<int>();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var item in AsyncEnumerableFactory.FromTask(task).WithCancellation(cts.Token))
            {
                collected.Add(item);
            }
        });
    }

    [Fact]
    public async Task FromPages_YieldsTheItemsOfEveryPage()
    {
        // Arrange
        var pages = new[] { new[] { 1, 2 }, new[] { 3, 4 }, new[] { 5 } };

        // Act
        var actual = await AsyncEnumerableFactory
            .FromPages(
                (pageNumber, _) => Task.FromResult(pages[pageNumber]),
                page => page,
                (_, pageNumber) => pageNumber + 1 < pages.Length)
            .ToListAsync();

        // Assert
        Assert.Equal([1, 2, 3, 4, 5], actual);
    }

    [Fact]
    public async Task FromPages_FirstPage_IsWhereNumberingStarts()
    {
        // Arrange
        var requested = new List<int>();

        // Act
        var actual = await AsyncEnumerableFactory
            .FromPages(
                (pageNumber, _) =>
                {
                    requested.Add(pageNumber);
                    return Task.FromResult(new[] { pageNumber * 10 });
                },
                page => page,
                (_, pageNumber) => pageNumber < 3,
                firstPage: 1)
            .ToListAsync();

        // Assert
        Assert.Equal([1, 2, 3], requested);
        Assert.Equal([10, 20, 30], actual);
    }

    [Fact]
    public async Task FromPages_FetchesPagesOnlyWhenNeeded()
    {
        // Arrange
        var fetches = 0;
        var items = AsyncEnumerableFactory.FromPages(
            (pageNumber, _) =>
            {
                fetches++;
                return Task.FromResult(new[] { pageNumber });
            },
            page => page,
            (_, _) => true);

        // Act
        await using var enumerator = items.GetAsyncEnumerator();
        await enumerator.MoveNextAsync();

        // Assert
        Assert.Equal(1, fetches);
    }

    [Fact]
    public void FromPages_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => AsyncEnumerableFactory.FromPages<int[], int>(null!, page => page, (_, _) => false));
        Assert.Throws<ArgumentNullException>(() => AsyncEnumerableFactory.FromPages<int[], int>((_, _) => Task.FromResult(Array.Empty<int>()), null!, (_, _) => false));
        Assert.Throws<ArgumentNullException>(() => AsyncEnumerableFactory.FromPages<int[], int>((_, _) => Task.FromResult(Array.Empty<int>()), page => page, null!));
    }

    [Fact]
    public async Task FromContinuationPages_FollowsTheTokensUntilThereIsNone()
    {
        // Arrange
        var pages = new Dictionary<string, (int[] Items, string? Next)>(StringComparer.Ordinal)
        {
            [string.Empty] = ([1, 2], "b"),
            ["b"] = ([3], "c"),
            ["c"] = ([4, 5], null),
        };
        var requested = new List<string?>();

        // Act
        var actual = await AsyncEnumerableFactory
            .FromContinuationPages(
                (token, _) =>
                {
                    requested.Add(token);
                    return Task.FromResult(pages[token ?? string.Empty]);
                },
                page => page.Items,
                page => page.Next)
            .ToListAsync();

        // Assert
        Assert.Equal([1, 2, 3, 4, 5], actual);
        Assert.Equal([null, "b", "c"], requested);
    }

    [Fact]
    public async Task FromContinuationPages_EmptyToken_EndsPaging()
    {
        // Act
        var actual = await AsyncEnumerableFactory
            .FromContinuationPages(
                (_, _) => Task.FromResult(new[] { 1 }),
                page => page,
                _ => string.Empty)
            .ToListAsync();

        // Assert
        Assert.Equal([1], actual);
    }

    [Fact]
    public Task FromContinuationPages_SameTokenAgain_Throws()
    {
        // Arrange
        var items = AsyncEnumerableFactory.FromContinuationPages(
            (_, _) => Task.FromResult(new[] { 1 }),
            page => page,
            _ => "same");

        // Act & Assert
        return Assert.ThrowsAsync<InvalidOperationException>(async () => await items.ToListAsync());
    }

    [Fact]
    public void FromContinuationPages_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => AsyncEnumerableFactory.FromContinuationPages<int[], int>(null!, page => page, _ => null));
        Assert.Throws<ArgumentNullException>(() => AsyncEnumerableFactory.FromContinuationPages<int[], int>((_, _) => Task.FromResult(Array.Empty<int>()), null!, _ => null));
        Assert.Throws<ArgumentNullException>(() => AsyncEnumerableFactory.FromContinuationPages<int[], int>((_, _) => Task.FromResult(Array.Empty<int>()), page => page, null!));
    }
}