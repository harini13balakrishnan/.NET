using System;
using System.Reflection;
namespace MyNamespace
{
    class student
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the marks of the students: ");
            int[] mark = new int[10];
            for (int i=0;i<mark.Length;i++)
            {
                mark[i] = int.Parse(Console.ReadLine());
               
            }
            Console.WriteLine("Enter the marks of the students displayed: ");
            for (int i = 0; i < mark.Length; i++)
            {
                Console.WriteLine(mark[i]);
            }
            // backup copy
            int[] Backup_mark = new int[10];
            Array.Copy(mark, Backup_mark, mark.Length);
            
            // sorting
            Array.Sort(mark);
            Console.WriteLine("The sorted mark is "  );
            for(int i=0;i<mark.Length;i++)
            {
                Console.WriteLine(mark[i]);
            }
            int total = mark.Sum();
            int highest = mark.Max();
            int lowest = mark.Min();
            Console.WriteLine(" The total marks of the students in the class is " + total);
            Console.WriteLine(" The highest mark of the student in the class is " + highest);
            Console.WriteLine(" The lowest mark of the student in the class is " + lowest);
            Console.WriteLine(" Enter the  value to be searched : ");
            int key = int.Parse(Console.ReadLine());
            int result = Array.BinarySearch(mark, key);
            if (result >= 0)
                Console.WriteLine("Mark  found in the data.");
            else
                Console.WriteLine("Mark NOT found.");
            int[] newMark = new int[10];
            Console.WriteLine("\nEnter another set of marks for comparison:");
            Console.Write("Enter the marks of the student: ");
            for (int i = 0; i < newMark.Length; i++)
            {
               // Console.Write("Enter the marks of the student: ");
                newMark[i] = int.Parse(Console.ReadLine());
            }

            bool areEqual = mark.SequenceEqual(newMark);
            if (areEqual)
                Console.WriteLine("\nBoth mark sets are EQUAL.");
            else
                Console.WriteLine("\nBoth mark sets are NOT equal.");
            Console.WriteLine("Backup copy saved succesfully ");
        }
    }
}