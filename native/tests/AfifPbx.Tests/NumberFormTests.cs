using AfifPbx.Calls;
using Xunit;

namespace AfifPbx.Tests;

public class NumberFormTests
{
    [Theory]
    [InlineData("96265339421", "+96265339421")]      // home landline, "+" lost by the phone app
    [InlineData("962797145155", "+962797145155")]    // mobile, "+" lost
    [InlineData(" 962797145155", "+962797145155")]   // "+" decoded as a space
    [InlineData("+962797145155", "+962797145155")]
    [InlineData("00962797145155", "00962797145155")]
    [InlineData("0797145155", "0797145155")]
    [InlineData("065339421", "065339421")]
    [InlineData("100", "100")]
    public void Numbers_without_plus_but_with_jordan_code_become_international(string dialed, string expected)
        => Assert.Equal(expected, CallManager.InternationalForm(dialed));
}
