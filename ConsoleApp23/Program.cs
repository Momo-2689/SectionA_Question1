using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter student name: ");
        string studentName = Console.ReadLine();

        // Get 3 validated marks
        double mark1 = GetValidMark("Enter mark for Subject 1: ");
        double mark2 = GetValidMark("Enter mark for Subject 2: ");
        double mark3 = GetValidMark("Enter mark for Subject 3: ");
        

        double total = mark1 + mark2 + mark3;
        double average = total / 3;

        string result = (average >= 50) ? "PASS" : "FAIL";

        Console.WriteLine("\n===== STUDENT RESULTS =====");
        Console.WriteLine($"Student Name: {studentName}");
        Console.WriteLine($"Total Marks: {total}");
        Console.WriteLine($"Average Marks: {average:F1}");
        Console.WriteLine($"Result: {result}");
        Console.WriteLine($"Result Issued At: {DateTime.Now:dd MMM yyyy HH:mm:ss}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // Method to validate numeric input
    static double GetValidMark(string message)
    {
        double mark;
        Console.Write(message);

        while (!double.TryParse(Console.ReadLine(), out mark))
        {
            Console.Write("Invalid input. Please enter a numeric value: ");
        }

        return mark;
    }
}
