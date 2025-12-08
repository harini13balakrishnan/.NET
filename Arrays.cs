internal class DisplayMessageApp
{
    static void Main()
    {
        int[,] matA = new int[3, 3];

        for (int i = 0; i < matA.GetLength(0); i++)
        {
            for (int j = 0; j < matA.GetLength(1); j++)
            {
                matA[i, j] = int.Parse(Console.ReadLine());
            }
        }
        int ssum = 0, n;
        int psum = 0;
        int difference ;
        n = matA.GetLength(1) - 1;
        for (int i = 0; i < matA.GetLength(0); i++) 
        {
            psum += matA[i, i];
            ssum += matA[i, n--];
        }
       
        Console.WriteLine("the primary diagonal sum is " + psum);
        Console.WriteLine("the secondary diagonal sum is" + ssum);
        difference =Math.Abs( psum - ssum);
        Console.WriteLine("the absolute difference of the primary and secondary daigonal"  +  difference);
    }                                                   
}
