using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

class Methods
{
    public static void Task6()
    {
        ArrayList L1 = new ArrayList();
        ArrayList L2 = new ArrayList();

        Console.WriteLine("Введите элементы первого списка (L1) через пробел:");
        string input1 = Console.ReadLine();
        FillListFromString(L1, input1);

        Console.WriteLine("Введите элементы второго списка (L2) через пробел:");
        string input2 = Console.ReadLine();
        FillListFromString(L2, input2);

        PrintList(L1, "Список L1");
        PrintList(L2, "Список L2");

        ArrayList L = GetIntersection(L1, L2);

        PrintList(L, "Результат L (пересечение без повторов)");
    }

    public static void FillListFromString(ArrayList list, string input)
    {
        list.Clear();
        string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < parts.Length; i++)
        {
            if (int.TryParse(parts[i], out int number))
            {
                list.Add(number);
            }
        }
    }

    public static ArrayList GetIntersection(ArrayList L1, ArrayList L2)
    {
        ArrayList result = new ArrayList();

        for (int i = 0; i < L1.Count; i++)
        {
            object current = L1[i];

            bool existsInL2 = false;
            for (int j = 0; j < L2.Count; j++)
            {
                if (L2[j].Equals(current))
                {
                    existsInL2 = true;
                    break;
                }
            }

            bool alreadyInResult = false;
            for (int k = 0; k < result.Count; k++)
            {
                if (result[k].Equals(current))
                {
                    alreadyInResult = true;
                    break;
                }
            }

            if (existsInL2 && !alreadyInResult)
            {
                result.Add(current);
            }
        }

        return result;
    }

    public static void PrintList(ArrayList list, string listName)
    {
        Console.Write("{0}: [", listName);
        for (int i = 0; i < list.Count; i++)
        {
            Console.Write(list[i]);
            if (i < list.Count - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine("]");
    }

    public static void Task7()
    {
        LinkedList<int> L = new LinkedList<int>();

        Console.WriteLine("Введите элементы списка (через пробел):");
        string input = Console.ReadLine();
        FillLinkedListFromString(L, input);

        if (L.Count == 0)
        {
            Console.WriteLine("Список пуст! Операция не выполнена.");
            return;
        }

        PrintListLink(L, "Исходный список");

        AddReversedToEnd(L);

        PrintListLink(L, "Список после добавления элементов в обратном порядке");
    }

    public static void FillLinkedListFromString(LinkedList<int> list, string input)
    {
        list.Clear();
        string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < parts.Length; i++)
        {
            if (int.TryParse(parts[i], out int number))
            {
                list.AddLast(number);
            }
        }
    }

    public static void AddReversedToEnd(LinkedList<int> list)
    {
        if (list == null || list.Count == 0)
        {
            return;
        }

        ArrayList tempList = new ArrayList();

        LinkedListNode<int> current = list.First;
        while (current != null)
        {
            tempList.Add(current.Value);
            current = current.Next;
        }

        for (int i = tempList.Count - 1; i >= 0; i--)
        {
            list.AddLast((int)tempList[i]);
        }
    }

    public static void PrintListLink(LinkedList<int> list, string listName)
    {
        Console.Write("{0}: [", listName);

        LinkedListNode<int> current = list.First;
        while (current != null)
        {
            Console.Write(current.Value);
            if (current.Next != null)
            {
                Console.Write(", ");
            }
            current = current.Next;
        }
        Console.WriteLine("]");
    }

    public static void Task8()
    {
        Console.WriteLine("Введите перечень ТРЦ через пробел:");
        string mallsInput = Console.ReadLine();
        string[] allMallsArray = mallsInput.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        Console.WriteLine("Введите количество студентов:");
        int studentCount = int.Parse(Console.ReadLine());

        string[] allMalls = allMallsArray;
        HashSet<string>[] studentVisits = new HashSet<string>[studentCount];
        string[] studentNames = new string[studentCount];

        for (int i = 0; i < studentCount; i++)
        {
            Console.Write($"Введите фамилию студента {i + 1}: ");
            studentNames[i] = Console.ReadLine();

            Console.WriteLine($"Введите ТРЦ, которые посетил {studentNames[i]} (через пробел):");
            string visitsInput = Console.ReadLine();
            string[] visits = visitsInput.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            studentVisits[i] = new HashSet<string>();
            for (int j = 0; j < visits.Length; j++)
            {
                studentVisits[i].Add(visits[j]);
            }
        }

        Console.WriteLine("\nСтуденты и посещенные ими ТРЦ:");
        PrintStudentVisits(studentVisits, studentNames);

        Console.WriteLine("\nОбщий перечень ТРЦ:");
        PrintArray(allMalls);

        AnalyzeMallVisits(allMalls, studentVisits);
    }

    public static void AnalyzeMallVisits(string[] allMalls, HashSet<string>[] studentVisits)
    {
        if (allMalls == null || allMalls.Length == 0)
        {
            Console.WriteLine("Перечень ТРЦ пуст!");
            return;
        }
        if (studentVisits == null || studentVisits.Length == 0)
        {
            Console.WriteLine("Нет данных о студентах!");
            return;
        }

        HashSet<string> visitedByAll = new HashSet<string>();
        if (studentVisits[0] != null)
        {
            foreach (string mall in studentVisits[0])
            {
                visitedByAll.Add(mall);
            }
        }

        for (int i = 1; i < studentVisits.Length; i++)
        {
            if (studentVisits[i] != null)
            {
                visitedByAll.IntersectWith(studentVisits[i]);
            }
            else
            {
                visitedByAll.Clear();
                break;
            }
        }

        HashSet<string> visitedBySome = new HashSet<string>();
        for (int i = 0; i < studentVisits.Length; i++)
        {
            if (studentVisits[i] != null)
            {
                foreach (string mall in studentVisits[i])
                {
                    visitedBySome.Add(mall);
                }
            }
        }

        HashSet<string> visitedByNone = new HashSet<string>();
        foreach (string mall in allMalls)
        {
            if (!visitedBySome.Contains(mall))
            {
                visitedByNone.Add(mall);
            }
        }

        Console.WriteLine("\nРЕЗУЛЬТАТЫ:");
        Console.WriteLine("\n1) ТРЦ, которые посетили ВСЕ студенты:");
        if (visitedByAll.Count == 0)
        {
            Console.WriteLine("   нет таких ТРЦ");
        }
        else
        {
            foreach (string mall in visitedByAll)
            {
                Console.WriteLine("   - {0}", mall);
            }
        }

        Console.WriteLine("\n2) ТРЦ, которые посетили НЕКОТОРЫЕ студенты (хотя бы одному):");
        if (visitedBySome.Count == 0)
        {
            Console.WriteLine("   нет таких ТРЦ");
        }
        else
        {
            foreach (string mall in visitedBySome)
            {
                Console.WriteLine("   - {0}", mall);
            }
        }

        Console.WriteLine("\n3) ТРЦ, которые НЕ посетил НИ ОДИН студент:");
        if (visitedByNone.Count == 0)
        {
            Console.WriteLine("   нет таких ТРЦ");
        }
        else
        {
            foreach (string mall in visitedByNone)
            {
                Console.WriteLine("   - {0}", mall);
            }
        }
    }

    public static void PrintStudentVisits(HashSet<string>[] studentVisits, string[] studentNames)
    {
        for (int i = 0; i < studentVisits.Length; i++)
        {
            Console.Write("{0}: ", studentNames[i]);
            if (studentVisits[i] == null || studentVisits[i].Count == 0)
            {
                Console.WriteLine("нет посещений");
            }
            else
            {
                string result = "";
                foreach (string mall in studentVisits[i])
                {
                    result += mall + ", ";
                }
                Console.WriteLine(result.TrimEnd(',', ' '));
            }
        }
    }

    public static void PrintArray(string[] array)
    {
        Console.Write("[");
        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i]);
            if (i < array.Length - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine("]");
    }

    public static void Task9()
    {
        Console.WriteLine("Введите путь к текстовому файлу (или введите '1' для ручного ввода текста):");
        string choice = Console.ReadLine();

        string text = "";

        if (choice == "1")
        {
            Console.WriteLine("Введите текст на русском языке:");
            text = Console.ReadLine();
        }
        else
        {
            if (!File.Exists(choice))
            {
                Console.WriteLine("Файл не найден!");
                return;
            }
            StreamReader reader = new StreamReader(choice);
            text = reader.ReadToEnd();
            reader.Close();
        }

        if (string.IsNullOrEmpty(text))
        {
            Console.WriteLine("Текст пуст!");
            return;
        }

        Console.WriteLine("\nТекст:");
        Console.WriteLine(text);

        CountDifferentLetters(text);
    }

    public static void CountDifferentLetters(string text)
    {
        HashSet<char> differentLetters = new HashSet<char>();

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            char lowerC = ToLowerRussian(c);

            if (IsRussianLetter(lowerC))
            {
                differentLetters.Add(lowerC);
            }
        }

        Console.WriteLine("\nРЕЗУЛЬТАТ:");
        Console.WriteLine("Количество РАЗНЫХ русских букв в тексте: {0}", differentLetters.Count);
        Console.Write("Список этих букв: ");

        if (differentLetters.Count == 0)
        {
            Console.WriteLine("(нет русских букв)");
        }
        else
        {
            List<char> sortedLetters = new List<char>();
            foreach (char letter in differentLetters)
            {
                sortedLetters.Add(letter);
            }

            for (int i = 0; i < sortedLetters.Count - 1; i++)
            {
                for (int j = i + 1; j < sortedLetters.Count; j++)
                {
                    if (sortedLetters[i] > sortedLetters[j])
                    {
                        char temp = sortedLetters[i];
                        sortedLetters[i] = sortedLetters[j];
                        sortedLetters[j] = temp;
                    }
                }
            }

            bool first = true;
            for (int i = 0; i < sortedLetters.Count; i++)
            {
                if (!first)
                    Console.Write(", ");
                Console.Write(sortedLetters[i]);
                first = false;
            }
            Console.WriteLine();
        }
    }

    private static bool IsRussianLetter(char c)
    {
        return (c >= 'а' && c <= 'я') || c == 'ё';
    }

    private static char ToLowerRussian(char c)
    {
        if (c >= 'А' && c <= 'Я')
        {
            return (char)(c - 'А' + 'а');
        }
        if (c == 'Ё')
        {
            return 'ё';
        }
        return c;
    }
}