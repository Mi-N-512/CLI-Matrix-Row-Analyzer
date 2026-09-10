using System;

namespace Prog7312_ICE1_GR21
{
    class Matrix
    {
        // 2D array to store the current working matrix
        private int[,] data;
        // Original unmodified matrix (used for resetting)
        private int[,] originalData;
        private int rows;
        private int cols;

        // Constructor: accepts a 2D array and stores both a working copy and the original copy
        public Matrix(int[,] input)
        {
            rows = input.GetLength(0);                 
            cols = input.GetLength(1);                 
            data = (int[,])input.Clone();              
            originalData = (int[,])input.Clone();      // saved original for restoration
        }

        // Prints the sum of each row in the matrix
        public void PrintRowSums()
        {
            Console.WriteLine("Row Sums:");
            for (int i = 0; i < rows; i++)
            {
                int sum = 0;
                for (int j = 0; j < cols; j++)
                {
                    // add each element in the row
                    sum += data[i, j];
                }
                            
                Console.WriteLine($"Row {i + 1} sum: {sum}");
            }
        }

        // Prints the matrix in a tabulated format
        public void PrintMatrix()
        {
            Console.WriteLine("\nMatrix:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write(data[i, j] + "\t");   

                Console.WriteLine("\n");
            }
        }

        // Finds and prints the smallest and largest elements in the matrix
        public void PrintMinAndMax()
        {
            int min = data[0, 0];                      // assume first element is min
            int max = data[0, 0];                      // assume first element is max

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (data[i, j] < min)
                        min = data[i, j];              // update min if smaller found
                    if (data[i, j] > max)
                        max = data[i, j];              // update max if larger found
                }
            }
            Console.WriteLine("\nMin and Max elements in the matrix:");
            Console.WriteLine($"\nSmallest element: {min}");
            Console.WriteLine($"Largest element: {max}");
        }

        // Sorts each row of the matrix using the Insertion Sort algorithm from sorting.cs
        public void SortRowsWithInsertionSort()
        {
            Console.WriteLine("\nSorting each row using Insertion Sort:");
            for (int i = 0; i < rows; i++)
            {
                int[] row = GetRow(i);                 
                Sorting.InsertionSort(row);            
                SetRow(i, row);                        

                // Display the sorted row
                Console.Write("Row " + (i + 1) + ": ");
                foreach (var item in row)
                    Console.Write(item + " ");
                Console.WriteLine();
            }
        }

        // Sorts each row using Bubble Sort algorithm from sorting.cs
        public void SortRowsWithBubbleSort()
        {
            Console.WriteLine("\nSorting each row using Bubble Sort:");
            for (int i = 0; i < rows; i++)
            {
                int[] row = GetRow(i);                 
                Sorting.BubbleSort(row);               
                SetRow(i, row);                       

                // Display the sorted row
                Console.Write("Row " + (i + 1) + ": ");
                foreach (var item in row)
                    Console.Write(item + " ");
                Console.WriteLine();
            }
        }

        // Restores the matrix to its original unsorted state
        public void RestoreOriginal()
        {
            data = (int[,])originalData.Clone();       
        }

        // Returns a specified row of the matrix as a 1D array
        private int[] GetRow(int rowIndex)
        {
            int[] row = new int[cols];
            for (int j = 0; j < cols; j++)
                row[j] = data[rowIndex, j];            
            return row;
        }

        // Replaces a row in the matrix with the provided array
        private void SetRow(int rowIndex, int[] row)
        {
            for (int j = 0; j < cols; j++)
                data[rowIndex, j] = row[j];          
        }
    }
}
