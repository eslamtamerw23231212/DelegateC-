using DelegateC_;

Predicate<int> predicate = TestBuiltDelegate.CheckPositive;
bool Result = predicate.Invoke(10);
Console.WriteLine(Result);
Console.WriteLine("-------------------------------");
Func<int, string> Func = TestBuiltDelegate.Casting;
string Result2 = Func.Invoke(10);
Console.WriteLine(Result2);
Console.WriteLine("------------------------");
Predicate<int> predicate1 = delegate (int Number) { return Number > 0; }; //anynomous method
Func<int, string> func1 = delegate (int Number) { return Number.ToString(); };
Action action = delegate { return; };
// Lambda Expression
Predicate<int> predicate2 = Number => Number > 0;
Func<int, string> fun2 = (Number) => Number.ToString();
Action action1 = () => { return; }; //void in lamdba cannot accept parameters
