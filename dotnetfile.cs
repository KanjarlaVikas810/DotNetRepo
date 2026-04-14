using System;

class ComplexPatterns
{
    static void Main()
    {
        Console.WriteLine("=== RECURSIVE FACTORIAL ===");
        Console.WriteLine("Factorial(6) = " + Factorial(6));

        Console.WriteLine("\n=== NESTED LOOP PATTERN ===");
        PrintPyramidPattern(6);

        Console.WriteLine("\n=== MULTI-LOOP MATRIX TRAVERSAL ===");
        int[,] matrix = {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
        };
        PrintMatrixDiagonals(matrix);

        Console.WriteLine("\n=== RECURSIVE FRACTAL-LIKE PATTERN ===");
        DrawFractal(3, 0);
    }

    // -----------------------------------------------------
    // 1. Recursive factorial
    // -----------------------------------------------------
    static int Factorial(int n)
    {
        if (n <= 1) return 1;
        return n * Factorial(n - 1);
    }

    // -----------------------------------------------------
    // 2. Nested loop pyramid pattern
    // -----------------------------------------------------
    static void PrintPyramidPattern(int rows)
    {
        for (int i = 1; i <= rows; i++)
        {
            for (int j = 0; j < rows - i; j++)
                Console.Write(" ");

            for (int k = 0; k < 2 * i - 1; k++)
                Console.Write("*");
            for (int i = 1; i <= rows; i++)
        {
            for (int j = 0; j < rows - i; j++)
                Console.Write(" ");

            for (int k = 0; k < 2 * i - 1; k++)
                Console.Write("*");

            Console.WriteLine();
        }

            Console.WriteLine();
        }
    }

    // -----------------------------------------------------
    // 3. Multi-loop matrix diagonal traversal
    // -----------------------------------------------------
    static void PrintMatrixDiagonals(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        Console.WriteLine("Main Diagonal:");
        for (int i = 0; i < rows; i++)
        {
            Console.Write(matrix[i, i] + " ");
        }

        Console.WriteLine("\nAnti-Diagonal:");
        for (int i = 0; i < rows; i++)
        {
            Console.Write(matrix[i, cols - i - 1] + " ");
        }
    }

    // -----------------------------------------------------
    // 4. Recursive fractal-like shrinking pattern
    // -----------------------------------------------------
    static void DrawFractal(int size, int level)
    {
        if (size <= 0) return;

        string indent = new string(' ', level * 2);

        for (int i = 0; i < size; i++)
        {
            Console.WriteLine(indent + new string('#', size));
            for (int i = 1; i <= rows; i++)
        {
            for (int j = 0; j < rows - i; j++)
                Console.Write(" ");

            for (int k = 0; k < 2 * i - 1; k++)
                Console.Write("*");

            Console.WriteLine();
        }
        }

        DrawFractal(size - 1, level + 1); // recursive shrink
    }
}
