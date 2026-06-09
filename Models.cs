using System; // FIX: This line MUST be here at the top of the file!

// Immutable by design — the logging pipeline cannot corrupt this
public record EnrollmentRecord(string StudentId, string CourseCode, DateTime EnrolledAt);



public class Course
{
    public required string Code { get; init; }
    public required string Title
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Title cannot be empty or whitespace.", nameof(value));
    }

    public int Capacity
    {
        get;
        set => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "System constraint: Capacity must be greater than zero.");
    }
    public int EnrolledCount { get; set; }
}






public class Student
{
    private string _name = string.Empty;
    private int _age;
    private decimal _gpa;

    public required string Id { get; init; }

    public required string Name
    {
        get => _name;
        set => _name = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Name cannot be empty or whitespace.", nameof(value));
    }

    public int Age
    {
        get => _age;
        set => _age = value is >= 16 and <= 100
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Age must be between 16 and 100.");
    }

    public decimal GPA
    {
        get => _gpa;
        set => _gpa = value is >= 0.0m and <= 4.0m
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "GPA must be between 0.0 and 4.0.");
    }
}



public interface IGradable
{
string Title { get; }
decimal CalculateGrade();
}



public class Quiz : IGradable
{
public required string Title { get; init; }
public required int CorrectAnswers { get; init; }
public required int TotalQuestions { get; init; }
public decimal CalculateGrade()
{
if (TotalQuestions == 0) return 0m;
return (decimal)CorrectAnswers / TotalQuestions * 100m;
}
}
public class LabAssignment : IGradable
{
public required string Title { get; init; }
public required decimal FunctionalityScore { get; init; }
public required decimal CodeQualityScore { get; init; }
public decimal CalculateGrade()
{
// 70% functionality, 30% code quality
return (FunctionalityScore * 0.7m) + (CodeQualityScore * 0.3m);
}
}