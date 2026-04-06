using Xunit;
using OldPhonePad;

namespace OldPhonePad.Tests;

public class OldPhonePadValidInputTests //10 cases
{
    [Theory]
    [InlineData("2#", "A")]
    [InlineData("22#", "B")]
    [InlineData("222#", "C")]
    [InlineData("3#", "D")]
    [InlineData("33#", "E")]
    [InlineData("333#", "F")]
    [InlineData("7#", "P")]
    [InlineData("77#", "Q")]
    [InlineData("777#", "R")]
    [InlineData("7777#", "S")]
    public void Should_ReturnExpectedCharacter_ForBasicSingleKeySelection(string input, string expected) //4 cases
    {
        // Act
        var result = PhonePadProcessor.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("2222#", "A")]
    [InlineData("222222#", "C")]
    [InlineData("77777#", "P")]
    [InlineData("77777777#", "S")]
    public void Should_CycleCharacters_WhenPressCountExceedsKeyLength(string input, string expected) //3 cases
    {
        // Act
        var result = PhonePadProcessor.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("23#", "AD")]
    [InlineData("234#", "ADG")]
    [InlineData("6688555 555#", "NULL")]
    public void Should_ProcessMultipleCharacters_WhenKeysChange(string input, string expected) //4 cases
    {
        // Act
        var result = PhonePadProcessor.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("2 2#", "AA")]
    [InlineData("22 2#", "BA")]
    [InlineData("2 22 222#", "ABC")]
    [InlineData("44 444#", "HI")]
    public void Should_UseSpaceAsPause_ForSameKeyCharacters(string input, string expected) //5 cases
    {
        // Act
        var result = PhonePadProcessor.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("2*#", "")]
    [InlineData("227*#", "B")]
    [InlineData("23*#", "A")]
    [InlineData("23*3#", "AD")]
    [InlineData("2 2*#", "A")]
    public void Should_HandleBackspaceCorrectly(string input, string expected) // 7 cases
    {
        // Act
        var result = PhonePadProcessor.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("#", "")]
    [InlineData("*#", "")]
    [InlineData("***#", "")]
    [InlineData("22**#", "")]
    [InlineData("23***#", "")]
    [InlineData(" #", "")]
    [InlineData("   #", "")]
    public void Should_ReturnEmptyOrRemainStable_ForEmptyEffectiveInput(string input, string expected)
    {
        // Act
        var result = PhonePadProcessor.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("33#", "E")]
    [InlineData("4433555 555666#", "HELLO")]
    [InlineData("8 88777444666*664#", "TURING")]
    [InlineData("2 22 222 3 33 333#", "ABCDEF")]
    public void Should_HandleRealisticUserScenarios(string input, string expected)
    {
        // Act
        var result = PhonePadProcessor.OldPhonePad(input);

        // Assert
        Assert.Equal(expected, result);
    }
}