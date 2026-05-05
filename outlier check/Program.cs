using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

        Array.Sort(data);

        double q1 = GetPercentile(data, 25);
        double q3 = GetPercentile(data, 75);
        double iqr = q3 - q1;

        Console.WriteLine("Outlier Check:\n");

        foreach (var num in data)
        {
            if (num < q1 - 1.5 * iqr || num > q3 + 1.5 * iqr)
                Console.WriteLine(num + " → Outlier");
            else
                Console.WriteLine(num + " → Not Outlier");
        }
    }

    static double GetPercentile(int[] sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Length + 1);

        int index = (int)position;

        if (index <= 0) return sortedData[0];
        if (index >= sortedData.Length) return sortedData[sortedData.Length - 1];

        double fraction = position - index;

        return sortedData[index - 1] + fraction * (sortedData[index] - sortedData[index - 1]);
    }
}
