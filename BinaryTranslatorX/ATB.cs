
using System;

namespace BinaryTranslatorX;

public class ATB
{
    public static void Conversion()
    {
        char[] upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        char[] lower = "abcdefghijklmnopqrstuvwxyz".ToCharArray();

        int index1 = 65;
        int index2 = 97;

        string userinput;
        string output = "";
        bool valid;

        // INPUT CHECKING

        do
        {
            valid = true;

            Console.Write("Input text: ");
            userinput = Console.ReadLine()!;

            foreach (char character in userinput)
            {
                if (!char.IsLetter(character) && !char.IsPunctuation(character) && character != ' ')
                {
                    valid = false;
                    break;
                }

                if (character > 127)
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
            {
                Console.WriteLine("Invalid input!\n");
            }

        } while (!valid);

        // CONVERSION

        foreach (char character in userinput)
        {
            if (character == ' ')
            {
                output += "00100000 ";
                continue;
            }

            for (int num = 0; num < upper.Length; num++)
            {
                if (character == upper[num])
                {
                    int ascii = index1 + num;
                    string binary = Convert.ToString(ascii, 2);

                    while (binary.Length != 8) binary = "0" + binary;
                    output += binary + " ";

                    break;
                }

                else if (character == lower[num])
                {
                    int ascii = index2 + num;
                    string binary = Convert.ToString(ascii, 2);

                    while (binary.Length != 8) binary = "0" + binary;
                    output += binary + " ";

                    break;
                }
            }

            if (char.IsPunctuation(character))
            {
                int ascii = (int)character;
                string binary = Convert.ToString(ascii, 2);

                while (binary.Length != 8) binary = "0" + binary;
                output += binary + " ";
            }
        }

        Console.WriteLine(output);
    }
}
