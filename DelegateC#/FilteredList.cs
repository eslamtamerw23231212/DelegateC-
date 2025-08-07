using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateC_
{
    internal class FilteredList
    {
        public delegate bool FilteredListDelegate<T>(T A);
        public static List<T> FindOddNumbers<T>(List<int> list,FilteredListDelegate<T>  filteredlist)
        {
            List<int> result = new List<int>();
            if (result?.Count > 0)
            {
                for(int i = 0; i < result?.Count; i++)
                {
                    if (result[i] % 2 == 0)
                    {
                        result.Add(result[i]);
                    }
                }
            }
            return result;   
        }
    }
    internal class Program4 { 
        static void Main(string[] args)
        {
            List<string> Names = new List<string>() { "Ahmed", "Aya", "Rana", "Khalid" };
            FilteredList.FilteredListDelegate<string> filterlist = FilterofList.CheckLengthLessthanFour;
            foreach(string name in Names)
            {
                Console.WriteLine(name);
            }

            //List<int> OddNumbers = FilteredList.FindOddNumbers(Numbers);
            //foreach(int i in OddNumbers)
            //{
            //    Console.WriteLine(i);
            //}\
           

        }
    }
   
}
