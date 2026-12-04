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
            const int MODE_WITH_USER_INPUT = 1;
            const int MODE_X_AND_O = 2;
            const int REMAINDER_IS_ZERO = 0;
            Console.WriteLine("how many rows should be created?");
            int rows = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("how many colums should be created?");
            int colums = Convert.ToInt32(Console.ReadLine());
            Boolean userWantToProceed = true;
            int rowIndex = ROW_INDEX_ZERO;
            int columnIndex = COLUMN_INDEX_ZERO;
            int[,] array2DMode1 = new int[rows, colums];
            string[,] array2DMode2 = new string[rows, colums];
            Console.WriteLine($"Please select the mode you want to use\n {MODE_WITH_USER_INPUT} = user can choose the values in array \n {MODE_X_AND_O} = Xs and Os");
            int selectedMode = Convert.ToInt32(Console.ReadLine());
            if (selectedMode == MODE_WITH_USER_INPUT)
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

            if (selectedMode == MODE_X_AND_O)
            {
                while (rowIndex <= rows - ROWS_OFFSET)
                {
                    string characterToFillInArray = "";
                    if ((rowIndex + columnIndex) % 2 == REMAINDER_IS_ZERO)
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
                if (selectedMode == MODE_WITH_USER_INPUT)
                {
                Console.Write($"{array2DMode1[rowIndex, columnIndex]}\t");
                }
                if (selectedMode == MODE_X_AND_O)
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
