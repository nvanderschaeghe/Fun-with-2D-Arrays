using System.Xml;
using static System.Net.Mime.MediaTypeNames;

namespace Fun_with_2D_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int ROW_INDEX_ZERO = 0;
            const int COLUMN_INDEX_ZERO = 0;
            const int ROWS_OFFSET = 1;
            Console.WriteLine("how many rows should be created?");
            int rows = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("how many colums should be created?");
            int colums = Convert.ToInt32(Console.ReadLine());
            Boolean userWantToProceed = true;
            int rowIndex = ROW_INDEX_ZERO;
            int columnIndex = COLUMN_INDEX_ZERO;
            int[,] array2DMode1 = new int[rows, colums];
            string[,] array2DMode2 = new string[rows, colums];
            Console.WriteLine("Please select the mode you want to use\n 1 = user can choose the values in array \n 2 = Xs and Os");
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
                    array2DMode1[chosenRow, chosenColum] = chosenValue;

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

            }

            if (selectedMode == 2)
            {
                while (rowIndex <= rows - ROWS_OFFSET)
                {
                    string characterToFillInArray = "";
                    if ((rowIndex + columnIndex) % 2 == 0)
                    {
                        characterToFillInArray = "X ";
                    }
                    else
                    {
                        characterToFillInArray = "O ";
                    }
                    array2DMode2[rowIndex, columnIndex] = characterToFillInArray;
                    columnIndex++;
                    if (columnIndex == colums)
                    {
                        rowIndex++;
                        columnIndex = COLUMN_INDEX_ZERO;
                    }
                }

            }

            rowIndex = ROW_INDEX_ZERO;
            columnIndex = COLUMN_INDEX_ZERO;
            while (rowIndex <= rows - ROWS_OFFSET)
            {
                if (selectedMode == 1)
                {
                Console.Write($"{array2DMode1[rowIndex, columnIndex]}\t");
                }
                if (selectedMode == 2)
                {
                Console.Write($"{array2DMode2[rowIndex, columnIndex]}");
                }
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
