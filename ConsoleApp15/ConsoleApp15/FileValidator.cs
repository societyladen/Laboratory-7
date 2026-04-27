using System;
using System.IO;

public static class FileValidator
{
    public static int ValidateInt(string prompt, int min, int max)
    {
        int result;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!int.TryParse(input, out result))
            {
                Console.WriteLine("Ошибка: Введите целое число!");
                continue;
            }

            if (result < min || result > max)
            {
                Console.WriteLine("Ошибка: Число должно быть от " + min + " до " + max + "!");
                continue;
            }

            return result;
        }
    }

    public static int ValidateInt(string prompt)
    {
        int result;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!int.TryParse(input, out result))
            {
                Console.WriteLine("Ошибка: Введите целое число!");
                continue;
            }

            return result;
        }
    }

    public static int ValidatePositiveInt(string prompt)
    {
        int result;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!int.TryParse(input, out result))
            {
                Console.WriteLine("Ошибка: Введите целое число!");
                continue;
            }

            if (result < 1)
            {
                Console.WriteLine("Ошибка: Число должно быть больше 0!");
                continue;
            }

            return result;
        }
    }

    public static string ValidateNonEmptyString(string prompt)
    {
        string result;
        while (true)
        {
            Console.Write(prompt);
            result = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(result))
            {
                Console.WriteLine("Ошибка: Поле не может быть пустым!");
                continue;
            }
            return result;
        }
    }

    public static bool HasLatinLetters(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
            {
                return true;
            }
        }
        return false;
    }

    public static bool FileExists(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("Ошибка: Файл " + path + " не найден!");
            return false;
        }
        return true;
    }

    public static string ValidateTextFile(string prompt)
    {
        string result;
        while (true)
        {
            Console.Write(prompt);
            result = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(result))
            {
                Console.WriteLine("Ошибка: Поле не может быть пустым!");
                continue;
            }
            if (!result.EndsWith(".txt"))
            {
                Console.WriteLine("Ошибка: Текстовый файл должен иметь расширение .txt");
                continue;
            }
            return result;
        }
    }

    public static string ValidateBinaryFile(string prompt)
    {
        string result;
        while (true)
        {
            Console.Write(prompt);
            result = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(result))
            {
                Console.WriteLine("Ошибка: Поле не может быть пустым!");
                continue;
            }
            if (!result.EndsWith(".bin"))
            {
                Console.WriteLine("Ошибка: Бинарный файл должен иметь расширение .bin");
                continue;
            }
            return result;
        }
    }
}