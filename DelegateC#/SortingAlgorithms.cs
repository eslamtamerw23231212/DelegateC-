using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateC_
{
    internal class SortingAlgorithms
    {
        // Corrected spelling of the delegate name
        public delegate bool SortingAlgorithmsDelegate<T>(T X, T Y);

        // Generic BubbleSort using IComparable
        public static void BubbleSort<T>(T[] array,SortingAlgorithmsDelegate <T> sortingTypes) where T : IComparable<T>
        {
            if (array is not null)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    for (int j = 0; j < array.Length - i - 1; j++)
                    {
                        if (array[j].CompareTo(array[j + 1]) > 0)
                        {
                            Swap(ref array[j], ref array[j + 1]);
                        }
                    }
                }
            }
        }

        // Swap method must be inside the class
        private static void Swap<T>(ref T x, ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] numbers = { 7, 4, 2, 1, 3, 5 };
            //string[] Names = { "Ali", "Mohamed", ",Mahmoud", "Othman" };
            ////SortingAlgorithms.BubbleSort(numbers);

            ////foreach (int i in numbers)
            ////{
            ////    Console.WriteLine(i);
            ////}
            //SortingAlgorithms.SortingAlgorithmsDelegate<int> sortingTypes = SortingTypes.CompareGreater;
            //SortingAlgorithms.BubbleSort<int>(numbers, sortingTypes);
            //foreach(string name in Names)
            //{
            //    Console.WriteLine(name);
            //}
            //foreach(int item in numbers)
            //{
            //    Console.WriteLine(item);
            //}
            
        }
    }
}
