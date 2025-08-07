//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DelegateC_
//{
//    internal class StringFunctions
//    {
//        public delegate int StringFunctionsDelegate(string s);
//        public static int CountofUpperCase(string str01)
//        {
//            int Count = 0;
//            if (str01?.Length > 0)
//            {
//                for(int i = 0; i < str01.Length; i++)
//                {
//                    if (char.IsUpper(str01[i])){
//                        Count++;
//                    }
//                }
//            }
//            return Count;
//        }
//        public static int CountofLowerCase(string str02)
//        {
//            int Count = 0;
//            if (str02?.Length > 0)
//            {
//                for (int i = 0; i < str02.Length; i++)
//                {
//                    if (char.IsLower(str02[i]))
//                    {
//                        Count++;
//                    }
//                }
//            }
//            return Count;
//        }
//    }
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            StringFunctions.StringFunctionsDelegate  stringFunc;
//            stringFunc = StringFunctions.CountofUpperCase;
//            stringFunc = StringFunctions.CountofLowerCase;
//            int Result = stringFunc.Invoke("Route");
//            int Result2 = stringFunc.Invoke("Route");
//            Console.WriteLine($"Count of upper case: {Result}");
//            Console.WriteLine($"Count of lower case : {Result2}");
            
//        }


//    }
//}
