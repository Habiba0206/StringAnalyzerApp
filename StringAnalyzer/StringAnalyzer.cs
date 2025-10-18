using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

namespace StringAnalyzerApp;

public class StringAnalyzer
{
    public int MaxUnequalConsecutiveChars(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return 0;
        }

        int max = 0, start = 0;

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = start; j < i; j++)
            {
                if (input[j] == input[i])
                {
                    start = j + 1;
                    break;
                }
            }

            max = Math.Max(max, i - start + 1);
        }

        return max;
    }

    public int MaxConsecutiveIdenticalLetters(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return 0;
        }

        int run = 0, max = 0;
        char prev = '\0';

        foreach (var c in input)
        {
            if (char.IsLetter(c))
            {
                if (c == prev)
                {
                    run++;
                }
                else
                {
                    run = 1;
                }

                max = Math.Max(max, run);
                prev = c;
            }
            else 
            {
                prev = '\0';
            }
        }

        return max;
    }

    public int MaxConsecutiveIdenticalDigits(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return 0;
        }

        int run = 0, max = 0;
        char prev = '\0';

        foreach (var c in input)
        {
            if (char.IsDigit(c))
            {
                if (c == prev)
                {
                    run++;
                }
                else
                {
                    run = 1;
                }

                max = Math.Max(max, run);
                prev = c;
            }
            else
            {
                prev = '\0';
            }
        }

        return max;
    }
}