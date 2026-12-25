using System;

class ImplicitTypeCasting
{
    static void Main()
    {
        // 1. byte to int
        byte a = 10;
        int b = a;

        Console.WriteLine("1. Byte to Int");
        Console.WriteLine("Original Byte Value: " + a);
        Console.WriteLine("Converted Int Value: " + b);


        // 2. int to long
        int c = 1000;
        long d = c;

        Console.WriteLine("\n2. Int to Long");
        Console.WriteLine("Original Int Value: " + c);
        Console.WriteLine("Converted Long Value: " + d);


        // 3. int to double
        int e = 500;
        double f = e;

        Console.WriteLine("\n3. Int to Double");
        Console.WriteLine("Original Int Value: " + e);
        Console.WriteLine("Converted Double Value: " + f);


        // 4. char to int
        char ch = 'A';
        int ascii = ch;

        Console.WriteLine("\n4. Char to Int");
        Console.WriteLine("Original Char Value: " + ch);
        Console.WriteLine("Converted Int Value: " + ascii);
    }
}
