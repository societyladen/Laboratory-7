internal class Program
{
    private static void Main(string[] args)
    {
        // ЗАДАНИЕ 1
        Console.WriteLine("=== ЗАДАНИЕ 1 ===");
        string path1 = FileValidator.ValidateTextFile("Введите имя файла: ");
        int count1 = FileValidator.ValidatePositiveInt("Сколько чисел? ");
        int min1 = FileValidator.ValidateInt("Минимальное значение: ");
        int max1 = FileValidator.ValidateInt("Максимальное значение: ");
        FileTasks.FillFileSingleNumbers(path1, count1, min1, max1);
        double avg = FileTasks.Task1_AvgBetweenMaxMin(path1);
        Console.WriteLine("Среднее между максимумом и минимумом: " + avg);
        Console.WriteLine();

        // ЗАДАНИЕ 2
        Console.WriteLine("=== ЗАДАНИЕ 2 ===");
        string path2 = FileValidator.ValidateTextFile("Введите имя файла: ");
        int lines = FileValidator.ValidatePositiveInt("Сколько строк? ");
        int numsPerLine = FileValidator.ValidatePositiveInt("Чисел в строке? ");
        int min2 = FileValidator.ValidateInt("Минимальное значение: ");
        int max2 = FileValidator.ValidateInt("Максимальное значение: ");
        FileTasks.FillFileMultipleNumbers(path2, lines, numsPerLine, min2, max2);
        long product = FileTasks.Task2_ProductOfEven(path2);
        Console.WriteLine("Произведение чётных элементов: " + product);
        Console.WriteLine();

        // ЗАДАНИЕ 3
        Console.WriteLine("=== ЗАДАНИЕ 3 ===");
        string path3_in = FileValidator.ValidateTextFile("Введите имя входного файла: ");
        string path3_out = FileValidator.ValidateTextFile("Введите имя выходного файла: ");

        Console.WriteLine("Введите 5 строк текста:");
        string[] sampleText = new string[5];
        for (int i = 0; i < 5; i++)
        {
            Console.Write("Строка " + (i + 1) + ": ");
            sampleText[i] = Console.ReadLine();
        }

        FileTasks.FillTextFile(path3_in, sampleText);
        FileTasks.Task3_FilterNoLatinLines(path3_in, path3_out);
        Console.WriteLine();

        // ЗАДАНИЕ 4
        Console.WriteLine("=== ЗАДАНИЕ 4 ===");
        string path4 = FileValidator.ValidateBinaryFile("Введите имя бинарного файла: ");
        int count4 = FileValidator.ValidatePositiveInt("Сколько чисел? ");
        int min4 = FileValidator.ValidateInt("Минимальное значение: ");
        int max4 = FileValidator.ValidateInt("Максимальное значение: ");
        FileTasks.FillBinaryFile(path4, count4, min4, max4);
        int oddSquares = FileTasks.Task4_CountOddSquares(path4);
        Console.WriteLine("Количество квадратов нечётных чисел: " + oddSquares);
        Console.WriteLine();

        // ЗАДАНИЕ 5
        Console.WriteLine("=== ЗАДАНИЕ 5 ===");
        string path5 = FileValidator.ValidateBinaryFile("Введите имя бинарного файла: ");
        int count5 = FileValidator.ValidatePositiveInt("Сколько игрушек сгенерировать? ");
        FileTasks.FillBinaryFileWithToys(path5, count5);
        string expensiveToy = FileTasks.Task5_ExpensiveToyForAgeUnder4(path5);
        Console.WriteLine("Самая дорогая игрушка для детей до 4 лет: " + expensiveToy);
    }
}