// ReSharper disable once CheckNamespace
namespace System;

[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ByteSizeExtensions
{
    /// <param name="value">The size in bytes.</param>
    extension(decimal value)
    {
        /// <summary>
        /// Returns an instance of <see cref="ByteSize"/> that represents the specified size.
        /// </summary>
        /// <returns>An instance of <see cref="ByteSize"/> that represents the specified size.</returns>
        public ByteSize Bytes()
            => value;
    }

    /// <param name="value">The size in bytes.</param>
    extension(double value)
    {
        /// <summary>
        /// Returns an instance of <see cref="ByteSize"/> that represents the specified size.
        /// </summary>
        /// <returns>An instance of <see cref="ByteSize"/> that represents the specified size.</returns>
        public ByteSize Bytes()
            => value;
    }

    /// <param name="value">The size in bytes.</param>
    extension(float value)
    {
        /// <summary>
        /// Returns an instance of <see cref="ByteSize"/> that represents the specified size.
        /// </summary>
        /// <returns>An instance of <see cref="ByteSize"/> that represents the specified size.</returns>
        public ByteSize Bytes()
            => value;
    }

    /// <param name="value">The size in bytes.</param>
    extension(int value)
    {
        /// <summary>
        /// Returns an instance of <see cref="ByteSize"/> that represents the specified size.
        /// </summary>
        /// <returns>An instance of <see cref="ByteSize"/> that represents the specified size.</returns>
        public ByteSize Bytes()
            => value;
    }

    /// <param name="value">The size in bytes.</param>
    extension(uint value)
    {
        /// <summary>
        /// Returns an instance of <see cref="ByteSize"/> that represents the specified size.
        /// </summary>
        /// <returns>An instance of <see cref="ByteSize"/> that represents the specified size.</returns>
        public ByteSize Bytes()
            => value;
    }

    /// <param name="value">The size in bytes.</param>
    extension(long value)
    {
        /// <summary>
        /// Returns an instance of <see cref="ByteSize"/> that represents the specified size.
        /// </summary>
        /// <returns>An instance of <see cref="ByteSize"/> that represents the specified size.</returns>
        public ByteSize Bytes()
            => value;
    }

    /// <param name="value">The size in bytes.</param>
    extension(ulong value)
    {
        /// <summary>
        /// Returns an instance of <see cref="ByteSize"/> that represents the specified size.
        /// </summary>
        /// <returns>An instance of <see cref="ByteSize"/> that represents the specified size.</returns>
        public ByteSize Bytes()
            => value;
    }
}