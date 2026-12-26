using System.Globalization;
#if NET8_0_OR_GREATER
using System.Text;
#endif
using FluentAssertions;

namespace Utf8StringInterpolation.Tests
{
    public class FormatProviderAlignmentTest
    {
        static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
        static readonly CultureInfo DeDe = CultureInfo.GetCultureInfo("de-DE");

#if NET8_0_OR_GREATER
        static CultureInfo CreateCustomCulture()
        {
            var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            culture.NumberFormat.NumberDecimalSeparator = ";";
            culture.NumberFormat.NumberGroupSeparator = "'";
            culture.NumberFormat.NegativeSign = "~";
            return culture;
        }

        static byte[] FormatGeneric<T>(IFormatProvider? provider, T value, int alignment = 0, string? format = null)
        {
            using var buffer = Utf8String.CreateWriter(out var writer, provider);
            writer.AppendFormatted(value, alignment, format);
            writer.Flush();
            return buffer.ToArray();
        }
        [Fact]
        public void PositiveAlignment_ExplicitFormatProvider_WithGAndNumericFormats()
        {
            var custom = CreateCustomCulture();
            const double d = 1234.56;
            const float f = 12.5f;
            const decimal m = 1234.56m;
            double? nullableDouble = 1234.56;

            {
                using var buffer = Utf8String.CreateWriter(out var writer, EnUs);
                writer.AppendFormat($"{d,12:G}|{d,12:F2}|{d,12:N2}|{d,-12:G}|{f,8:G}|{m,12:G}|{nullableDouble,12:G}");
                writer.Flush();
                buffer.ToArray().Should().Be("     1234.56|     1234.56|    1,234.56|1234.56     |    12.5|     1234.56|     1234.56");
            }

            {
                using var buffer = Utf8String.CreateWriter(out var writer, DeDe);
                writer.AppendFormat($"{d,12:G}|{d,12:F2}|{d,12:N2}|{d,-12:G}|{f,8:G}|{m,12:G}|{nullableDouble,12:G}");
                writer.Flush();
                buffer.ToArray().Should().Be("     1234,56|     1234,56|    1.234,56|1234,56     |    12,5|     1234,56|     1234,56");
            }

            {
                using var buffer = Utf8String.CreateWriter(out var writer, custom);
                writer.AppendFormat($"{d,12:G}|{d,12:F2}|{d,12:N2}|{d,-12:G}|{f,8:G}|{m,12:G}|{nullableDouble,12:G}");
                writer.Flush();
                buffer.ToArray().Should().Be("     1234;56|     1234;56|    1'234;56|1234;56     |    12;5|     1234;56|     1234;56");
            }
        }

        [Fact]
        public void ExplicitFormatProvider_NoFormat_WithAndWithoutAlignment()
        {
            var custom = CreateCustomCulture();
            const double d = 1234.56;
            const float f = 12.5f;
            const decimal m = 1234.56m;
            const int n = -42;

            {
                using var buffer = Utf8String.CreateWriter(out var writer, EnUs);
                writer.AppendFormat($"{d}|{d,12}|{d,-12}|{f}|{m}|{n}|{n,6}");
                writer.Flush();
                buffer.ToArray().Should().Be("1234.56|     1234.56|1234.56     |12.5|1234.56|-42|   -42");
            }

            {
                using var buffer = Utf8String.CreateWriter(out var writer, DeDe);
                writer.AppendFormat($"{d}|{d,12}|{d,-12}|{f}|{m}|{n}|{n,6}");
                writer.Flush();
                buffer.ToArray().Should().Be("1234,56|     1234,56|1234,56     |12,5|1234,56|-42|   -42");
            }

            {
                using var buffer = Utf8String.CreateWriter(out var writer, custom);
                writer.AppendFormat($"{d}|{d,12}|{d,-12}|{f}|{m}|{n}|{n,6}");
                writer.Flush();
                buffer.ToArray().Should().Be("1234;56|     1234;56|1234;56     |12;5|1234;56|~42|   ~42");
            }

            FormatGeneric(EnUs, d).Should().Be("1234.56");
            FormatGeneric(DeDe, d).Should().Be("1234,56");
            FormatGeneric(custom, d).Should().Be("1234;56");

            FormatGeneric(EnUs, d, alignment: 12).Should().Be("     1234.56");
            FormatGeneric(DeDe, d, alignment: 12).Should().Be("     1234,56");
            FormatGeneric(custom, d, alignment: 12).Should().Be("     1234;56");

            FormatGeneric(EnUs, d, alignment: 12, format: "G").Should().Be("     1234.56");
            FormatGeneric(DeDe, d, alignment: 12, format: "G").Should().Be("     1234,56");
            FormatGeneric(custom, d, alignment: 12, format: "G").Should().Be("     1234;56");

            FormatGeneric(EnUs, n).Should().Be("-42");
            FormatGeneric(custom, n).Should().Be("~42");
            FormatGeneric(custom, n, alignment: 6).Should().Be("   ~42");
        }

