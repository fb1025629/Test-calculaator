

namespace Program;

class Program
{
  // This previosly was Main but had to be changed.
    static void run()
    {
        Random rand = new Random();
        int x = rand.Next(1,101);
        int y = rand.Next(0,51);


        Console.WriteLine($"x = {x}");
        Console.WriteLine($"y = {y}");
        Console.WriteLine(Calculator.addition(x, y));
        Console.WriteLine(Calculator.subtraction(x, y));
        Console.WriteLine(Calculator.multiplication(x, y));
        Console.WriteLine(Calculator.division(x, y));
        Console.WriteLine(Calculator.Modulus(x, y));
    }
}
