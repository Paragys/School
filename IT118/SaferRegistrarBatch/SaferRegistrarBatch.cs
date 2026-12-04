List<Course> courses = new List<Course>
{
    new Course("IT118", 0),
    new Course("STAT361", 15),
    new Course("IT101", 10)
};

int[] updates = { 6, -3, 4 };

for (int i = 0; i < courses.Count; i++)
{
    Course course = courses[i];
    int change = updates[i];

    try
    {
        course.Enroll(change);
        Console.WriteLine($"{course.Code}: Enrolled {change}. New count: {course.EnrolledCount}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"{course.Code} rejected update ({change}): {ex.Message}");
    }
}

string[] codesToFind = { "IT118", "BIO999" };

foreach (string code in codesToFind)
{
    Course? result = FindCourseByCode(courses, code);

    if (result is null)
    {
        Console.WriteLine($"{code} was not found.");
    }
    else
    {
        Console.WriteLine($"Found {result.Code}: {result.EnrolledCount} enrolled.");
    }
}

List<Course> emptyCourses = new List<Course>();

try
{
    int average = CalculateAverageEnrollment(courses);
    Console.WriteLine($"Average class enrollment: {average}");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Cannot calculate average with 0.");
}
finally
{
    Console.WriteLine("Average class enrollment calculation finished.");
}

try
{
    int emptyAverage = CalculateAverageEnrollment(emptyCourses);
    Console.WriteLine($"Average class enrollment (empty list): {emptyAverage}");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Cannot calculate average class enrollment with 0.");
}
finally
{
    Console.WriteLine("Average class enrollment calculation finished.");
}

Course? FindCourseByCode(List<Course> courses, string code)
{
    foreach (Course course in courses)
    {
        if (course.Code.ToLower() == code.ToLower())
        {
            return course;
        }
    }

    return null;
}

int CalculateAverageEnrollment(List<Course> courses)
{
    int total = 0;
    foreach (Course course in courses)
    {
        total += course.EnrolledCount;
    }

    return total / courses.Count;
}

class Course
{
    public string Code { get; }
    public int EnrolledCount { get; private set; }

    public Course(string code, int enrolledCount)
    {
        Code = code;
        EnrolledCount = enrolledCount;
    }

    public void Enroll(int additionalStudents)
    {
        if (additionalStudents < 0)
        {
            throw new ArgumentException("Cannot enroll a negative number of students.");
        }

        EnrolledCount += additionalStudents;
    }
}