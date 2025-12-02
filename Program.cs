using System;

class Program
{
    public static int[] GetSequence(int a, int b)
    {
        int length = Math.Abs(a - b) + 1;

        int[] result = new int[length];
 
        int start = Math.Min(a, b);

        for (int i = 0; i < length; i++)
        {
            result[i] = start + i;
        }
     
        return result;
    }
    
    public static char[] GetSequence(char a, char b)
    {
        int length = Math.Abs(a - b) + 1;
        
        char[] result = new char[length];
        
        char start = a < b ? a : b;
        
        for (int i = 0; i < length; i++)
        {
            result[i] = (char)(start + i);
        }
       
        return result;
    }

    static void Main()
    {
        Console.WriteLine("числа:");
        int[] numbers = GetSequence(2, 4);

        Console.Write("массив: ");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i]);
            if (i < numbers.Length - 1) Console.Write(", ");
        }
        Console.WriteLine();
        
        Console.WriteLine("Символы:");
        char[] symbols = GetSequence('B', 'D');
        
        Console.Write("ьассив: ");
        for (int i = 0; i < symbols.Length; i++)
        {
            Console.Write("'" + symbols[i] + "'");
            if (i < symbols.Length - 1) Console.Write(", ");
        }
        Console.WriteLine();
    }
}