using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utf8StringInterpolation.Tests
{
    public class Utf8StringTest
    {
        [Fact]
        public void TryFormat()
        {
            Span<byte> bytes = stackalloc byte[10];
            Utf8String.TryFormat(bytes, out var written, $"aaaa{10}").Should().BeTrue();
            bytes.Slice(0, written).ToArray().Should().Be("aaaa10");
            Utf8String.TryFormat(bytes, out _, $"aaaa{10}bbbb{4}ccccc{5}").Should().BeFalse();
        }

        [Fact]
        public void AlignedEmptyAndNullString()
        {
            var empty = "";
            string? nullString = null;
            Utf8String.Format($"[{empty,3}]").Should().Be("[   ]");
            Utf8String.Format($"[{empty,-3}]").Should().Be("[   ]");
            Utf8String.Format($"[{nullString!,3}]").Should().Be("[   ]");
            Utf8String.Format($"[{nullString!,-3}]").Should().Be("[   ]");

            Span<byte> bytes = stackalloc byte[100];
            Utf8String.TryFormat(bytes, out var written, $"[{empty,3}]").Should().BeTrue();
            written.Should().Be(5);
            bytes.Slice(0, written).ToArray().Should().Be("[   ]");

            Span<byte> tooSmall = stackalloc byte[4];
            Utf8String.TryFormat(tooSmall, out _, $"[{empty,3}]").Should().BeFalse();
        }
    }
}
