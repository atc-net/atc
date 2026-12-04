namespace Atc.Structs;

/// <summary>
/// An ISO 8601 duration such as <c>P1Y</c>, <c>P1M</c>, <c>P2W</c>, <c>P1DT12H</c> or <c>PT15M</c>, including the
/// calendar parts (years, months and days) that a <see cref="TimeSpan"/> cannot hold because their length varies.
/// </summary>
/// <remarks>
/// <para>
/// Weeks are stored as days, so <c>P2W</c> and <c>P14D</c> are equal. A leading minus sign, as in <c>-P1D</c>,
/// gives a negative duration. A fraction, written with a dot or a comma, is accepted on the last time component
/// only, as in <c>PT1.5H</c> or <c>PT0.25S</c>; years, months, weeks and days must be whole numbers.
/// </para>
/// <para>
/// Add a duration to a point in time with
/// <see cref="DateTimeOffsetExtensions.Add(DateTimeOffset, Iso8601Duration, int, TimeZoneInfo?)"/>.
/// </para>
/// </remarks>
public readonly record struct Iso8601Duration
{
    private static readonly Regex DurationPattern = new(
        @"^(?<sign>-)?P(?:(?<years>\d+)Y)?(?:(?<months>\d+)M)?(?:(?<weeks>\d+)W)?(?:(?<days>\d+)D)?(?<time>T(?:(?<hours>\d+(?:[.,]\d+)?)H)?(?:(?<minutes>\d+(?:[.,]\d+)?)M)?(?:(?<seconds>\d+(?:[.,]\d+)?)S)?)?$",
        RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Initializes a new instance of the <see cref="Iso8601Duration"/> struct.
    /// </summary>
    /// <param name="years">The number of years, zero or more.</param>
    /// <param name="months">The number of months, zero or more.</param>
    /// <param name="days">The number of days, zero or more.</param>
    /// <param name="time">The time part (hours, minutes and seconds), zero or more.</param>
    /// <param name="isNegative">if set to <see langword="true" />, the duration goes back in time. Ignored for a zero duration.</param>
    /// <exception cref="ArgumentOutOfRangeException">A component is negative; use <paramref name="isNegative"/> instead.</exception>
    public Iso8601Duration(
        int years,
        int months,
        int days,
        TimeSpan time,
        bool isNegative = false)
    {
        if (years < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(years), years, "The value must be zero or greater; use isNegative for a negative duration.");
        }

        if (months < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(months), months, "The value must be zero or greater; use isNegative for a negative duration.");
        }

        if (days < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(days), days, "The value must be zero or greater; use isNegative for a negative duration.");
        }

        if (time < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(time), time, "The value must be zero or greater; use isNegative for a negative duration.");
        }

        Years = years;
        Months = months;
        Days = days;
        Time = time;
        IsNegative = isNegative && (years != 0 || months != 0 || days != 0 || time != TimeSpan.Zero);
    }

    /// <summary>
    /// Gets a duration of zero, written <c>PT0S</c>.
    /// </summary>
    public static Iso8601Duration Zero => default;

    /// <summary>
    /// Gets the number of years.
    /// </summary>
    public int Years { get; }

    /// <summary>
    /// Gets the number of months.
    /// </summary>
    public int Months { get; }

    /// <summary>
    /// Gets the number of days, including weeks counted as 7 days.
    /// </summary>
    public int Days { get; }

    /// <summary>
    /// Gets the time part: hours, minutes and seconds.
    /// </summary>
    public TimeSpan Time { get; }

    /// <summary>
    /// Gets a value indicating whether the duration goes back in time, as in <c>-P1D</c>.
    /// </summary>
    public bool IsNegative { get; }

    /// <summary>
    /// Gets a value indicating whether the duration is zero.
    /// </summary>
    public bool IsZero
        => Years == 0 && Months == 0 && Days == 0 && Time == TimeSpan.Zero;

    /// <summary>
    /// Gets a value indicating whether the duration has years or months, whose length depends on the date they are added to.
    /// </summary>
    public bool HasYearsOrMonths
        => Years != 0 || Months != 0;

    /// <summary>
    /// Creates a duration from a <see cref="TimeSpan"/>; the whole value goes in the time part, as in <c>PT36H</c>.
    /// </summary>
    /// <param name="value">The time span.</param>
    /// <returns>The duration.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is <see cref="TimeSpan.MinValue"/>, which has no positive counterpart.</exception>
    public static Iso8601Duration FromTimeSpan(TimeSpan value)
    {
        if (value == TimeSpan.MinValue)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "TimeSpan.MinValue cannot be represented.");
        }

        return new Iso8601Duration(0, 0, 0, value.Duration(), value < TimeSpan.Zero);
    }

    /// <summary>
    /// Parses an ISO 8601 duration such as <c>P1M</c> or <c>PT15M</c>.
    /// </summary>
    /// <param name="value">The text to parse.</param>
    /// <returns>The duration.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid ISO 8601 duration.</exception>
    public static Iso8601Duration Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TryParse(value, out var duration)
            ? duration
            : throw new FormatException($"'{value}' is not a valid ISO 8601 duration, such as P1M, P2W, P1DT12H or PT15M.");
    }

    /// <summary>
    /// Tries to parse an ISO 8601 duration such as <c>P1M</c> or <c>PT15M</c>.
    /// </summary>
    /// <param name="value">The text to parse; <see langword="null"/> fails.</param>
    /// <param name="result">The duration, or <see cref="Zero"/> when parsing fails.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> is a valid ISO 8601 duration; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(
        string? value,
        out Iso8601Duration result)
    {
        result = Zero;

        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        var match = DurationPattern.Match(value);
        if (!match.Success)
        {
            return false;
        }

        var hours = match.Groups["hours"];
        var minutes = match.Groups["minutes"];
        var seconds = match.Groups["seconds"];
        var hasDate = match.Groups["years"].Success || match.Groups["months"].Success || match.Groups["weeks"].Success || match.Groups["days"].Success;
        var hasTime = hours.Success || minutes.Success || seconds.Success;
        if ((!hasDate && !hasTime) ||
            (match.Groups["time"].Success && !hasTime) ||
            !HasFractionOnLastComponentOnly(hours, minutes, seconds))
        {
            return false;
        }

        if (!TryParseInt(match.Groups["years"], out var years) ||
            !TryParseInt(match.Groups["months"], out var months) ||
            !TryParseInt(match.Groups["weeks"], out var weeks) ||
            !TryParseInt(match.Groups["days"], out var days) ||
            !TryGetTime(hours, minutes, seconds, out var time))
        {
            return false;
        }

        var totalDays = ((long)weeks * 7) + days;
        if (totalDays > int.MaxValue)
        {
            return false;
        }

        result = new Iso8601Duration(years, months, (int)totalDays, time, match.Groups["sign"].Success);
        return true;
    }

    /// <summary>
    /// Converts the duration to a <see cref="TimeSpan"/> when it has no years or months, counting a day as 24 hours.
    /// </summary>
    /// <param name="value">The time span, or <see cref="TimeSpan.Zero"/> when the conversion fails.</param>
    /// <returns>
    /// <see langword="true"/> if the duration has no years or months and fits in a <see cref="TimeSpan"/>; otherwise, <see langword="false"/>.
    /// </returns>
    public bool TryGetTimeSpan(out TimeSpan value)
    {
        value = TimeSpan.Zero;

        if (HasYearsOrMonths)
        {
            return false;
        }

        var ticks = ((decimal)Days * TimeSpan.TicksPerDay) + Time.Ticks;
        if (ticks > TimeSpan.MaxValue.Ticks)
        {
            return false;
        }

        value = TimeSpan.FromTicks(IsNegative ? -(long)ticks : (long)ticks);
        return true;
    }

    /// <summary>
    /// Returns the duration in ISO 8601 form, such as <c>P1Y2M3DT4H5M6.5S</c>, or <c>PT0S</c> for zero.
    /// Weeks are written as days, and the time part as hours, minutes and seconds.
    /// </summary>
    /// <returns>The duration in ISO 8601 form.</returns>
    public override string ToString()
    {
        if (IsZero)
        {
            return "PT0S";
        }

        var sb = new StringBuilder(IsNegative ? "-P" : "P");
        AppendComponent(sb, Years, 'Y');
        AppendComponent(sb, Months, 'M');
        AppendComponent(sb, Days, 'D');

        if (Time == TimeSpan.Zero)
        {
            return sb.ToString();
        }

        sb.Append('T');
        AppendComponent(sb, Time.Ticks / TimeSpan.TicksPerHour, 'H');
        AppendComponent(sb, Time.Minutes, 'M');

        var secondTicks = Time.Ticks % TimeSpan.TicksPerMinute;
        if (secondTicks != 0)
        {
            var seconds = (decimal)secondTicks / TimeSpan.TicksPerSecond;
            sb
                .Append(seconds.ToString("0.#######", CultureInfo.InvariantCulture))
                .Append('S');
        }

        return sb.ToString();
    }

    internal Iso8601Duration Multiply(int count)
    {
        checked
        {
            var factor = IsNegative ? -(long)count : count;
            var negative = factor < 0;
            var absolute = System.Math.Abs(factor);
            return new Iso8601Duration(
                (int)(Years * absolute),
                (int)(Months * absolute),
                (int)(Days * absolute),
                TimeSpan.FromTicks(Time.Ticks * absolute),
                negative);
        }
    }

    private static void AppendComponent(
        StringBuilder sb,
        long value,
        char designator)
    {
        if (value != 0)
        {
            sb
                .Append(value.ToString(CultureInfo.InvariantCulture))
                .Append(designator);
        }
    }

    private static bool HasFractionOnLastComponentOnly(
        params Group[] timeGroups)
    {
        var fractionSeen = false;

        foreach (var group in timeGroups)
        {
            if (!group.Success)
            {
                continue;
            }

            if (fractionSeen)
            {
                return false;
            }

            fractionSeen = group.Value.IndexOfAny(['.', ',']) >= 0;
        }

        return true;
    }

    private static bool TryParseInt(
        Group group,
        out int value)
    {
        value = 0;
        return !group.Success ||
               int.TryParse(group.Value, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }

    private static bool TryParseDecimal(
        Group group,
        out decimal value)
    {
        value = 0;
        return !group.Success ||
               decimal.TryParse(group.Value.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value);
    }

    private static bool TryGetTime(
        Group hoursGroup,
        Group minutesGroup,
        Group secondsGroup,
        out TimeSpan time)
    {
        time = TimeSpan.Zero;

        if (!TryParseDecimal(hoursGroup, out var hours) ||
            !TryParseDecimal(minutesGroup, out var minutes) ||
            !TryParseDecimal(secondsGroup, out var seconds))
        {
            return false;
        }

        const decimal maxSeconds = 922_337_203_685M; // TimeSpan.MaxValue in whole seconds
        if (hours > maxSeconds / 3600 ||
            minutes > maxSeconds / 60 ||
            seconds > maxSeconds)
        {
            return false;
        }

        var totalSeconds = (hours * 3600) + (minutes * 60) + seconds;
        if (totalSeconds > maxSeconds)
        {
            return false;
        }

        time = TimeSpan.FromTicks((long)decimal.Round(totalSeconds * TimeSpan.TicksPerSecond, MidpointRounding.AwayFromZero));
        return true;
    }
}