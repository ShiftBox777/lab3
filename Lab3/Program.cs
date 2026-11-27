using System;
using System.Diagnostics;

namespace Lab3
{
    class Program
    {
        //Константы
        const double Eps = 1e-10;
        const int MaxAttempts = 3;
        const int MaxPrintLength = 10;
        const int MaxArrayLength = 100000;

        static Random random = new Random();

        //Проверки ввода
        static double ReadDouble(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            double number;
            bool isCorrect = double.TryParse(input, out number);
            while (!isCorrect)
            {
                Console.WriteLine("Ошибка: введено не число. Повторите ввод.");
                Console.Write(message);
                input = Console.ReadLine();
                isCorrect = double.TryParse(input, out number);
            }
            return number;
        }

        static int ReadInt(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            int number;
            bool isCorrect = int.TryParse(input, out number);
            while (!isCorrect)
            {
                Console.WriteLine("Ошибка: введено не целое число. Повторите ввод.");
                Console.Write(message);
                input = Console.ReadLine();
                isCorrect = int.TryParse(input, out number);
            }
            return number;
        }

        //Отгадай ответ
        static bool IsInDomain(double a, double b)
        {
            bool isValid = true;
            if (double.IsNaN(a) || double.IsInfinity(a) || double.IsNaN(b) || double.IsInfinity(b))
            {
                Console.WriteLine("Ошибка: a и b должны быть конечными числами.");
                isValid = false;
            }
            else if (b <= 0)
            {
                Console.WriteLine("Ошибка: b должно быть больше 0 (логарифм от неположительного числа не существует).");
                isValid = false;
            }
            else if (Math.Abs(Math.Cos(a) - 1) < Eps)
            {
                Console.WriteLine("Ошибка: cos(a) = 1, знаменатель равен 0 (деление на ноль).");
                isValid = false;
            }
            return isValid;
        }

        //Для функции
        static double CalculateFunction(double a, double b)
        {
            double lnB = Math.Log(b);
            double numerator = Math.Pow(lnB, 2);
            double denominator = Math.Cos(a) - 1;
            return numerator / denominator;
        }

        //Угадайка
        static void GuessAnswer(double correctAnswer)
        {
            double roundedAnswer = Math.Round(correctAnswer, 2);
            int attemptsLeft = MaxAttempts;
            bool isGuessed = false;

            Console.WriteLine("Попробуйте отгадать значение функции (округлите до двух знаков после запятой).");
            while (attemptsLeft > 0 && !isGuessed)
            {
                double userAnswer = ReadDouble("Ваш ответ: ");
                attemptsLeft--;

                if (Math.Round(userAnswer, 2) == roundedAnswer)
                {
                    isGuessed = true;
                    Console.WriteLine("Ответ верный! Вы выиграли!");
                }
                else
                {
                    Console.WriteLine("Ответ неверный. Осталось попыток: {0}", attemptsLeft);
                }
            }

            if (!isGuessed)
            {
                Console.WriteLine("Вы проиграли! Правильный ответ: {0:F2}", roundedAnswer);
            }
        }

        static void PlayGuessGame()
        {
            Console.WriteLine();
            Console.WriteLine("--- Отгадай ответ ---");
            Console.WriteLine("Функция: f = ln^2(b) / (cos(a) - 1), угол a задаётся в радианах");
            Console.WriteLine("ОДЗ: b > 0 (логарифм), cos(a) != 1, т.е. a != 2*pi*k (деление на ноль)");
            Console.WriteLine("Дробные числа вводите через запятую, например 2,5");

            double a = 0;
            double b = 0;
            bool isInDomain = false;
            while (!isInDomain)
            {
                a = ReadDouble("Введите a: ");
                b = ReadDouble("Введите b: ");
                isInDomain = IsInDomain(a, b);
            }

            double f = CalculateFunction(a, b);
            GuessAnswer(f);
        }

        //Автор
        static void ShowAuthor()
        {
            Console.WriteLine();
            Console.WriteLine("--- Об авторе ---");
            Console.WriteLine("ФИО: Кузнецов Станислав Александрович");
            Console.WriteLine("Группа: 6106-090301D");
        }

        //Массивы
        static int ReadArrayLength()
        {
            int length = ReadInt("Введите размер массива n: ");
            while (length <= 0 || length > MaxArrayLength)
            {
                Console.WriteLine("Ошибка: размер массива должен быть от 1 до {0}.", MaxArrayLength);
                length = ReadInt("Введите размер массива n: ");
            }
            return length;
        }

