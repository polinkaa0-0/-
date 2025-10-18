using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> history = new List<string>();

        bool continueCalculations = true;

        Console.WriteLine("Добро пожаловать в калькулятор!");

        while (continueCalculations)
        {
            try
            {
                Console.Write("\nВведите первое число: ");
                int num1 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введите второе число: ");
                int num2 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("\n=== Меню операций ===");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("5. Выход");
                Console.WriteLine("6. Показать историю операций");
                Console.Write("Выберите операцию (1-6): ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        int sum = num1 + num2;
                        string additionHistory = $"{num1} + {num2} = {sum}";
                        history.Add(additionHistory);
                        Console.WriteLine($"\nРезультат: {additionHistory}");
                        break;

                    case 2:
                        int difference = num1 - num2;
                        string subtractionHistory = $"{num1} - {num2} = {difference}";
                        history.Add(subtractionHistory);
                        Console.WriteLine($"\nРезультат: {subtractionHistory}");
                        break;

                    case 3:
                        int product = num1 * num2;
                        string multiplicationHistory = $"{num1} * {num2} = {product}";
                        history.Add(multiplicationHistory);
                        Console.WriteLine($"\nРезультат: {multiplicationHistory}");
                        break;

                    case 4:
                        if (num2 == 0)
                        {
                            Console.WriteLine("\nОшибка: Деление на ноль невозможно!");
                        }
                        else
                        {
                            int quotient = num1 / num2;
                            string divisionHistory = $"{num1} / {num2} = {quotient}";
                            history.Add(divisionHistory);
                            Console.WriteLine($"\nРезультат: {divisionHistory}");
                        }
                        break;

                    case 5:
                        continueCalculations = false;
                        Console.WriteLine("\nДо свидания!");
                        break;

                    case 6:
                        ShowHistory(history);
                        break;

                    default:
                        Console.WriteLine("\nОшибка: Неверный выбор операции! Выберите от 1 до 6.");
                        break;
                }

                if (history.Count > 5)
                {
                    history.RemoveAt(0);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\nОшибка: Введите корректное целое число!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("\nОшибка: Введенное число слишком большое или слишком маленькое!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nПроизошла ошибка: {ex.Message}");
            }
        }

        Console.WriteLine("Нажмите Enter для выхода...");
        Console.ReadLine();
    }

    static void ShowHistory(List<string> history)
    {
        if (history.Count == 0)
        {
            Console.WriteLine("\nИстория операций пуста.");
        }
        else
        {
            Console.WriteLine("\n=== История последних операций ===");
            for (int i = 0; i < history.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {history[i]}");
            }
        }
    }
}