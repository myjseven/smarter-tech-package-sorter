using System;

public class PackageSorter
{
    public static void Main(string[] args)
    {
        // Sample test cases
        RunTests();
    }

    public static string Sort(int width, int height, int length, int mass)
    {
        bool isBulky = IsBulky(width, height, length);
        bool isHeavy = IsHeavy(mass);

        return GetStack(isBulky, isHeavy);
    }

    private static bool IsBulky(int width, int height, int length)
    {
        long volume = CalculateVolume(width, height, length);

        bool isVolumeBulky = volume >= 1_000_000;
        bool isDimensionBulky = width >= 150 || height >= 150 || length >= 150;

        return isVolumeBulky || isDimensionBulky;
    }

    private static bool IsHeavy(int mass)
    {
        return mass >= 20;
    }

    private static long CalculateVolume(int width, int height, int length)
    {
        // long to avoid integer overflow for large inputs
        return (long)width * height * length;
    }

    private static string GetStack(bool isBulky, bool isHeavy)
    {
        if (isBulky && isHeavy)
            return "REJECTED";

        if (isBulky || isHeavy)
            return "SPECIAL";

        return "STANDARD";
    }

    private static void RunTests()
    {
        Test(10, 10, 10, 5, "STANDARD");        // Not bulky, not heavy
        Test(200, 10, 10, 5, "SPECIAL");        // Bulky by dimension
        Test(100, 100, 100, 5, "SPECIAL");      // Bulky by volume
        Test(10, 10, 10, 25, "SPECIAL");        // Heavy only
        Test(200, 100, 100, 25, "REJECTED");    // Bulky + heavy
        Test(150, 10, 10, 20, "REJECTED");      // Edge case: exact thresholds
        Test(149, 149, 45, 19, "STANDARD");     // Below thresholds
    }

    private static void Test(int width, int height, int length, int mass, string expected)
    {
        string result = Sort(width, height, length, mass);
        Console.WriteLine(
            $"Input: ({width}, {height}, {length}, {mass}) => Result: {result} | Expected: {expected} | {(result == expected ? "PASS" : "FAIL")}"
        );
    }
}