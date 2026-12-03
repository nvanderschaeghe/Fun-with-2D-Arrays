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
            Boolean userWantToProceed = true;
            const int ROW_INDEX_ZERO = 0;
            const int COLUMN_INDEX_ZERO = 0;
            Console.WriteLine("Please select the mode you want to use\n 1 = user can choose a the values \n 2 = Xs and Os");
            int selectedMode = Convert.ToInt32(Console.ReadLine());
            if (selectedMode == 1)
            {
                while (userWantToProceed == true)
                {
                    Console.WriteLine("select the row you want to edit");
                    int chosenRow = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("select the column you want to edit");
                    int chosenColum = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine($"selected entry in array is {chosenRow},{chosenColum}\n what value do you want to add in this entry?");
                    int chosenValue = Convert.ToInt32(Console.ReadLine());
                    Array2D[chosenRow, chosenColum] = chosenValue;

                    Console.WriteLine("do you want to add more values? (yes or no)");
                    string userWantToProceedReply = Console.ReadLine();
                    if (userWantToProceedReply == "yes")
                    {
                        userWantToProceed = true;
                    }
                    if (userWantToProceedReply == "no")
                    {
                        userWantToProceed = false;
                    }

                }
                int rowIndex = ROW_INDEX_ZERO;
                int columnIndex = COLUMN_INDEX_ZERO;
                const int ROWS_OFFSET = 1;
                while (rowIndex <= rows - ROWS_OFFSET)
                {
                    Console.Write($"{Array2D[rowIndex, columnIndex]}\t");
                    columnIndex++;
                    if (columnIndex == colums)
                    {
                        rowIndex++;
                        columnIndex = COLUMN_INDEX_ZERO;
                        Console.WriteLine();
                    }
                }
            }
        }
    }
}
