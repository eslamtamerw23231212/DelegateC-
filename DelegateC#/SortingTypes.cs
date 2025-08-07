using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateC_
{
    internal class SortingTypes
    {
        public static bool CompareGreater(int X,int Y)
        {
            return X > Y;
        }
        public static bool CompareSmaller(int X,int Y)
        {
            return X < Y;
        }
        public static bool SortAsc(string X,string Y)
        {
            return X?.Length > Y?.Length;
        }
        public static bool SortDesc(string X,string Y)
        {
            return X?.Length < Y?.Length;

        }
    }
}
