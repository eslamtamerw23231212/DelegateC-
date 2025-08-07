using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateC_
{
    internal class TestBuiltDelegate
    {
        public static bool CheckPositive(int Number) //Predicate
        {
            return Number > 0;
        }
        public static string Casting(int Number) //FunT<>
        {
            return Number.ToString();
        }
        public void Print() //Action built-in delegate
        {
            Console.WriteLine("Hello Route");
        }
    }
}
