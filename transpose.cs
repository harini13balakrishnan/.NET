using System;

class MatrixTranspose
{
    static void Main()
    {
       
        int[,] A = {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        int rows = A.GetLength(0); 
        int cols = A.GetLength(1); 

        
        int[,] result = new int[cols, rows];

        
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                result[c, r] = A[r, c];
            }
        }

        
        Console.WriteLine("Transposed Matrix:");
        for (int r = 0; r < cols; r++)
        {
            for (int c = 0; c < rows; c++)
            {
                Console.Write(result[r, c] + " ");
            }
            Console.WriteLine();
        }
    }
}
