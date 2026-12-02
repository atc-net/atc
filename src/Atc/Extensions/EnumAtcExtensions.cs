// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Provides extension methods for atc enum types.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class EnumAtcExtensions
{
    /// <param name="arrowDirectionType">The ArrowDirectionType to find the opposite for.</param>
    extension(ArrowDirectionType arrowDirectionType)
    {
        /// <summary>
        /// Gets the opposite direction of the specified ArrowDirectionType.
        /// </summary>
        /// <returns>The opposite ArrowDirectionType. Returns ArrowDirectionType.None if no opposite is defined.</returns>
        public ArrowDirectionType Opposite()
            => arrowDirectionType switch
            {
                ArrowDirectionType.Left => ArrowDirectionType.Right,
                ArrowDirectionType.Up => ArrowDirectionType.Down,
                ArrowDirectionType.Right => ArrowDirectionType.Left,
                ArrowDirectionType.Down => ArrowDirectionType.Up,
                _ => ArrowDirectionType.None,
            };

        /// <summary>
        /// Converts a ArrowDirectionType to an CardinalDirectionType.
        /// </summary>
        /// <returns>
        /// CardinalDirectionType corresponding to the given ArrowDirectionType:
        /// - Left is converted to CardinalDirectionType.West
        /// - Up is converted to CardinalDirectionType.North
        /// - Right is converted to CardinalDirectionType.East
        /// - Down is converted to CardinalDirectionType.South
        /// - If no match, then default is CardinalDirectionType.None
        /// </returns>
        public CardinalDirectionType ToCardinalDirectionType()
            => arrowDirectionType switch
            {
                ArrowDirectionType.Left => CardinalDirectionType.West,
                ArrowDirectionType.Up => CardinalDirectionType.North,
                ArrowDirectionType.Right => CardinalDirectionType.East,
                ArrowDirectionType.Down => CardinalDirectionType.South,
                _ => CardinalDirectionType.None,
            };

        /// <summary>
        /// Converts a ArrowDirectionType to an LeftTopRightBottomType.
        /// </summary>
        /// <returns>
        /// LeftTopRightBottomType corresponding to the given ArrowDirectionType:
        /// - Left is converted to LeftTopRightBottomType.Left
        /// - Up is converted to LeftTopRightBottomType.Top
        /// - Right is converted to LeftTopRightBottomType.Right
        /// - Down is converted to LeftTopRightBottomType.Bottom
        /// - If no match, then default is LeftTopRightBottomType.None
        /// </returns>
        public LeftTopRightBottomType ToLeftTopRightBottomType()
            => arrowDirectionType switch
            {
                ArrowDirectionType.Left => LeftTopRightBottomType.Left,
                ArrowDirectionType.Up => LeftTopRightBottomType.Top,
                ArrowDirectionType.Right => LeftTopRightBottomType.Right,
                ArrowDirectionType.Down => LeftTopRightBottomType.Bottom,
                _ => LeftTopRightBottomType.None,
            };

        /// <summary>
        /// Converts a ArrowDirectionType to an LeftUpRightDownType.
        /// </summary>
        /// <returns>
        /// LeftUpRightDownType corresponding to the given ArrowDirectionType:
        /// - Left is converted to LeftUpRightDownType.Left
        /// - Up is converted to LeftUpRightDownType.Up
        /// - Right is converted to LeftUpRightDownType.Right
        /// - Down is converted to LeftUpRightDownType.Down
        /// - If no match, then default is LeftUpRightDownType.None
        /// </returns>
        public LeftUpRightDownType ToLeftUpRightDownType()
            => arrowDirectionType switch
            {
                ArrowDirectionType.Left => LeftUpRightDownType.Left,
                ArrowDirectionType.Up => LeftUpRightDownType.Up,
                ArrowDirectionType.Right => LeftUpRightDownType.Right,
                ArrowDirectionType.Down => LeftUpRightDownType.Down,
                _ => LeftUpRightDownType.None,
            };
    }

    /// <param name="cardinalDirectionType">The CardinalDirectionType to find the opposite for.</param>
    extension(CardinalDirectionType cardinalDirectionType)
    {
        /// <summary>
        /// Gets the opposite direction of the specified CardinalDirectionType.
        /// </summary>
        /// <returns>The opposite CardinalDirectionType. Returns CardinalDirectionType.None if no opposite is defined.</returns>
        public CardinalDirectionType Opposite()
            => cardinalDirectionType switch
            {
                CardinalDirectionType.North => CardinalDirectionType.South,
                CardinalDirectionType.NorthNorthEast => CardinalDirectionType.SouthSouthWest,
                CardinalDirectionType.NorthEast => CardinalDirectionType.SouthWest,
                CardinalDirectionType.EastNorthEast => CardinalDirectionType.WestSouthWest,
                CardinalDirectionType.East => CardinalDirectionType.West,
                CardinalDirectionType.EastSouthEast => CardinalDirectionType.WestNorthWest,
                CardinalDirectionType.SouthEast => CardinalDirectionType.NorthWest,
                CardinalDirectionType.SouthSouthEast => CardinalDirectionType.NorthNorthWest,
                CardinalDirectionType.South => CardinalDirectionType.North,
                CardinalDirectionType.SouthSouthWest => CardinalDirectionType.NorthNorthEast,
                CardinalDirectionType.SouthWest => CardinalDirectionType.NorthEast,
                CardinalDirectionType.WestSouthWest => CardinalDirectionType.EastNorthEast,
                CardinalDirectionType.West => CardinalDirectionType.East,
                CardinalDirectionType.WestNorthWest => CardinalDirectionType.EastSouthEast,
                CardinalDirectionType.NorthWest => CardinalDirectionType.SouthEast,
                CardinalDirectionType.NorthNorthWest => CardinalDirectionType.SouthSouthEast,
                _ => CardinalDirectionType.None,
            };

        /// <summary>
        /// Converts a CardinalDirectionType to an ArrowDirectionType.
        /// </summary>
        /// <returns>
        /// ArrowDirectionType corresponding to the given CardinalDirectionType:
        /// - West is converted to ArrowDirectionType.Left
        /// - North is converted to ArrowDirectionType.Up
        /// - East is converted to ArrowDirectionType.Right
        /// - South is converted to ArrowDirectionType.Down
        /// - If no match, then default is ArrowDirectionType.None.
        /// </returns>
        public ArrowDirectionType ToArrowDirectionType()
            => cardinalDirectionType switch
            {
                CardinalDirectionType.West => ArrowDirectionType.Left,
                CardinalDirectionType.North => ArrowDirectionType.Up,
                CardinalDirectionType.East => ArrowDirectionType.Right,
                CardinalDirectionType.South => ArrowDirectionType.Down,
                _ => ArrowDirectionType.None,
            };

        /// <summary>
        /// Converts a CardinalDirectionType to an LeftTopRightBottomType.
        /// </summary>
        /// <returns>
        /// LeftTopRightBottomType corresponding to the given CardinalDirectionType:
        /// - West is converted to LeftTopRightBottomType.Left
        /// - Up is converted to LeftTopRightBottomType.Top
        /// - Right is converted to LeftTopRightBottomType.Right
        /// - Down is converted to LeftTopRightBottomType.Bottom
        /// - If no match, then default is LeftTopRightBottomType.None
        /// </returns>
        public LeftTopRightBottomType ToLeftTopRightBottomType()
            => cardinalDirectionType switch
            {
                CardinalDirectionType.West => LeftTopRightBottomType.Left,
                CardinalDirectionType.North => LeftTopRightBottomType.Top,
                CardinalDirectionType.East => LeftTopRightBottomType.Right,
                CardinalDirectionType.South => LeftTopRightBottomType.Bottom,
                _ => LeftTopRightBottomType.None,
            };

        /// <summary>
        /// Converts a CardinalDirectionType to an LeftUpRightDownType.
        /// </summary>
        /// <returns>
        /// LeftUpRightDownType corresponding to the given CardinalDirectionType:
        /// - Left is converted to LeftUpRightDownType.Left
        /// - Up is converted to LeftUpRightDownType.Up
        /// - Right is converted to LeftUpRightDownType.Right
        /// - Down is converted to LeftUpRightDownType.Down
        /// - If no match, then default is LeftUpRightDownType.None
        /// </returns>
        public LeftUpRightDownType ToLeftUpRightDownType()
            => cardinalDirectionType switch
            {
                CardinalDirectionType.West => LeftUpRightDownType.Left,
                CardinalDirectionType.North => LeftUpRightDownType.Up,
                CardinalDirectionType.East => LeftUpRightDownType.Right,
                CardinalDirectionType.South => LeftUpRightDownType.Down,
                _ => LeftUpRightDownType.None,
            };
    }

    /// <param name="forwardReverseType">The ForwardReverseType to find the opposite for.</param>
    extension(ForwardReverseType forwardReverseType)
    {
        /// <summary>
        /// Gets the opposite state of the specified ForwardReverseType.
        /// </summary>
        /// <returns>The opposite ForwardReverseType. Returns ForwardReverseType.None if no opposite is defined.</returns>
        public ForwardReverseType Opposite()
            => forwardReverseType switch
            {
                ForwardReverseType.Forward => ForwardReverseType.Reverse,
                ForwardReverseType.Reverse => ForwardReverseType.Forward,
                _ => ForwardReverseType.None,
            };
    }

    /// <param name="insertRemoveType">The InsertRemoveType to find the opposite for.</param>
    extension(InsertRemoveType insertRemoveType)
    {
        /// <summary>
        /// Gets the opposite state of the specified InsertRemoveType.
        /// </summary>
        /// <returns>The opposite InsertRemoveType. Returns InsertRemoveType.None if no opposite is defined.</returns>
        public InsertRemoveType Opposite()
            => insertRemoveType switch
            {
                InsertRemoveType.Insert => InsertRemoveType.Remove,
                InsertRemoveType.Remove => InsertRemoveType.Insert,
                _ => InsertRemoveType.None,
            };
    }

    /// <param name="leftRightType">The LeftRightType to find the opposite for.</param>
    extension(LeftRightType leftRightType)
    {
        /// <summary>
        /// Gets the opposite state of the specified LeftRightType.
        /// </summary>
        /// <returns>The opposite LeftRightType. Returns LeftRightType.None if no opposite is defined.</returns>
        public LeftRightType Opposite()
            => leftRightType switch
            {
                LeftRightType.Left => LeftRightType.Right,
                LeftRightType.Right => LeftRightType.Left,
                _ => LeftRightType.None,
            };

        /// <summary>
        /// Converts a LeftRightType to an LeftTopRightBottomType.
        /// </summary>
        /// <returns>
        /// LeftTopRightBottomType corresponding to the given LeftRightType:
        /// - Left is converted to LeftTopRightBottomType.Left
        /// - Right is converted to LeftTopRightBottomType.Right
        /// - If no match, then default is LeftTopRightBottomType.None
        /// </returns>
        public LeftTopRightBottomType ToLeftTopRightBottomType()
            => leftRightType switch
            {
                LeftRightType.Left => LeftTopRightBottomType.Left,
                LeftRightType.Right => LeftTopRightBottomType.Right,
                _ => LeftTopRightBottomType.None,
            };

        /// <summary>
        /// Converts a LeftRightType to an LeftUpRightDownType.
        /// </summary>
        /// <returns>
        /// LeftUpRightDownType corresponding to the given LeftRightType:
        /// - Left is converted to LeftUpRightDownType.Left
        /// - Right is converted to LeftUpRightDownType.Right
        /// - If no match, then default is LeftUpRightDownType.None
        /// </returns>
        public LeftUpRightDownType ToLeftUpRightDownType()
            => leftRightType switch
            {
                LeftRightType.Left => LeftUpRightDownType.Left,
                LeftRightType.Right => LeftUpRightDownType.Right,
                _ => LeftUpRightDownType.None,
            };
    }

    /// <param name="leftTopRightBottomType">The LeftTopRightBottomType to find the opposite for.</param>
    extension(LeftTopRightBottomType leftTopRightBottomType)
    {
        /// <summary>
        /// Gets the opposite state of the specified LeftTopRightBottomType.
        /// </summary>
        /// <returns>The opposite LeftTopRightBottomType. Returns LeftTopRightBottomType.None if no opposite is defined.</returns>
        public LeftTopRightBottomType Opposite()
            => leftTopRightBottomType switch
            {
                LeftTopRightBottomType.Left => LeftTopRightBottomType.Right,
                LeftTopRightBottomType.Top => LeftTopRightBottomType.Bottom,
                LeftTopRightBottomType.Right => LeftTopRightBottomType.Left,
                LeftTopRightBottomType.Bottom => LeftTopRightBottomType.Top,
                _ => LeftTopRightBottomType.None,
            };

        /// <summary>
        /// Converts a LeftTopRightBottomType to an ArrowDirectionType.
        /// </summary>
        /// <returns>
        /// ArrowDirectionType corresponding to the given LeftTopRightBottomType:
        /// - Left is converted to ArrowDirectionType.Left
        /// - Top is converted to ArrowDirectionType.Up
        /// - Right is converted to ArrowDirectionType.Right
        /// - Bottom is converted to ArrowDirectionType.Down
        /// - If no match, then default is ArrowDirectionType.None
        /// </returns>
        public ArrowDirectionType ToArrowDirectionType()
            => leftTopRightBottomType switch
            {
                LeftTopRightBottomType.Left => ArrowDirectionType.Left,
                LeftTopRightBottomType.Top => ArrowDirectionType.Up,
                LeftTopRightBottomType.Right => ArrowDirectionType.Right,
                LeftTopRightBottomType.Bottom => ArrowDirectionType.Down,
                _ => ArrowDirectionType.None,
            };

        /// <summary>
        /// Converts a LeftTopRightBottomType to an CardinalDirectionType.
        /// </summary>
        /// <returns>
        /// CardinalDirectionType corresponding to the given LeftTopRightBottomType:
        /// - Left is converted to CardinalDirectionType.West
        /// - Top is converted to CardinalDirectionType.North
        /// - Right is converted to CardinalDirectionType.East
        /// - Bottom is converted to CardinalDirectionType.South
        /// - If no match, then default is CardinalDirectionType.None
        /// </returns>
        public CardinalDirectionType ToCardinalDirectionType()
            => leftTopRightBottomType switch
            {
                LeftTopRightBottomType.Left => CardinalDirectionType.West,
                LeftTopRightBottomType.Top => CardinalDirectionType.North,
                LeftTopRightBottomType.Right => CardinalDirectionType.East,
                LeftTopRightBottomType.Bottom => CardinalDirectionType.South,
                _ => CardinalDirectionType.None,
            };

        /// <summary>
        /// Converts a LeftTopRightBottomType to an LeftUpRightDownType.
        /// </summary>
        /// <returns>
        /// LeftUpRightDownType corresponding to the given LeftTopRightBottomType:
        /// - Left is converted to LeftUpRightDownType.Left
        /// - Top is converted to LeftUpRightDownType.Up
        /// - Right is converted to LeftUpRightDownType.Right
        /// - Bottom is converted to LeftUpRightDownType.Down
        /// - If no match, then default is LeftUpRightDownType.None
        /// </returns>
        public LeftUpRightDownType ToLeftUpRightDownType()
            => leftTopRightBottomType switch
            {
                LeftTopRightBottomType.Left => LeftUpRightDownType.Left,
                LeftTopRightBottomType.Top => LeftUpRightDownType.Up,
                LeftTopRightBottomType.Right => LeftUpRightDownType.Right,
                LeftTopRightBottomType.Bottom => LeftUpRightDownType.Down,
                _ => LeftUpRightDownType.None,
            };
    }

    /// <param name="leftUpRightDownType">The LeftUpRightDownType to find the opposite for.</param>
    extension(LeftUpRightDownType leftUpRightDownType)
    {
        /// <summary>
        /// Gets the opposite state of the specified LeftUpRightDownType.
        /// </summary>
        /// <returns>The opposite LeftUpRightDownType. Returns LeftUpRightDownType.None if no opposite is defined.</returns>
        public LeftUpRightDownType Opposite()
            => leftUpRightDownType switch
            {
                LeftUpRightDownType.Left => LeftUpRightDownType.Right,
                LeftUpRightDownType.Up => LeftUpRightDownType.Down,
                LeftUpRightDownType.Right => LeftUpRightDownType.Left,
                LeftUpRightDownType.Down => LeftUpRightDownType.Up,
                _ => LeftUpRightDownType.None,
            };

        /// <summary>
        /// Converts a LeftUpRightDownType to an ArrowDirectionType.
        /// </summary>
        /// <returns>
        /// ArrowDirectionType corresponding to the given LeftUpRightDownType:
        /// - Left is converted to ArrowDirectionType.Left
        /// - Up is converted to ArrowDirectionType.Up
        /// - Right is converted to ArrowDirectionType.Right
        /// - Down is converted to ArrowDirectionType.Down
        /// - If no match, then default is ArrowDirectionType.None
        /// </returns>
        public ArrowDirectionType ToArrowDirectionType()
            => leftUpRightDownType switch
            {
                LeftUpRightDownType.Left => ArrowDirectionType.Left,
                LeftUpRightDownType.Up => ArrowDirectionType.Up,
                LeftUpRightDownType.Right => ArrowDirectionType.Right,
                LeftUpRightDownType.Down => ArrowDirectionType.Down,
                _ => ArrowDirectionType.None,
            };

        /// <summary>
        /// Converts a LeftUpRightDownType to an CardinalDirectionType.
        /// </summary>
        /// <returns>
        /// CardinalDirectionType corresponding to the given LeftUpRightDownType:
        /// - Left is converted to CardinalDirectionType.West
        /// - Top is converted to CardinalDirectionType.North
        /// - Right is converted to CardinalDirectionType.East
        /// - Bottom is converted to CardinalDirectionType.South
        /// - If no match, then default is CardinalDirectionType.None
        /// </returns>
        public CardinalDirectionType ToCardinalDirectionType()
            => leftUpRightDownType switch
            {
                LeftUpRightDownType.Left => CardinalDirectionType.West,
                LeftUpRightDownType.Up => CardinalDirectionType.North,
                LeftUpRightDownType.Right => CardinalDirectionType.East,
                LeftUpRightDownType.Down => CardinalDirectionType.South,
                _ => CardinalDirectionType.None,
            };

        /// <summary>
        /// Converts a LeftUpRightDownType to an LeftTopRightBottomType.
        /// </summary>
        /// <returns>
        /// LeftTopRightBottomType corresponding to the given LeftUpRightDownType:
        /// - Left is converted to LeftTopRightBottomType.Left
        /// - Up is converted to LeftTopRightBottomType.Top
        /// - Right is converted to LeftTopRightBottomType.Right
        /// - Down is converted to LeftTopRightBottomType.Bottom
        /// - If no match, then default is LeftTopRightBottomType.None
        /// </returns>
        public LeftTopRightBottomType ToLeftTopRightBottomType()
            => leftUpRightDownType switch
            {
                LeftUpRightDownType.Left => LeftTopRightBottomType.Left,
                LeftUpRightDownType.Up => LeftTopRightBottomType.Top,
                LeftUpRightDownType.Right => LeftTopRightBottomType.Right,
                LeftUpRightDownType.Down => LeftTopRightBottomType.Bottom,
                _ => LeftTopRightBottomType.None,
            };
    }

    /// <param name="onOffType">The OnOffType to find the opposite for.</param>
    extension(OnOffType onOffType)
    {
        /// <summary>
        /// Gets the opposite state of the specified OnOffType.
        /// </summary>
        /// <returns>The opposite OnOffType. Returns OnOffType.None if no opposite is defined.</returns>
        public OnOffType Opposite()
            => onOffType switch
            {
                OnOffType.On => OnOffType.Off,
                OnOffType.Off => OnOffType.On,
                _ => OnOffType.None,
            };
    }

    /// <param name="sortDirectionType">The SortDirectionType to find the opposite for.</param>
    extension(SortDirectionType sortDirectionType)
    {
        /// <summary>
        /// Gets the opposite state of the specified SortDirectionType.
        /// </summary>
        /// <returns>The opposite SortDirectionType. Returns SortDirectionType.None if no opposite is defined.</returns>
        public SortDirectionType Opposite()
            => sortDirectionType switch
            {
                SortDirectionType.Ascending => SortDirectionType.Descending,
                SortDirectionType.Descending => SortDirectionType.Ascending,
                _ => SortDirectionType.None,
            };

        /// <summary>
        /// Converts a SortDirectionType to an UpDownType.
        /// </summary>
        /// <returns>
        /// UpDownType corresponding to the given SortDirectionType:
        /// - Ascending is converted to UpDownType.Up
        /// - Descending is converted to UpDownType.Down
        /// - If no match, then default is UpDownType.None
        /// </returns>
        public UpDownType ToUpDownType()
            => sortDirectionType switch
            {
                SortDirectionType.Ascending => UpDownType.Up,
                SortDirectionType.Descending => UpDownType.Down,
                _ => UpDownType.None,
            };
    }

    /// <param name="upDownType">The UpDownType to find the opposite for.</param>
    extension(UpDownType upDownType)
    {
        /// <summary>
        /// Gets the opposite state of the specified UpDownType.
        /// </summary>
        /// <returns>The opposite UpDownType. Returns UpDownType.None if no opposite is defined.</returns>
        public UpDownType Opposite()
            => upDownType switch
            {
                UpDownType.Up => UpDownType.Down,
                UpDownType.Down => UpDownType.Up,
                _ => UpDownType.None,
            };

        /// <summary>
        /// Converts a UpDownType to an LeftTopRightBottomType.
        /// </summary>
        /// <returns>
        /// LeftTopRightBottomType corresponding to the given UpDownType:
        /// - Up is converted to LeftTopRightBottomType.Top
        /// - Down is converted to LeftTopRightBottomType.Bottom
        /// - If no match, then default is LeftTopRightBottomType.None
        /// </returns>
        public LeftTopRightBottomType ToLeftTopRightBottomType()
            => upDownType switch
            {
                UpDownType.Up => LeftTopRightBottomType.Top,
                UpDownType.Down => LeftTopRightBottomType.Bottom,
                _ => LeftTopRightBottomType.None,
            };

        /// <summary>
        /// Converts a UpDownType to an LeftUpRightDownType.
        /// </summary>
        /// <returns>
        /// LeftUpRightDownType corresponding to the given UpDownType:
        /// - Up is converted to LeftUpRightDownType.Up
        /// - Down is converted to LeftUpRightDownType.Down
        /// - If no match, then default is LeftUpRightDownType.None
        /// </returns>
        public LeftUpRightDownType ToLeftUpRightDownType()
            => upDownType switch
            {
                UpDownType.Up => LeftUpRightDownType.Up,
                UpDownType.Down => LeftUpRightDownType.Down,
                _ => LeftUpRightDownType.None,
            };

        /// <summary>
        /// Converts a UpDownType to an SortDirectionType.
        /// </summary>
        /// <returns>
        /// SortDirectionType corresponding to the given UpDownType:
        /// - Up is converted to SortDirectionType.Ascending
        /// - Down is converted to SortDirectionType.Descending
        /// - If no match, then default is SortDirectionType.None
        /// </returns>
        public SortDirectionType ToSortDirectionType()
            => upDownType switch
            {
                UpDownType.Up => SortDirectionType.Ascending,
                UpDownType.Down => SortDirectionType.Descending,
                _ => SortDirectionType.None,
            };
    }

    /// <param name="yesNoType">The YesNoType to find the opposite for.</param>
    extension(YesNoType yesNoType)
    {
        /// <summary>
        /// Gets the opposite state of the specified YesNoType.
        /// </summary>
        /// <returns>The opposite YesNoType. Returns YesNoType.None if no opposite is defined.</returns>
        public YesNoType Opposite()
            => yesNoType switch
            {
                YesNoType.Yes => YesNoType.No,
                YesNoType.No => YesNoType.Yes,
                _ => YesNoType.None,
            };
    }
}