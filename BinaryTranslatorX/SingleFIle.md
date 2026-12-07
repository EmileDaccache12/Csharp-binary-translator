# by Emile Daccache

--- BINARY TRANSLATOR ---

# FEATURES:
1. Binary to Base10
2. Base10 to Binary
3. Binary to Alphabet
4. Alphabet to Binary


# FULL CODE # FULL CODE # FULL CODE # FULL CODE # FULL CODE #


```csharp

using System;
using System.Globalization;

namespace BinaryTranslatorX;

//-------------------------------------------------------------------//

// MAKE CLASS

public class Make
{
    public static void New()
    {
        Console.Write("\n");
    }

    public static void New2()
    {
        Console.WriteLine("\n");
    }

    public static void Separator()
    {
        Console.WriteLine("----------------------------");
    }
}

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

//-------------------------------------------------------------------//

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

//-------------------------------------------------------------------//

// BINARY TO ALPHABET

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

//-------------------------------------------------------------------//

// ALPHABET TO BINARY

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

//-------------------------------------------------------------------//

// PROGRAM CLASS

class Program
{
    //again method
    public static bool Again()
    {
        Make.New();
        Make.Separator();
        Console.Write("Continue? (y/n) ");
        string choice = Console.ReadLine()!;

        if (choice == "y")
        {
            Console.Clear();
            return true;
        }
        else return false;
    }

    //main method
    static void Main(string[] args)
    {
        Console.Clear();
        Make.Separator();
        Console.WriteLine(">>>> Binary Translator <<<<");
        Make.Separator();
        Make.New2();

        while (true)
        {
            Console.WriteLine("Choose from the below:\n");

            string[] options =
            [
                "1. Binary To Base10",
                "2. Base10 To Binary",
                "3. Binary to Alphabet",
                "4. Alphabet to Binary",
                "5. exit"
            ];

            foreach (string option in options)
                Console.WriteLine(option);

            Console.Write("\nChoice: ");
            string choice = Console.ReadLine()!;

            switch (choice)
            {
                case "5":
                case "exit":
                    return;

                case "1":
                case "Binary To Base10":
                    ToBase10.Conversion();
                    if (!Again()) return;
                    break;

                case "2":
                case "Base10 To Binary":
                    ToBinary.Conversion();
                    if (!Again()) return;
                    break;

                case "3":
                case "Binary to Alphabet":
                    BTA.Conversion();
                    if (!Again()) return;
                    break;

                case "4":
                case "Alphabet to Binary":
                    ATB.Conversion();
                    if (!Again()) return;
                    break;
            }
        }
    }
}

```