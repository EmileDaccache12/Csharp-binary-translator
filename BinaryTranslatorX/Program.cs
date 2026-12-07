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