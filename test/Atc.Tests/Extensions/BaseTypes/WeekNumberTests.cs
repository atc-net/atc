namespace Atc.Tests.Extensions.BaseTypes;

/// <summary>
/// Tests the ISO 8601 week number extensions. Atc.NetStandard.Tests runs the same tests against the netstandard2.0 build of Atc.
/// </summary>
public sealed class WeekNumberTests : IDisposable
{
    private readonly CultureInfo originalCulture = CultureInfo.CurrentCulture;
    private readonly CultureInfo originalUiCulture = CultureInfo.CurrentUICulture;

    public WeekNumberTests()
        => SetCalendar(new GregorianCalendar());

    public void Dispose()
    {
        CultureInfo.CurrentCulture = originalCulture;
        CultureInfo.CurrentUICulture = originalUiCulture;
    }

    [Theory]
    [InlineData(1, 2024, 12, 30)]
    [InlineData(1, 2024, 12, 31)]
    [InlineData(1, 2025, 1, 1)]
    [InlineData(52, 2025, 12, 28)]
    [InlineData(1, 2025, 12, 29)]
    [InlineData(1, 2025, 12, 30)]
    [InlineData(1, 2025, 12, 31)]
    [InlineData(53, 2020, 12, 31)]
    [InlineData(53, 2021, 1, 3)]
    [InlineData(1, 2021, 1, 4)]
    [InlineData(52, 2023, 1, 1)]
    [InlineData(1, 1, 1, 1)]
    [InlineData(52, 9999, 12, 29)]
    [InlineData(52, 9999, 12, 31)]
    public void GetWeekNumber_AtYearBoundary(
        int expected,
        int year,
        int month,
        int day)
    {
        // Arrange
        var date = new DateTime(year, month, day);

        // Act
        var actual = GetWeekNumbers(date);

        // Assert
        Assert.All(actual, weekNumber => Assert.Equal(expected, weekNumber));
    }

    [Fact]
    public void GetWeekNumber_AtLastTickOfDay()
    {
        // Arrange
        var date = new DateTime(2026, 1, 1).AddTicks(-1);

        // Act
        var actual = GetWeekNumbers(date);

        // Assert
        Assert.All(actual, weekNumber => Assert.Equal(1, weekNumber));
    }

