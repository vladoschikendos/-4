using System;
using System.Threading;

enum Ворчливость { Низкая, Средняя, Высокая }

struct Дед
{
    public string Имя;
    public Ворчливость Уровень;
    public string[] Фразы;
    public int Синяки;

    public Дед(string имя, Ворчливость уровень, string[] фразы)
    {
        Имя = имя;
        Уровень = уровень;
        Фразы = фразы;
        Синяки = 0;
    }

    public int ПоставитьФингалы(params string[] матерные)
    {
        int фингалы = 0;
        foreach (string фраза in Фразы)
            foreach (string слово in матерные)
                if (фраза.Contains(слово))
                    фингалы++;
        Синяки += фингалы;
        return фингалы;
    }

    public void Показать()
    {
        Console.WriteLine($"{Имя} | ворчливость: {Уровень} | фраз: {Фразы.Length} | синяков: {Синяки}");
    }
}

class Program
{
    static void Main()
    {
        Задача1();
        Задача2();
        Задача3();
        Задача4();
        Console.ReadKey();
    }

    static void Задача1()
    {
        Console.WriteLine("===== ЗАДАЧА 1 =====");

        Random rnd = new Random();
        int[] arr = new int[20];
        for (int i = 0; i < arr.Length; i++)
            arr[i] = rnd.Next(0, 100);

        PrintArray(arr);

        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());

        int ia = Array.IndexOf(arr, a);
        int ib = Array.IndexOf(arr, b);

        if (ia == -1 || ib == -1)
        {
            Console.WriteLine("Число не найдено!");
        }
        else
        {
            int temp = arr[ia];
            arr[ia] = arr[ib];
            arr[ib] = temp;
            PrintArray(arr);
        }
        Console.WriteLine();
    }

    static void PrintArray(int[] arr)
    {
        foreach (int x in arr)
            Console.Write(x + " ");
        Console.WriteLine();
    }

    static void Задача2()
    {
        Console.WriteLine("===== ЗАДАЧА 2 =====");

        int sum = Sum(2, 3, 4, 5);
        Console.WriteLine($"Сумма: {sum}");

        int product;
        double average;
        Calc(out product, out average, 2, 3, 4, 5);

        Console.WriteLine($"Произведение: {product}");
        Console.WriteLine($"Среднее: {average:F2}");
        Console.WriteLine();
    }

    static int Sum(params int[] numbers)
    {
        int sum = 0;
        foreach (int x in numbers)
            sum += x;
        return sum;
    }

    static void Calc(out int product, out double average, params int[] numbers)
    {
        product = 1;
        int sum = 0;
        foreach (int x in numbers)
        {
            product *= x;
            sum += x;
        }
        average = (double)sum / numbers.Length;
    }

    static void Задача3()
    {
        Console.WriteLine("===== ЗАДАЧА 3 =====");

        while (true)
        {
            string input = Console.ReadLine();

            if (input == "exit" || input == "закрыть")
                return;

            int number = int.Parse(input);

            if (number >= 0 && number <= 9)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                DrawDigit(number);
                Console.ResetColor();
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.Clear();
                Console.WriteLine("ОШИБКА! Число должно быть от 0 до 9.");
                Thread.Sleep(3000);
                Console.ResetColor();
                Console.Clear();
            }
        }
    }

    static void DrawDigit(int d)
    {
        string[] pattern;

        switch (d)
        {
            case 0: pattern = new[] { "###", "# #", "# #", "# #", "###" }; break;
            case 1: pattern = new[] { "  #", "  #", "  #", "  #", "  #" }; break;
            case 2: pattern = new[] { "###", "  #", "###", "#  ", "###" }; break;
            case 3: pattern = new[] { "###", "  #", "###", "  #", "###" }; break;
            case 4: pattern = new[] { "# #", "# #", "###", "  #", "  #" }; break;
            case 5: pattern = new[] { "###", "#  ", "###", "  #", "###" }; break;
            case 6: pattern = new[] { "###", "#  ", "###", "# #", "###" }; break;
            case 7: pattern = new[] { "###", "  #", "  #", "  #", "  #" }; break;
            case 8: pattern = new[] { "###", "# #", "###", "# #", "###" }; break;
            default: pattern = new[] { "###", "# #", "###", "  #", "###" }; break;
        }

        foreach (string line in pattern)
            Console.WriteLine(line);
    }

    static void Задача4()
    {
        Console.WriteLine("===== ЗАДАЧА 4 =====");

        Дед[] деды =
        {
            new Дед("Петрович", Ворчливость.Высокая, new[] { "Проститутки!", "Гады!" }),
            new Дед("Иваныч", Ворчливость.Средняя, new[] { "Молодёжь пошла!", "Гады!", "Срамота!", "Куда катится мир!" }),
            new Дед("Семёныч", Ворчливость.Низкая, new[] { "Ну и дела..." }),
            new Дед("Николаич", Ворчливость.Высокая, new[] { "Проститутки!", "Гады!", "Срамота!", "Караул!", "Безобразие!" }),
            new Дед("Фёдорыч", Ворчливость.Средняя, new[] { "Эх, молодёжь...", "Гады!" })
        };

        string[] матерные = { "Гады", "Проститутки", "Срамота" };

        for (int i = 0; i < деды.Length; i++)
        {
            int ф = деды[i].ПоставитьФингалы(матерные);
            Console.WriteLine($"{деды[i].Имя}: фингалов {ф}");
        }

        foreach (Дед д in деды)
            д.Показать();
    }
}