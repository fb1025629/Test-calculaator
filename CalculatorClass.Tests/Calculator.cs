


public class Calculator
{
    static public string division(double x,double y)
    {
        if (y != 0)
        {
            double divide = x / y;
            return $"{x} / {y} = {divide}";
        }
        else
        {
            return "division by zero is not allowed";
        }
    }
    static public string multiplication(int x, int y)
    {
        int multiply = x * y;
        return $"{x} * {y} = {multiply}";
    }
    static public string addition(int x, int y)
    {        
        int add = x + y;
        return $"{x} + {y} = {add}";
    }
    static public string subtraction(int x, int y)
    {
        int sub = x - y;
        return $"{x} - {y} = {sub}";
    }
    static public string Modulus(int x, int y)
    {
    if (y != 0)
        {
            double module = x % y;
            return $"{x} % {y} = {module}";
        }
        else
        {
            return "division by zero is not allowed";
        }
    }
}