    [Fact]
    public void GetWeekNumber_MatchesIsoWeek()
    {
        // Arrange
        var firstDate = new DateTime(2000, 1, 1);
        var dates = Enumerable
            .Range(0, (new DateTime(2101, 1, 1) - firstDate).Days)
            .Select(days => firstDate.AddDays(days))
            .ToList();

        // Act
        var actual = dates.ConvertAll(GetWeekNumbers);

        // Assert
        var expected = dates.ConvertAll(date => Enumerable.Repeat(ISOWeek.GetWeekOfYear(date), 4).ToArray());
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetWeekNumber_UsesLocalDateOfDateTimeOffset()
    {
        // Arrange
        // Monday 29 December 2025 at +01:00, but still Sunday 28 December in UTC
        var date = new DateTimeOffset(2025, 12, 29, 0, 30, 0, TimeSpan.FromHours(1));

        // Act
        var actual = date.GetWeekNumber();
        var actualUi = date.GetWeekNumberUi();

        // Assert
        Assert.Equal(1, actual);
        Assert.Equal(1, actualUi);
    }

    [Theory]
    [MemberData(nameof(Calendars))]
    public void GetWeekNumber_IsTheSameForEveryCalendar(string calendarName)
    {
        // Arrange
        SetCalendar(CreateCalendar(calendarName));
        DateTime[] dates =
        [
            new(2024, 3, 20), // Persian new year
            new(2025, 6, 18),
            new(2025, 12, 30),
            new(2100, 1, 2), // Later than UmAlQuraCalendar supports
        ];

        // Act
        var actual = Array.ConvertAll(dates, GetWeekNumbers);

        // Assert
        int[][] expected = [[12, 12, 12, 12], [25, 25, 25, 25], [1, 1, 1, 1], [53, 53, 53, 53]];
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetWeekYear_WithWeekNumber_FindsTheWeekOfTheDate()
    {
        // Arrange
        var firstDate = new DateTime(2000, 1, 1);
        var dates = Enumerable
            .Range(0, (new DateTime(2101, 1, 1) - firstDate).Days)
            .Select(days => firstDate.AddDays(days))
            .ToList();

        // Act
        var actual = dates.ConvertAll(date => date.GetWeekYear().GetFirstDayOfWeekNumberByYear(date.GetWeekNumber()));

        // Assert
        var expected = dates.ConvertAll(date => date.StartOfWeek());
        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(Calendars))]
    public void GetNumberOfWeeksByYear_IsTheSameForEveryCalendar(
        string calendarName)
    {
        // Arrange
        SetCalendar(CreateCalendar(calendarName));
        var years = Enumerable.Range(1990, 111).ToList();

        // Act
        var actual = years.ConvertAll(year => year.GetNumberOfWeeksByYear());
        var actualUi = years.ConvertAll(year => year.GetNumberOfWeeksByYearUi());

        // Assert
        var expected = years.ConvertAll(ISOWeek.GetWeeksInYear);
        Assert.Equal(expected, actual);
        Assert.Equal(expected, actualUi);
    }

    [Theory]
    [MemberData(nameof(Calendars))]
    public void GetFirstDayOfWeekNumberByYear_IsTheSameForEveryCalendar(
        string calendarName)
    {
        // Arrange
        SetCalendar(CreateCalendar(calendarName));
        var weeks = GetWeeks();

        // Act
        var actual = weeks.ConvertAll(x => x.Year.GetFirstDayOfWeekNumberByYear(x.Week));
        var actualUi = weeks.ConvertAll(x => x.Year.GetFirstDayOfWeekNumberByYearUi(x.Week));

        // Assert
        var expected = weeks.ConvertAll(x => ISOWeek.ToDateTime(x.Year, x.Week, DayOfWeek.Monday));
        Assert.Equal(expected, actual);
        Assert.Equal(expected, actualUi);
    }

    [Theory]
    [MemberData(nameof(Calendars))]
    public void GetLastDayOfWeekNumberByYear_IsTheSameForEveryCalendar(
        string calendarName)
    {
        // Arrange
        SetCalendar(CreateCalendar(calendarName));
        var weeks = GetWeeks();

        // Act
        var actual = weeks.ConvertAll(x => x.Year.GetLastDayOfWeekNumberByYear(x.Week));
        var actualUi = weeks.ConvertAll(x => x.Year.GetLastDayOfWeekNumberByYearUi(x.Week));

        // Assert
        var expected = weeks.ConvertAll(x => ISOWeek.ToDateTime(x.Year, x.Week, DayOfWeek.Sunday));
        Assert.Equal(expected, actual);
        Assert.Equal(expected, actualUi);
    }

    public static TheoryData<string> Calendars
        => [nameof(GregorianCalendar), nameof(ThaiBuddhistCalendar), nameof(UmAlQuraCalendar), nameof(PersianCalendar)];

    private static Calendar CreateCalendar(string name)
        => name switch
        {
            nameof(ThaiBuddhistCalendar) => new ThaiBuddhistCalendar(),
            nameof(UmAlQuraCalendar) => new UmAlQuraCalendar(),
            nameof(PersianCalendar) => new PersianCalendar(),
            _ => new GregorianCalendar(),
        };

    /// <summary>
    /// Calls all four week number methods.
    /// </summary>
    private static int[] GetWeekNumbers(DateTime date)
    {
        var dateTimeOffset = new DateTimeOffset(date, TimeSpan.Zero);
        return
        [
            date.GetWeekNumber(),
            date.GetWeekNumberUi(),
            dateTimeOffset.GetWeekNumber(),
            dateTimeOffset.GetWeekNumberUi(),
        ];
    }

    private static List<(int Year, int Week)> GetWeeks()
        => Enumerable
            .Range(1990, 111)
            .SelectMany(year => Enumerable.Range(1, ISOWeek.GetWeeksInYear(year)).Select(week => (year, week)))
            .ToList();

    private static void SetCalendar(Calendar calendar)
    {
        var culture = new CultureInfoWithCalendar(calendar);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    /// <summary>
    /// A culture with a given calendar, because the default calendar of a real culture depends on the data of the operating system.
    /// </summary>
    private sealed class CultureInfoWithCalendar(Calendar calendar) : CultureInfo("en-US", useUserOverride: false)
    {
        public override Calendar Calendar => calendar;
    }
}