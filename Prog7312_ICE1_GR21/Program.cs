using System;

namespace Prog7312_ICE1_GR21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Define matrix data
            int[,] matrixData = {
                { 3, 5, 2, 6 },
                { 7, 1, 4, 1 },
                { 6, 9, 8, 5 }
            };

            // Create matrix object
            Matrix matrix = new Matrix(matrixData);

            // Print matrix info
            matrix.PrintMatrix();
            matrix.PrintRowSums();
            matrix.PrintMinAndMax();

            // Insertion sort, then restore
            matrix.SortRowsWithInsertionSort();
            matrix.RestoreOriginal();

            // Bubble sort
            matrix.SortRowsWithBubbleSort();
        }
    }
}
