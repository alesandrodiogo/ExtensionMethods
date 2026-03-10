using ExtensionMethods.Extensions;

namespace ExtensionMethods;

internal class Program
{
    static void Main(string[] args)
    {
        DateTime dt = new DateTime(2026, 03, 10, 20, 00, 45);
        Console.WriteLine(dt.ElapsedTime());


        string s1 = "Good morning my dears students";
        Console.WriteLine(s1.Cut(10));
    }
}
