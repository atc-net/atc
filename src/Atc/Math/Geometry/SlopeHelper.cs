namespace Atc.Math.Geometry;

/// <summary>
/// Converts between the ways a slope (gradient) is written: percent, degrees and rise over run,
/// and calculates heights and lengths along a constant gradient, for example for ramps, roads or tracks.
/// </summary>
public static class SlopeHelper
{
    /// <summary>
    /// Converts a gradient in percent (100 * rise / run) to an angle.
    /// </summary>
    /// <param name="percent">The gradient in percent; 100 % is 45 degrees.</param>
    /// <returns>The slope angle in degrees; negative for a downward slope.</returns>
    public static double PercentToDegrees(double percent)
        => MathHelper.RadiansToDegrees(System.Math.Atan(percent / 100));

    /// <summary>
    /// Converts a slope angle to a gradient in percent (100 * rise / run).
    /// </summary>
    /// <param name="degrees">The slope angle in degrees, between -90 and 90.</param>
    /// <returns>The gradient in percent; negative for a downward slope.</returns>
    public static double DegreesToPercent(double degrees)
        => System.Math.Tan(MathHelper.DegreesToRadians(degrees)) * 100;

    /// <summary>
    /// Converts a rise over a horizontal run to a gradient in percent.
    /// </summary>
    /// <param name="rise">The change in height.</param>
    /// <param name="run">The horizontal distance; must not be zero.</param>
    /// <returns>The gradient in percent, 100 * rise / run.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="run"/> is zero or <see cref="double.NaN"/>.</exception>
    public static double RiseOverRunToPercent(
        double rise,
        double run)
    {
        if (!(System.Math.Abs(run) > 0))
        {
            throw new ArgumentOutOfRangeException(nameof(run), run, "The run must not be zero.");
        }

        return rise / run * 100;
    }

    /// <summary>
    /// Converts a gradient in percent to rise over run (the change in height per unit of horizontal distance).
    /// </summary>
    /// <param name="percent">The gradient in percent.</param>
    /// <returns>The rise per unit of run, percent / 100.</returns>
    public static double PercentToRiseOverRun(double percent)
        => percent / 100;

    /// <summary>
    /// Returns the height reached after a horizontal distance along a constant gradient.
    /// </summary>
    /// <param name="startHeight">The height at the start.</param>
    /// <param name="gradientPercent">The gradient in percent; negative goes down.</param>
    /// <param name="distance">The horizontal distance from the start.</param>
    /// <returns>startHeight + distance * gradientPercent / 100.</returns>
    public static double HeightAtDistance(
        double startHeight,
        double gradientPercent,
        double distance)
        => startHeight + (distance * PercentToRiseOverRun(gradientPercent));

    /// <summary>
    /// Returns the horizontal distance needed to climb (or descend) a height at a constant gradient.
    /// </summary>
    /// <param name="rise">The change in height.</param>
    /// <param name="gradientPercent">The gradient in percent; must not be zero.</param>
    /// <returns>The run, rise * 100 / gradientPercent; negative when <paramref name="rise"/> and the gradient have opposite signs.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="gradientPercent"/> is zero or <see cref="double.NaN"/>.</exception>
    public static double RunForRise(
        double rise,
        double gradientPercent)
    {
        if (!(System.Math.Abs(gradientPercent) > 0))
        {
            throw new ArgumentOutOfRangeException(nameof(gradientPercent), gradientPercent, "The gradient must not be zero.");
        }

        return rise * 100 / gradientPercent;
    }
}