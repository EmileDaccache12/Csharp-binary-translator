using System;

namespace BinaryTranslatorX;

public class BTA
{
    public static void Conversion()
    {
        string number;
        string output = "";
        bool valid;

        // INPUT CHECKING

        do
        {
            valid = true;

            Console.Write("Input binary: ");
            number = Console.ReadLine()!;

            foreach (char digit in number)
            {
                if (digit != '0' && digit != '1' && digit != ' ')
                {
                    valid = false;
                    break;
                }
            }

            if (number.Replace(" ", "").Length % 8 != 0 || number.Replace(" ", "").Length == 0)
            {
                valid = false;
            }

            if (!valid)
            {
                Console.WriteLine("Invalid input!\n");
            }

        } while (!valid);

        // CONVERSION

        string[] parts = number.Split(' ');

        foreach (string part in parts)
        {
            if (part.Length == 8)
            {
                int ascii = Convert.ToInt32(part, 2);
                output += (char)ascii;
            }
        }

        Console.WriteLine(output);
    }
}