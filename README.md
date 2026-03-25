# Smarter Technology Package Sorter (C# / .NET)

## Overview

This project is a solution to the **Smarter Technology robotic automation factory coding challenge**.

The goal is to determine which stack a package should be dispatched to based on its **dimensions** and **mass**.

The solution is implemented in **C#** using clean, readable, and modular code.

---

## Challenge Objective

Implement the function:

```csharp
Sort(width, height, length, mass)
```

This function returns the name of the stack where the package should go:

- `STANDARD`
- `SPECIAL`
- `REJECTED`

---

## Sorting Rules

A package is considered:

### Bulky
If **either** of the following is true:

- Volume (`width × height × length`) is **greater than or equal to 1,000,000 cm³**
- Any single dimension (`width`, `height`, or `length`) is **greater than or equal to 150 cm**

### Heavy
If:

- Mass is **greater than or equal to 20 kg**

---

## Dispatch Rules

- **STANDARD**  
  If the package is **not bulky** and **not heavy**

- **SPECIAL**  
  If the package is **either bulky or heavy**

- **REJECTED**  
  If the package is **both bulky and heavy**

---

## Solution Approach

The solution separates the logic into small, focused methods:

- `Sort(...)` → Main classification function
- `IsBulky(...)` → Checks bulky conditions
- `IsHeavy(...)` → Checks heavy condition
- `RunTests()` → Executes sample test cases
- `Test(...)` → Validates expected results

### Important Implementation Detail

The volume is calculated using `long` instead of `int`:

```csharp
long volume = (long)width * height * length;
```

This avoids integer overflow for larger input values.

---

## Time and Space Complexity

- **Time Complexity:** `O(1)`
- **Space Complexity:** `O(1)`

The solution performs a constant number of checks regardless of input size.

---

## Project Files

- `Program.cs` → Main C# implementation with test cases
- `README.md` → Documentation and explanation

---

## Code

```csharp
using System;

public class Program
{
    public static void Main(string[] args)
    {
        RunTests();
    }

    public static string Sort(int width, int height, int length, int mass)
    {
        bool isBulky = IsBulky(width, height, length);
        bool isHeavy = IsHeavy(mass);

        if (isBulky && isHeavy)
            return "REJECTED";

        if (isBulky || isHeavy)
            return "SPECIAL";

        return "STANDARD";
    }

    private static bool IsBulky(int width, int height, int length)
    {
        long volume = (long)width * height * length;

        bool exceedsVolumeLimit = volume >= 1_000_000;
        bool exceedsDimensionLimit = width >= 150 || height >= 150 || length >= 150;

        return exceedsVolumeLimit || exceedsDimensionLimit;
    }

    private static bool IsHeavy(int mass)
    {
        return mass >= 20;
    }

    private static void RunTests()
    {
        Test(10, 10, 10, 5, "STANDARD");
        Test(200, 10, 10, 5, "SPECIAL");
        Test(100, 100, 100, 5, "SPECIAL");
        Test(10, 10, 10, 25, "SPECIAL");
        Test(200, 100, 100, 25, "REJECTED");
        Test(150, 10, 10, 20, "REJECTED");
        Test(149, 149, 45, 19, "STANDARD");
    }

    private static void Test(int width, int height, int length, int mass, string expected)
    {
        string result = Sort(width, height, length, mass);

        Console.WriteLine(
            $"Input: ({width}, {height}, {length}, {mass}) => Result: {result} | Expected: {expected} | {(result == expected ? "PASS" : "FAIL")}"
        );
    }
}
```

---

## Sample Test Cases

| Width | Height | Length | Mass | Expected |
|------:|-------:|-------:|-----:|----------|
| 10 | 10 | 10 | 5 | STANDARD |
| 200 | 10 | 10 | 5 | SPECIAL |
| 100 | 100 | 100 | 5 | SPECIAL |
| 10 | 10 | 10 | 25 | SPECIAL |
| 200 | 100 | 100 | 25 | REJECTED |
| 150 | 10 | 10 | 20 | REJECTED |
| 149 | 149 | 45 | 19 | STANDARD |

---

## How to Run

### Option 1: Using .NET CLI

If you have the .NET SDK installed:

```bash
dotnet new console -n smarter-tech-package-sorter
cd smarter-tech-package-sorter
```

Replace the generated `Program.cs` with the provided solution, then run:

```bash
dotnet run
```

---

### Option 2: Using Replit

1. Create a new **C# Repl**
2. Paste the contents of `Program.cs`
3. Click **Run**

---

## Expected Output

```bash
Input: (10, 10, 10, 5) => Result: STANDARD | Expected: STANDARD | PASS
Input: (200, 10, 10, 5) => Result: SPECIAL | Expected: SPECIAL | PASS
Input: (100, 100, 100, 5) => Result: SPECIAL | Expected: SPECIAL | PASS
Input: (10, 10, 10, 25) => Result: SPECIAL | Expected: SPECIAL | PASS
Input: (200, 100, 100, 25) => Result: REJECTED | Expected: REJECTED | PASS
Input: (150, 10, 10, 20) => Result: REJECTED | Expected: REJECTED | PASS
Input: (149, 149, 45, 19) => Result: STANDARD | Expected: STANDARD | PASS
```

---

## Notes

- The implementation prioritizes:
  - Correct sorting logic
  - Readability and maintainability
  - Edge case handling
  - Basic test coverage
  - Overflow-safe volume calculation

---

## Author

Created as a C#/.NET solution for the Smarter Technology package sorting challenge.
