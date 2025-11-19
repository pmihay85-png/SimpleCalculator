namespace SimpleCalculator
{
    internal class Calculator
    {
        static void Main()
        {
            int a = 1;
            int b = 2;
            int c = 3;
            int d = 4;
            int e = 5;
            int f = 6;
            int g = 7;
            int h = 8;
            int i = 9;

            Console.WriteLine(a + b);
            Console.WriteLine(c + d);
            Console.WriteLine(e + f);
            Console.WriteLine(g + h);
            Console.WriteLine(i + (g + h));
            Console.WriteLine(i-a);
            Console.WriteLine(i-b); 
            Console.WriteLine(i-c);
            Console.WriteLine(i-d);
            Console.WriteLine(i-e);
            Console.WriteLine(i/c);
            Console.WriteLine(i/d);
            Console.WriteLine(i/e);
            Console.WriteLine((a*b) + c);
            Console.WriteLine(i/0.05);


        }
    }
}
