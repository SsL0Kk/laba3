using System;
using System.Collections.Generic;
namespace std;

class Program
{
    public static int[] CopyArr(int[] array, int val)
    {
        int[] arrayCop = new int[val];
        for (int i = 0; i < val; i++)
        {
            arrayCop[i] = array[i];
        }
        return arrayCop;
    }

    public static int[] initArr(int valueM)
    {
        int[] array = new int[valueM];
        Random rnd = new Random();
        for (int i = 0; i < valueM; i++)
        {
            array[i] = rnd.Next(1, 1000);
        }
        return array;
    }

    public static int EnterArr()
    {
        int num = 0;
        bool flag = true;
        while (flag)
        {
            if (!int.TryParse(Console.ReadLine(), out num))
            {
                Console.WriteLine("Введите корректное значение");
            }
            else if (num <= 0)
            {
                Console.WriteLine("Размер массива должен быть положительным числом");
            }
            else if (num > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                flag = false;
            }
        }
        return num;
    }

    public static void TruthAnswer(bool flagg, double a, double b, bool resFlag)
    {
        int userRes;
        double f = 0;
        int cnt = 0;
        while (cnt != 3 && flagg)
        {
            cnt++;
            if (flagg)
            {
                resFlag = true;
                f = Func(a, b);
                int res = (int)Math.Round(f);
                userRes = EnterNum();
                if (res == userRes)
                {
                    flagg = false;
                    Console.WriteLine("Все верно, ответ: " + f);
                }
                else if (cnt != 3)
                {
                    Console.WriteLine("Не верно, попробуйте еще раз");
                }
                if (cnt == 3)
                {
                    resFlag = false;
                }
            }
        }

        if (!resFlag && flagg)
        {
            Console.WriteLine("Не верно, ответ " + f);
        }
    }

    public static double Func(double a, double b)
    {
        double f;
        f = (Math.Pow(Math.Log(b), 2)) / (Math.Cos(a) - 1);
        return f;
    }

    public static int EnterNum()
    {
        int num;
        while (!int.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Введите корректное значение");
        }
        return num;
    }

    public static void PrinterArr(int[] array, int valueArr)
    {
        for (int i = 0; i < valueArr; i++)
        {
            Console.Write(array[i] + " ");
        }
    }

    public static void AnswerF()
    {
        double a = 0;
        double f;
        bool flagg = true;
        Console.WriteLine("Введите число а");
        while (flagg)
        {
            if (double.TryParse(Console.ReadLine(), out a))
            {
                if (Math.Cos(a) != 1)
                {
                    flagg = false;
                }
                else
                {
                    Console.WriteLine("Знаменатель равен 0, напишите корректное значение а");
                }
            }
            else
            {
                Console.WriteLine("Вы ввели не число, введите корректное значение");
            }
        }
        double b = 0;
        flagg = true;
        Console.WriteLine("Введите положительное число b");
        while (flagg)
        {
            if (double.TryParse(Console.ReadLine(), out b))
            {
                if (b > 0)
                {
                    flagg = false;
                }
                else
                {
                    Console.WriteLine("b меньше 0, напишите корректное значение b");
                }
            }
            else
            {
                Console.WriteLine("Вы ввели не число, введите корректное значение");
            }
        }
        Console.WriteLine("Введите ваш вариант ответа(целое огругленное число)");
        flagg = true;
        int userRes = 0;
        f = 0;
        bool resFlag = true;
        TruthAnswer(flagg, a, b, resFlag);
    }

    public static void AboutMe()
    {
        Console.WriteLine("Андреев Кирилл Вячеславович\nгруппа: 6104-090301D");
    }

    public static int[] SortRev(bool sortFlag, int valueM, int[] arrayCop)
    {
        while (sortFlag)
        {
            int maxElem = 0;
            sortFlag = false;
            for (int i = 0; i < valueM - 1; i++)
            {
                if (arrayCop[i] > arrayCop[i + 1])
                {
                    maxElem = arrayCop[i];
                    arrayCop[i] = arrayCop[i + 1];
                    arrayCop[i + 1] = maxElem;
                    sortFlag = true;
                }
            }
            int minElem = 0;
            for (int i = valueM - 1; i > 0; i--)
            {
                if (arrayCop[i] < arrayCop[i - 1])
                {
                    minElem = arrayCop[i];
                    arrayCop[i] = arrayCop[i - 1];
                    arrayCop[i - 1] = minElem;
                    sortFlag = true;
                }
            }
        }
        return arrayCop;
    }

    public static int[] SortArray(bool sortFlag, int[] array, int valueM)
    {
        while (sortFlag)
        {
            int maxElem = 0;
            sortFlag = false;
            for (int i = 0; i < valueM - 1; i++)
            {
                if (array[i] > array[i + 1])
                {
                    maxElem = array[i];
                    array[i] = array[i + 1];
                    array[i + 1] = maxElem;
                    sortFlag = true;
                }
            }
        }
        sortFlag = true;
        return array;
    }

    public static bool Exit()
    {
        Console.WriteLine("Вы точно хотите выйти? (д/н)");
        string podtv = Console.ReadLine();
        bool podtvFlag = true;
        while (podtvFlag)
        {
            if (podtv == "д")
            {
                podtvFlag = false;
                return true;
            }
            else if (podtv == "н")
            {
                podtvFlag = false;
                return false;
            }
            Console.WriteLine("Введите корректное значение");
            podtv = Console.ReadLine();
        }
        return true;
    }

    public static void PrinterSecArr(string[,] array, int first, int second)
    {
        for (int i = 0; i < first; i++)
        {
            for (int j = 0; j < second; j++)
            {
                Console.Write(array[i, j] + " ");
            }
            Console.WriteLine("");
        }
    }

    public static string TParse()
    {
        string inp;
        while (!int.TryParse(inp = Console.ReadLine(), out int coord))
        {
            Console.WriteLine("Неверное значение, попробуйте ввести еще раз");
        }
        return inp;
    }


    static void Main(string[] args)
    {
        int number;
        bool flag = false;
        bool sortFlag = true;
        while (!flag)
        {
            Console.WriteLine("\n1. Отгадай ответ\n2. Об авторе(вывод на экран информации о ФИО студента и его группа)");
            Console.WriteLine("3. Сортировка массива\n4. Игра\n5. Выход");
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Введите корректное значение(число от 1 до 5)");
            }
            switch (number)
            {
                case 1:
                    AnswerF();
                    break;
                case 2:
                    AboutMe();
                    break;
                case 3:
                    sortFlag = true;
                    int valueM;
                    Console.WriteLine("Введите размер массива:");
                    valueM = EnterArr();

                    int[] array = initArr(valueM);
                    int[] arrayCop = CopyArr(array, valueM);

                    Console.Write("Исходный массив: ");
                    PrinterArr(array, valueM);
                    Console.WriteLine(" ");

                    SortArray(sortFlag, array, valueM);
                    SortRev(sortFlag, valueM, arrayCop);

                    Console.WriteLine("Сортировка пузырьком: ");
                    PrinterArr(array, valueM);
                    Console.WriteLine("");
                    Console.WriteLine("Сортировка перестановкой: ");
                    PrinterArr(arrayCop, valueM);
                    Console.WriteLine("");
                    break;
                case 4:
                    flag = Exit();
                    break;
            }
        }
    }
}