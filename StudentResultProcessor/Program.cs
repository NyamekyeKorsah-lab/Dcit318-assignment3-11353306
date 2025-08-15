using System;
using System.Collections.Generic;
using System.IO;

// Student class
public class Student
{
    public int Id;
    public string FullName;
    public int Score;

    public Student(int id, string fullName, int score)
    {
        Id = id;
        FullName = fullName;
        Score = score;
    }

    public string GetGrade()
    {
        return Score switch
        {
            >= 80 => "A",
            >= 70 => "B",
            >= 60 => "C",
            >= 50 => "D",
            _ => "F"
        };
    }
}

// Custom exceptions
public class InvalidScoreFormatException : Exception
{
    public InvalidScoreFormatException(string message) : base(message) { }
}

public class MissingFieldException : Exception
{
    public MissingFieldException(string message) : base(message) { }
}

// Processor class
public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string inputFilePath)
    {
        var students = new List<Student>();

        using var reader = new StreamReader(inputFilePath);
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            var parts = line.Split(',');

            if (parts.Length != 3)
                throw new MissingFieldException($"Missing data in line: {line}");

            if (!int.TryParse(parts[0].Trim(), out int id))
                throw new FormatException($"Invalid ID in line: {line}");

            if (!int.TryParse(parts[2].Trim(), out int score))
                throw new InvalidScoreFormatException($"Invalid score in line: {line}");

            students.Add(new Student(id, parts[1].Trim(), score));
        }

        return students;
    }

    public void WriteReportToFile(List<Student> students, string outputFilePath)
    {
        using var writer = new StreamWriter(outputFilePath);
        foreach (var student in students)
        {
            writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
        }
    }
}

// Main program
public class Program
{
    public static void Main()
    {
        string inputFile = "students.txt";
        string outputFile = "report.txt";

        // Sample input file
        File.WriteAllLines(inputFile, new[]
        {
            "101,Alice Smith,84",
            "102,Bob Johnson,73",
            "103,Charlie Brown,45"
        });

        var processor = new StudentResultProcessor();

        try
        {
            var students = processor.ReadStudentsFromFile(inputFile);
            processor.WriteReportToFile(students, outputFile);

            Console.WriteLine("Report generated successfully. Contents:");
            Console.WriteLine(File.ReadAllText(outputFile));
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (InvalidScoreFormatException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (MissingFieldException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }
}
