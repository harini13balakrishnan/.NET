using System;
    namespace Mynamespace
{
    class spiral
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the matrix : ");
            int[,] mat = new int[4, 3];
            for (int i = 0; i < mat.GetLength(0); i++)
            {
                for (int j = 0; j < mat.GetLength(1); j++)
                {
                    mat[i, j] = int.Parse(Console.ReadLine());
                }
            }
            int n = mat.GetLength(0);

            int rowLower = 0, rowUpper = n - 1;
            int colLower = 0, colUpper = n - 1;

            while (rowLower <= rowUpper && colLower <= colUpper)
            {
                for (int i = colLower; i <= colUpper; i++)
                    Console.Write(mat[rowLower, i] + " ");
                rowLower++; 
               
                for (int i = rowLower; i <= rowUpper; i++)
                    Console.Write(mat[i, colUpper] + " ");
                colUpper--;

                if (rowLower > rowUpper || colLower > colUpper)
                    break;

               
                for (int i = colUpper; i >= colLower; i--)
                    Console.Write(mat[rowUpper, i] + " ");
                rowUpper--; 

                
                for (int i = rowUpper; i >= rowLower; i--)
                    Console.Write(mat[i, colLower] + " ");
                colLower++;
            }
        }
    }
}
    


