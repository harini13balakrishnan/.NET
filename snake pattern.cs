using System;
   namespace Mynamespace
{
   class pattern
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the matrix : ");
            int[,] matB = new int[4, 4];
            for(int i=0;i<matB.GetLength(0);i++)
            {
               for(int j=0; j < matB.GetLength(1); j++)
                {
                    matB[i, j] = int.Parse(Console.ReadLine());
                }
               
            }
            Console.WriteLine();
            Console.WriteLine("The snake pattern : ");
            int n = matB.GetLength(0);
            for(int i=0; i<n;i++)
            {
                if(i%2==0)
                {
                    for (int j = 0; j < n; j++)
                        Console.Write(matB[i, j] + " ");
                }
                else
                {
                    for( int j=n-1;j>=0;j--)
                    Console.Write(matB[i, j] + " ");
                }
            }
        }
    }
}