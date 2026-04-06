using Xunit;
using OldPhonePad;

namespace OldPhonePad.Tests;

public class OldPhonePadInvalidInputTests
{
    [Theory]
    [InlineData("1#")]
    [InlineData("0#")]
    [InlineData("2@#")]
    [InlineData("A#")]
    [InlineData("9!#")]
    public void Should_ThrowArgumentException_ForUnsupportedInputCharacters(string input)
    {
        // Act + Assert
        Assert.Throws<ArgumentException>(() => PhonePadProcessor.OldPhonePad(input));
    }
}