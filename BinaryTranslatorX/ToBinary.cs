using System;

namespace BinaryTranslatorX;

//------------------------------------------------------//

// BASE10 TO BINARY CONVERSION

public class ToBinary
{
    public static void Conversion()
    {
        decimal number = 0;
        bool error;

        do
        {
            error = false;

            try
            {
                Console.WriteLine("Enter a number:");
                number = decimal.Parse(Console.ReadLine()!);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Try again:" + "\n");
                error = true;
            }

        } while (error);

        // splitting
        string[] parts = number.ToString().Split('.');

        string before = parts[0];
        string after = parts.Length > 1 ? parts[1] : "";

        long part1 = before == "" ? 0 : long.Parse(before);
        long part2 = after == "" ? 0 : long.Parse(after);

        string result1 = "";
        string result2 = "";

        long rem1 = 0;

        // part1
        while (part1 != 0)
        {
            rem1 = part1 % 2;
            part1 /= 2;

            result1 += rem1;
        }

        if (result1 == "")
            result1 = "0";

        char[] reverse = result1.ToCharArray();
        Array.Reverse(reverse);
        result1 = new string(reverse);

        // part2
        decimal fraction = after == "" ? 0 : decimal.Parse("0." + after);
        int whole = 0;

        int index = 0;

        while (fraction != 0 && index < 32)
        {
            fraction *= 2;

            whole = (int)fraction;
            result2 += whole;

            fraction -= whole;
            index++;
        }

        string result = after == "" ? result1 : result1 + "." + result2;

        Console.WriteLine(result);
    }
}