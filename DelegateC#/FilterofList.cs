using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateC_
{
    internal class FilterofList
    {
        public static bool CheckOdd(int Number)
        {
            return Number % 2 != 0;
        }
        public static bool CheckEven(int Number)
        {
            return Number % 2 == 0;
        }
        public static bool DivisibleBy7(int Number)
        {
            return Number % 7 == 0;
        }
        public static bool DivisibleBy10(int Number)
        {
            return Number % 10 == 0;
        }
        public static bool CheckLengthMorethanFour(string Name)
        {
            return Name?.Length > 4;
        }
        public static bool CheckLengthLessthanFour(string Name)
        {
            return Name?.Length < 4;
        }
    }

}
