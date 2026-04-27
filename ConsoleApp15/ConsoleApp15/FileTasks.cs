using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

public static class FileTasks
{
    private static Random _random = new Random();
    private static string[] toyNames = { "Конструктор", "Кукла", "Машинка", "Мяч", "Пазл", "Робот", "Медвежонок", "Пирамидка", "Кубики", "Лото" };

    // ========== ЗАДАНИЕ 1 ==========
    public static void FillFileSingleNumbers(string path, int count, int min, int max)
    {
        StreamWriter writer = null;

        try
        {
            writer = new StreamWriter(path);
            Console.WriteLine("Сгенерированные числа:");
            for (int i = 0; i < count; i++)
            {
                int number = _random.Next(min, max + 1);
                writer.WriteLine(number);
                Console.WriteLine("  " + number);
            }
        }
        finally
        {
            if (writer != null)
            {
                writer.Close();
            }
        }
        Console.WriteLine("Файл " + path + " заполнен " + count + " случайными числами");
    }

    public static double Task1_AvgBetweenMaxMin(string path)
    {
        if (!FileValidator.FileExists(path))
        {
            return 0;
        }

        string[] lines = File.ReadAllLines(path);

        if (lines.Length == 0)
        {
            return 0;
        }

        int max = int.Parse(lines[0]);
        int min = int.Parse(lines[0]);

        Console.WriteLine("Числа из файла:");
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i] != null && lines[i] != "")
            {
                int num = int.Parse(lines[i]);
                Console.WriteLine("  " + num);
                if (num > max)
                {
                    max = num;
                }
                if (num < min)
                {
                    min = num;
                }
            }
        }

        Console.WriteLine("Максимум: " + max + ", Минимум: " + min);
        return (double)(max + min) / 2.0;
    }

    // ========== ЗАДАНИЕ 2 ==========
    public static void FillFileMultipleNumbers(string path, int lines, int numbersPerLine, int min, int max)
    {
        StreamWriter writer = null;

        try
        {
            writer = new StreamWriter(path);
            Console.WriteLine("Сгенерированные строки:");
            for (int i = 0; i < lines; i++)
            {
                string line = "";
                for (int j = 0; j < numbersPerLine; j++)
                {
                    int number = _random.Next(min, max + 1);
                    line = line + number;
                    if (j < numbersPerLine - 1)
                    {
                        line = line + " ";
                    }
                }
                writer.WriteLine(line);
                Console.WriteLine("  " + line);
            }
        }
        finally
        {
            if (writer != null)
            {
                writer.Close();
            }
        }
        Console.WriteLine("Файл " + path + " заполнен " + lines + " строками по " + numbersPerLine + " чисел");
    }

    public static long Task2_ProductOfEven(string path)
    {
        if (!FileValidator.FileExists(path))
        {
            return 0;
        }

        string[] lines = File.ReadAllLines(path);
        long product = 1;
        bool hasEven = false;
        string evenNumbers = "";

        Console.WriteLine("Числа из файла:");
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i] == null || lines[i] == "")
            {
                continue;
            }

            string[] parts = lines[i].Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < parts.Length; j++)
            {
                int num = int.Parse(parts[j]);
                Console.Write("  " + num);

                if (num % 2 == 0)
                {
                    product = product * num;
                    hasEven = true;
                    evenNumbers = evenNumbers + num + " ";
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine("Чётные числа: " + evenNumbers);
        Console.WriteLine("Произведение чётных: " + product);

        if (!hasEven)
        {
            Console.WriteLine("Чётных элементов нет.");
            return 0;
        }

        return product;
    }

    // ========== ЗАДАНИЕ 3 ==========
    public static void FillTextFile(string path, string[] lines)
    {
        File.WriteAllLines(path, lines);
        Console.WriteLine("Введённые строки:");
        for (int i = 0; i < lines.Length; i++)
        {
            Console.WriteLine("  " + lines[i]);
        }
        Console.WriteLine("Файл " + path + " заполнен " + lines.Length + " строками");
    }

    public static void Task3_FilterNoLatinLines(string inputPath, string outputPath)
    {
        string[] lines = File.ReadAllLines(inputPath);
        List<string> filtered = new List<string>();

        Console.WriteLine("Проверка строк на наличие латинских букв:");
        for (int i = 0; i < lines.Length; i++)
        {
            bool hasLatin = FileValidator.HasLatinLetters(lines[i]);
            Console.WriteLine("  \"" + lines[i] + "\" -> " + (hasLatin ? "есть латиница (НЕ подходит)" : "нет латиницы (подходит)"));
            if (!hasLatin)
            {
                filtered.Add(lines[i]);
            }
        }

        File.WriteAllLines(outputPath, filtered.ToArray());
        Console.WriteLine("Строк без латинских букв: " + filtered.Count);
        Console.WriteLine("Результат сохранён в " + outputPath);
    }

    // ========== ЗАДАНИЕ 4 ==========
    public static void FillBinaryFile(string path, int count, int min, int max)
    {
        BinaryWriter writer = null;

        try
        {
            writer = new BinaryWriter(File.Open(path, FileMode.Create));
            Console.WriteLine("Сгенерированные числа:");
            for (int i = 0; i < count; i++)
            {
                int number = _random.Next(min, max + 1);
                writer.Write(number);
                Console.WriteLine("  " + number);
            }
        }
        finally
        {
            if (writer != null)
            {
                writer.Close();
            }
        }
        Console.WriteLine("Бинарный файл " + path + " заполнен " + count + " числами");
    }

    public static int Task4_CountOddSquares(string path)
    {
        if (!FileValidator.FileExists(path))
        {
            return 0;
        }

        BinaryReader reader = null;
        int count = 0;

        try
        {
            reader = new BinaryReader(File.Open(path, FileMode.Open));
            Console.WriteLine("Числа из бинарного файла:");
            Console.WriteLine("Нечётные числа и их квадраты:");

            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                int num = reader.ReadInt32();
                Console.WriteLine("  " + num);

                if (num % 2 != 0)
                {
                    count++;
                    Console.WriteLine("    -> нечётное, квадрат = " + (num * num));
                }
            }
        }
        finally
        {
            if (reader != null)
            {
                reader.Close();
            }
        }

        Console.WriteLine("Количество нечётных чисел: " + count);
        return count;
    }

    // ========== ЗАДАНИЕ 5 ==========
    public static void FillBinaryFileWithToys(string path, int count)
    {
        List<Toy> toys = new List<Toy>();

        Console.WriteLine("Сгенерированные игрушки:");
        for (int i = 0; i < count; i++)
        {
            string name = toyNames[_random.Next(toyNames.Length)];
            int price = _random.Next(100, 5000);
            int minAge = _random.Next(0, 10);
            int maxAge = _random.Next(minAge, 18);

            toys.Add(new Toy(name, price, minAge, maxAge));
            Console.WriteLine("  " + (i + 1) + ". " + toys[i].ToString());
        }

        // XML сериализация
        XmlSerializer serializer = new XmlSerializer(typeof(Toy[]));
        string xmlFile = Path.ChangeExtension(path, ".xml");
        FileStream fs = null;
        try
        {
            fs = new FileStream(xmlFile, FileMode.Create);
            serializer.Serialize(fs, toys);
        }
        finally
        {
            if (fs != null)
            {
                fs.Close();
            }
        }
        Console.WriteLine("XML файл " + xmlFile + " создан!");

        // Бинарная запись
        BinaryWriter writer = null;
        try
        {
            writer = new BinaryWriter(File.Open(path, FileMode.Create));
            for (int i = 0; i < toys.Count; i++)
            {
                writer.Write(toys[i].Name);
                writer.Write(toys[i].Price);
                writer.Write(toys[i].MinAge);
                writer.Write(toys[i].MaxAge);
            }
        }
        finally
        {
            if (writer != null)
            {
                writer.Close();
            }
        }
        Console.WriteLine("Бинарный файл " + path + " создан! Записано " + count + " игрушек.");
    }

    public static Toy[] ReadBinaryToys(string path)
    {
        if (!FileValidator.FileExists(path))
        {
            return new Toy[0];
        }

        List<Toy> toys = new List<Toy>();
        BinaryReader reader = null;

        try
        {
            reader = new BinaryReader(File.Open(path, FileMode.Open));
            Console.WriteLine("Чтение игрушек из бинарного файла:");
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                string name = reader.ReadString();
                int price = reader.ReadInt32();
                int minAge = reader.ReadInt32();
                int maxAge = reader.ReadInt32();
                toys.Add(new Toy(name, price, minAge, maxAge));
                Console.WriteLine("  " + toys[toys.Count - 1].ToString());
            }
        }
        catch (EndOfStreamException)
        {
        }
        finally
        {
            if (reader != null)
            {
                reader.Close();
            }
        }

        return toys.ToArray();
    }

    public static string Task5_ExpensiveToyForAgeUnder4(string path)
    {
        Toy[] toys = ReadBinaryToys(path);

        if (toys.Length == 0)
        {
            Console.WriteLine("Файл пуст или не содержит данных.");
            return "";
        }

        List<Toy> suitableToys = new List<Toy>();
        Console.WriteLine("Фильтрация игрушек для детей до 4 лет (MaxAge <= 4):");
        for (int i = 0; i < toys.Length; i++)
        {
            if (toys[i].MaxAge <= 4)
            {
                suitableToys.Add(toys[i]);
                Console.WriteLine("  + " + toys[i].Name + " (MaxAge=" + toys[i].MaxAge + ", цена=" + toys[i].Price + ")");
            }
            else
            {
                Console.WriteLine("  - " + toys[i].Name + " (MaxAge=" + toys[i].MaxAge + " > 4)");
            }
        }

        if (suitableToys.Count == 0)
        {
            Console.WriteLine("Нет игрушек для детей до 4 лет.");
            return "";
        }

        Toy mostExpensive = suitableToys[0];
        for (int i = 1; i < suitableToys.Count; i++)
        {
            if (suitableToys[i].Price > mostExpensive.Price)
            {
                mostExpensive = suitableToys[i];
            }
        }

        Console.WriteLine("Подходящих игрушек для детей до 4 лет: " + suitableToys.Count);
        Console.WriteLine("Самая дорогая: " + mostExpensive.ToString());

        return mostExpensive.Name;
    }
}