        static int[] CreateArray(int length)
        {
            int[] array = new int[length];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(-100, 101);
            }
            return array;
        }

        static int[] CopyArray(int[] source)
        {
            int[] copy = new int[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                copy[i] = source[i];
            }
            return copy;
        }

        static void PrintArray(int[] array)
        {
            if (array.Length > MaxPrintLength)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше {0}", MaxPrintLength);
            }
            else
            {
                for (int i = 0; i < array.Length; i++)
                {
                    Console.Write("{0} ", array[i]);
                }
                Console.WriteLine();
            }
        }

        //Сортировки
        static void Swap(int[] array, int i, int j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }

        static int[] BubbleSort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        Swap(array, j, j + 1);
                    }
                }
            }
            return array;
        }

        static int[] ShakerSort(int[] array)
        {
            int left = 0;
            int right = array.Length - 1;
            bool isSwapped = true;

            while (left < right && isSwapped)
            {
                isSwapped = false;

                for (int i = left; i < right; i++)
                {
                    if (array[i] > array[i + 1])
                    {
                        Swap(array, i, i + 1);
                        isSwapped = true;
                    }
                }
                right--;

                for (int i = right; i > left; i--)
                {
                    if (array[i - 1] > array[i])
                    {
                        Swap(array, i - 1, i);
                        isSwapped = true;
                    }
                }
                left++;
            }
            return array;
        }

        static void SortArrays()
        {
            Console.WriteLine();
            Console.WriteLine("--- Сортировка массива ---");

            int length = ReadArrayLength();
            int[] sourceArray = CreateArray(length);
            int[] bubbleArray = CopyArray(sourceArray);
            int[] shakerArray = CopyArray(sourceArray);

            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();
            bubbleArray = BubbleSort(bubbleArray);
            stopwatch.Stop();
            double bubbleTime = stopwatch.Elapsed.TotalMilliseconds;

            stopwatch.Restart();
            shakerArray = ShakerSort(shakerArray);
            stopwatch.Stop();
            double shakerTime = stopwatch.Elapsed.TotalMilliseconds;

            Console.WriteLine("Исходный массив:");
            PrintArray(sourceArray);
            Console.WriteLine("После сортировки пузырьком:");
            PrintArray(bubbleArray);
            Console.WriteLine("После сортировки перемешиванием:");
            PrintArray(shakerArray);

            Console.WriteLine("Время сортировки пузырьком: {0:F4} мс", bubbleTime);
            Console.WriteLine("Время сортировки перемешиванием: {0:F4} мс", shakerTime);

            if (bubbleTime < shakerTime)
            {
                Console.WriteLine("Сортировка пузырьком оказалась быстрее.");
            }
            else if (shakerTime < bubbleTime)
            {
                Console.WriteLine("Сортировка перемешиванием оказалась быстрее.");
            }
            else
            {
                Console.WriteLine("Время сортировок совпало.");
            }
        }

        //Выход
        static bool ConfirmExit()
        {
            bool isExit = false;
            bool isAnswered = false;
            while (!isAnswered)
            {
                Console.Write("Вы действительно хотите выйти? (д/н): ");
                string confirm = Console.ReadLine().Trim().ToLower();

                if (confirm == "д")
                {
                    isAnswered = true;
                    isExit = true;
                    Console.WriteLine("До свидания!");
                }
                else if (confirm == "н")
                {
                    isAnswered = true;
                    Console.WriteLine("Возвращаемся в меню.");
                }
                else
                {
                    Console.WriteLine("Ошибка: нужно ввести «д» или «н».");
                }
            }
            return isExit;
        }

        //Меню
        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("========== Меню ==========");
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");
            Console.WriteLine("==========================");
        }

        static void Main(string[] args)
        {
            bool isExit = false;
            while (!isExit)
            {
                ShowMenu();
                int menuItem = ReadInt("Выберите пункт меню: ");

                switch (menuItem)
                {
                    case 1:
                        PlayGuessGame();
                        break;
                    case 2:
                        ShowAuthor();
                        break;
                    case 3:
                        SortArrays();
                        break;
                    case 4:
                        isExit = ConfirmExit();
                        break;
                    default:
                        Console.WriteLine("Ошибка: такого пункта меню нет. Введите число от 1 до 4.");
                        break;
                }
            }
        }
    }
}
