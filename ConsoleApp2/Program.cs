using System;

class Program
{
    // Функция для поиска и вывода номеров строк,
    // в которых положительных элементов больше, чем отрицательных
    static void FindRowsWithMorePositives(double[,] matrix)
    {
        int n = matrix.GetLength(0); // количество строк
        int m = matrix.GetLength(1); // количество столбцов

        bool found = false;

        for (int i = 0; i < n; i++)
        {
            int positiveCount = 0;
            int negativeCount = 0;

            for (int j = 0; j < m; j++)
            {
                double value = matrix[i, j];
                if (value > 0) positiveCount++;
                else if (value < 0) negativeCount++;
                // нули не учитываются ни как положительные, ни как отрицательные
            }

            if (positiveCount > negativeCount)
            {
                Console.WriteLine($"Строка {i + 1}"); // нумерация с 1
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Нет строк, где положительных элементов больше, чем отрицательных.");
        }
    }

    static void Main()
    {
        Console.Write("Введите количество строк n: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("Некорректное значение n.");
            return;
        }

        Console.Write("Введите количество столбцов m: ");
        if (!int.TryParse(Console.ReadLine(), out int m) || m <= 0)
        {
            Console.WriteLine("Некорректное значение m.");
            return;
        }

        double[,] matrix = new double[n, m];

        Console.WriteLine("Введите элементы матрицы построчно:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write($"[{i + 1}, {j + 1}]: ");
                if (!double.TryParse(Console.ReadLine(), out matrix[i, j]))
                {
                    Console.WriteLine("Ошибка ввода. Ожидалось вещественное число.");
                    return;
                }
            }
        }

        Console.WriteLine("\nИсходная матрица:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write($"{matrix[i, j],8:F2} ");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nСтроки, где положительных элементов больше, чем отрицательных:");
        FindRowsWithMorePositives(matrix);
    }
}