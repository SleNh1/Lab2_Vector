using System;
using VectorLibrary;

namespace VectorConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ДЕМОНСТРАЦІЯ ВЕКТОРІВ ===");

            try
            {
                Vector2D v1 = new Vector2D(3, 4);
                Console.WriteLine($"Вектор v1: {v1}");

                Console.Write("Введіть вектор v2 (наприклад 1 2): ");
                string input = Console.ReadLine();
                Vector2D v2 = Vector2D.Parse(input);
                Console.WriteLine($"Вектор v2: {v2}");

                Console.WriteLine($"Сума: {v1 + v2}");
                Console.WriteLine($"Різниця: {v1 - v2}");
                Console.WriteLine($"Множення на число: {v1 * 2}");
                Console.WriteLine($"Скалярний добуток: {v1 * v2}");

                Console.WriteLine($"Довжина v1: {(double)v1:F2}");
                Console.WriteLine($"Довжина v2: {(double)v2:F2}");

                if (v1 > v2)
                    Console.WriteLine("v1 довший за v2");
                else if (v1 < v2)
                    Console.WriteLine("v1 коротший за v2");
                else
                    Console.WriteLine("Вектори рівні за довжиною");

                if (v1) Console.WriteLine("v1 є істинним (не нульовий)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}