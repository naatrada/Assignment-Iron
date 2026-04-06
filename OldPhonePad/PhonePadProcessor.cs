using System;
using System.Collections.Generic;
using System.Text;

namespace OldPhonePad;
public static class PhonePadProcessor
{
    private static readonly Dictionary<char, string> KeyMappings = new()
    {
        ['2'] = "ABC",
        ['3'] = "DEF",
        ['4'] = "GHI",
        ['5'] = "JKL",
        ['6'] = "MNO",
        ['7'] = "PQRS",
        ['8'] = "TUV",
        ['9'] = "WXYZ"
    };

    public static string OldPhonePad(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        var output = new StringBuilder();
        var currentSequence = new StringBuilder();

        foreach (char currentChar in input)
        {
            switch (currentChar)
            {
                case '#':
                    CommitSequence(currentSequence, output);
                    return output.ToString();

                case ' ':
                    // Space means: finish the current character sequence.
                    CommitSequence(currentSequence, output);
                    break;

                case '*':
                    // First commit any pending character before applying backspace.
                    CommitSequence(currentSequence, output);

                    if (output.Length > 0)
                    {
                        output.Length--;
                    }
                    break;

                default:
                    if (!char.IsDigit(currentChar) || currentChar is < '2' or > '9')
                    {
                        throw new ArgumentException(
                            $"Invalid character '{currentChar}' in input. Only digits 2-9, space, *, and # are allowed.");
                    }

                    // If the current digit changes, the previous sequence is complete.
                    if (currentSequence.Length > 0 && currentSequence[0] != currentChar)
                    {
                        CommitSequence(currentSequence, output);
                    }

                    currentSequence.Append(currentChar);
                    break;
            }
        }

        // Per requirements, input always ends with '#'.
        // This fallback makes the function more robust if malformed input is passed.
        CommitSequence(currentSequence, output);
        return output.ToString();
    }

    private static void CommitSequence(StringBuilder currentSequence, StringBuilder output)
    {
        if (currentSequence.Length == 0)
        {
            return;
        }

        char digit = currentSequence[0];
        int pressCount = currentSequence.Length;

        if (!KeyMappings.TryGetValue(digit, out string? letters))
        {
            throw new ArgumentException($"Digit '{digit}' does not map to any letters.");
        }

        int letterIndex = (pressCount - 1) % letters.Length;
        output.Append(letters[letterIndex]);

        currentSequence.Clear();
    }
}