        [Fact]
        public void DefaultProvider_UsesCurrentCulture_WithAndWithoutAlignment()
        {
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = DeDe;

                const double d = 1234.56;
                Utf8String.Format($"{d}").Should().Be("1234,56");
                Utf8String.Format($"{d,12}").Should().Be("     1234,56");
                FormatGeneric<double>(null, d).Should().Be("1234,56");
                FormatGeneric<double>(null, d, alignment: 12).Should().Be("     1234,56");

                using var buffer = Utf8String.CreateWriter(out var writer);
                writer.AppendFormat($"{d}|{d,12}");
                writer.Flush();
                buffer.ToArray().Should().Be("1234,56|     1234,56");
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }
#endif

        [Fact]
        public void PositiveAlignment_ExplicitFormatProvider_DateTime()
        {
            var dt = new DateTime(2024, 1, 2);
            var expectedEn = string.Format(EnUs, "{0,14:d}|{0,-14:d}|{0:d}", dt);
            var expectedDe = string.Format(DeDe, "{0,14:d}|{0,-14:d}|{0:d}", dt);
            expectedEn.Should().NotBe(expectedDe);

            {
                using var buffer = Utf8String.CreateWriter(out var writer, EnUs);
                writer.AppendFormat($"{dt,14:d}|{dt,-14:d}|{dt:d}");
                writer.Flush();
                buffer.ToArray().Should().Be(expectedEn);
            }

            {
                using var buffer = Utf8String.CreateWriter(out var writer, DeDe);
                writer.AppendFormat($"{dt,14:d}|{dt,-14:d}|{dt:d}");
                writer.Flush();
                buffer.ToArray().Should().Be(expectedDe);
            }
        }

        [Fact]
        public void PositiveAlignment_ExplicitFormatProvider_CustomFormattables()
        {
            var formattable = new FormattableOnly();
            AssertFormattable(formattable);

#if NET6_0_OR_GREATER
            var spanFormattable = new SpanFormattableOnly();
            AssertFormattable(spanFormattable);
#endif

#if NET8_0_OR_GREATER
            var utf8SpanFormattable = new Utf8SpanFormattableOnly();
            AssertFormattable(utf8SpanFormattable);
#endif
        }

        static void AssertFormattable<T>(T value)
        {
            {
                using var buffer = Utf8String.CreateWriter(out var writer, EnUs);
                writer.AppendFormat($"{value,15:G}|{value,15}|{value,-15:G}|{value:G}|{value}");
                writer.Flush();
                buffer.ToArray().Should().Be("        en-US:G|     en-US:null|en-US:G        |en-US:G|en-US:null");
            }

            {
                using var buffer = Utf8String.CreateWriter(out var writer, DeDe);
                writer.AppendFormat($"{value,15:G}|{value,15}|{value,-15:G}|{value:G}|{value}");
                writer.Flush();
                buffer.ToArray().Should().Be("        de-DE:G|     de-DE:null|de-DE:G        |de-DE:G|de-DE:null");
            }
        }

        readonly struct FormattableOnly : IFormattable
        {
            public string ToString(string? format, IFormatProvider? formatProvider)
            {
                var culture = (formatProvider as CultureInfo)?.Name ?? "null";
                return $"{culture}:{format ?? "null"}";
            }
        }

#if NET6_0_OR_GREATER
        readonly struct SpanFormattableOnly : ISpanFormattable
        {
            public string ToString(string? format, IFormatProvider? formatProvider)
            {
                var culture = (formatProvider as CultureInfo)?.Name ?? "null";
                return $"{culture}:{format ?? "null"}";
            }

            public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
            {
                var text = ToString(format.IsEmpty ? null : format.ToString(), provider);
                if (destination.Length < text.Length)
                {
                    charsWritten = 0;
                    return false;
                }
                text.AsSpan().CopyTo(destination);
                charsWritten = text.Length;
                return true;
            }
        }
#endif

#if NET8_0_OR_GREATER
        readonly struct Utf8SpanFormattableOnly : IUtf8SpanFormattable
        {
            public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
            {
                var culture = (provider as CultureInfo)?.Name ?? "null";
                var text = $"{culture}:{(format.IsEmpty ? "null" : format.ToString())}";
                var count = Encoding.UTF8.GetByteCount(text);
                if (utf8Destination.Length < count)
                {
                    bytesWritten = 0;
                    return false;
                }
                bytesWritten = Encoding.UTF8.GetBytes(text.AsSpan(), utf8Destination);
                return true;
            }
        }
#endif
    }
}
