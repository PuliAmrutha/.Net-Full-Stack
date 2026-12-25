using System;

class ExplicitTypeCasting
{
    static void Main()
    {
        // 1. Double to Int
        double a = 10.75;
        int b = (int)a;

        Console.WriteLine("1. Double to Int");
        Console.WriteLine("Before Conversion: " + a);
        Console.WriteLine("After Conversion: " + b);


        // 2. Decimal to Int
        decimal c = 25.89m;
        int d = (int)c;

        Console.WriteLine("\n2. Decimal to Int");
        Console.WriteLine("Before Conversion: " + c);
        Console.WriteLine("After Conversion: " + d);


        // 3. Long to Int
        long e = 100000;
        int f = (int)e;

        Console.WriteLine("\n3. Long to Int");
        Console.WriteLine("Before Conversion: " + e);
        Console.WriteLine("After Conversion: " + f);


        // 4. Int to Char
        int g = 65;
        char h = (char)g;

        Console.WriteLine("\n4. Int to Char");
        Console.WriteLine("Before Conversion: " + g);
        Console.WriteLine("After Conversion: " + h);
    }
}
