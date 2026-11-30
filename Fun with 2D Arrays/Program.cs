using System.Xml;

namespace Fun_with_2D_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("how many rows should be created?");
            int rows = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("how many colums should be created?");
            int colums = Convert.ToInt32(Console.ReadLine());
            int[,] Array2D = new int[rows, colums];


            }
        }
    }
}
