# Exponential Function Calculator (e^x)

A C# Console Application that approximates the exponential function e^x using a mathematical series and a `for` loop.

## How It Works
1. Asks the user to enter a value for x.
2. Initializes the sum and term variables to 1.
3. Uses a `for` loop to calculate 20 terms of the exponential series.
4. Updates each term using the previous term.
5. Adds each term to the total sum.
6. Displays the approximate value of e^x.

## Mathematical Formula

The program uses the Taylor series expansion:

e^x = 1 + x/1! + x²/2! + x³/3! + ...

## Technologies Used
- C#
- .NET
- For Loop
- Mathematical Series

## Example

**Input:**
```text
Enter x: 1
```

**Output:**
```text
e^x = 2.7182818284590455
```

*Note: The result is an approximation calculated using 20 terms.*

## Concepts Practiced
- Double data type.
- User input using `Console.ReadLine()`.
- Type conversion using `double.Parse()`.
- For loops.
- Mathematical calculations.
- Accumulation using variables.

## Author
**Mohand Ahmed**

Computer Science Student | Aspiring Software Developer
