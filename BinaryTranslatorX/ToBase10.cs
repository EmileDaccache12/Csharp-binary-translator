using System;

namespace BinaryTranslatorX;

//-------------------------------------------------------------------//

// BINARY TO BASE10 CONVERSION

public class ToBase10
{
    public static void Conversion()
    {
        // initialization

        string number;
        bool valid;

        do
        {
            valid = true;

            Console.Write("Input binary number: ");
            number = Console.ReadLine()!;

            foreach (char digit in number)
            {
                if (digit != '0' && digit != '1' && digit != '.' && digit != ' ')
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
            {
                Console.WriteLine("Invalid input! Binary numbers can only contain 0 and 1.\n");
            }

        } while (!valid);

        // conversion

        string[] parts = number.Split('.');

        string before = parts[0];
        string after = parts.Length > 1 ? parts[1] : "";

        char[] beforeArray = before.ToCharArray();
        char[] afterArray = after.ToCharArray();

        Array.Reverse(beforeArray);

        decimal index = 1;

        // before decimal

        decimal result1 = 0;

        foreach (char num in beforeArray)
        {
            if (num == '1') result1 += index;
            index *= 2;
        }

        // after decimal

        index = 1;

        decimal result2 = 0;

        foreach (char num in afterArray)
        {
            index /= 2;
            if (num == '1') result2 += index;
        }

        // output

        Console.WriteLine(result1 + result2);
    }
}