using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog7312_ICE1_GR21
{
    // Static class for sorting algorithms
    public static class Sorting
    {
        // Insertion Sort algorithm (ascending order)
        public static void InsertionSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;

                // Move elements greater than key one position ahead
                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
        }
        //https://www.geeksforgeeks.org/dsa/insertion-sort-algorithm/

        // Bubble Sort algorithm (ascending order)
        public static void BubbleSort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        // Swap if elements are in the wrong order
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
        }
        //https://www.geeksforgeeks.org/dsa/bubble-sort-algorithm/
    }
}
