using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateC_
{
    internal class Calculator
    {
        public delegate int SimpleCalculatorDelegate(int X, int Y);
       
        
    }
    internal class Program2 { 
        static void Main(string[] args)
        {
           int x1=10, y1 = 9;
            Calculator.SimpleCalculatorDelegate calc = SimpleofCalculator.Subtract;
            Console.WriteLine($"Subtract of Two Numbers is :{x1 - y1}");
            Console.WriteLine("----------------");
            Calculator.SimpleCalculatorDelegate calc1 = SimpleofCalculator.Add;
            Console.WriteLine($"The Add of two numbers is :{x1 + y1}");
            Console.WriteLine("----------------");

            Calculator.SimpleCalculatorDelegate calc3 = SimpleofCalculator.Multiply;
            Console.WriteLine($"The Multiply of Two Numbers is :{x1 * y1}");
            Console.WriteLine("--------------");
            Calculator.SimpleCalculatorDelegate calc4 = SimpleofCalculator.Division;
            Console.WriteLine($"The Division of Two Numbers is : {x1 / y1}");
            Console.WriteLine("-------------");
        }
    }

}
