using System;

public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // Guard clauses
        if (student is null) 
            throw new ArgumentNullException(nameof(student));
            
        if (course is null) 
            throw new ArgumentNullException(nameof(course));

        if (course.Capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(course), "System constraint: Capacity must be greater than zero.");

        if (course.EnrolledCount >= course.Capacity)
            throw new InvalidOperationException("Course is already full.");

        // Switch expression on student.GPA
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "GoodStanding",
            _       => "AcademicWarning" 
        };

        Console.WriteLine($"{student.Name} is in {standing}.");

        // Increment enrolled count
        course.EnrolledCount++;

        // Return the object using the version defined in Models.cs
        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
    }
}



