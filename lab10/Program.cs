class Equal
{
    public double A { get; set; }
    public double B { get; set; }

    public Equal(double a, double b)
    {
        A = a;
        B = b;
    }

    public double Func(double x)
    {
        return A * x + B;
    }

    public string Root()
    {
        if (A == 0 && B == 0)
            return "Рівняння має безліч коренів.";
        else if (A == 0 && B != 0)
            return "Рівняння не має коренів.";
        else
            return $"Корінь рівняння: x = {B / A}";
    }

    public void Print()
    {
        Console.WriteLine($"A = {A}, B = {B}");
    }
}

class Program
{
    
   static double ReadDouble(string message)
    {
        double value;
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            if (double.TryParse(input, out value))
            {
                return value;
            }
            else
            {
                Console.WriteLine("Помилка: введіть число!");
            }
        }
    }

    static void Main()
    {
        try
        {
            double a = ReadDouble("Введіть A: ");
            double b = ReadDouble("Введіть B: ");

            Equal eq = new Equal(a, b);
            eq.Print();

            double x = ReadDouble("Введіть X: ");

            double y = eq.Func(x);
            Console.WriteLine($"y = Ax + B = {y}");

            string result = eq.Root();
            Console.WriteLine(result);
        }
        catch
        {
            Console.WriteLine("Сталася непередбачена помилка.");
        }
    }
}

