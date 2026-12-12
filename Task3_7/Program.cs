using Microsoft.Data.SqlClient;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string connectionString = "Server=.;Database=UniversityDB;Trusted_Connection=True;TrustServerCertificate=True;";

using SqlConnection conn = new SqlConnection(connectionString);
conn.Open();

// 1 & 2. Üç cədvəlin JOIN-i, yalnız "C#" fənni və qiymətə görə azalan sıra (DESC)
Console.WriteLine("--- 1 & 2. 'C#' fənni üzrə nəticələr (Azalan sıra ilə) ---");
string csharpGradesQuery = @"
    SELECT s.FirstName, s.LastName, c.CourseName, g.Score
    FROM Grades g
    INNER JOIN Students s ON g.StudentId = s.StudentId
    INNER JOIN Courses c ON g.CourseId = c.CourseId
    WHERE c.CourseName = N'C#'
    ORDER BY g.Score DESC";

using (SqlCommand cmd = new SqlCommand(csharpGradesQuery, conn))
using (SqlDataReader reader = cmd.ExecuteReader())
{
    while (reader.Read())
    {
        Console.WriteLine($"{reader["FirstName"]} {reader["LastName"]} | Fənn: {reader["CourseName"]} | Qiymət: {reader["Score"]}");
    }
    Console.WriteLine();
}

// 3. Hər fənn üzrə orta qiymət (JOIN + GROUP BY)
Console.WriteLine("--- 3. Hər fənn üzrə orta qiymət ---");
string courseAvgQuery = @"
    SELECT c.CourseName, AVG(g.Score * 1.0) AS AverageScore
    FROM Courses c
    INNER JOIN Grades g ON c.CourseId = g.CourseId
    GROUP BY c.CourseName";

using (SqlCommand cmd = new SqlCommand(courseAvgQuery, conn))
using (SqlDataReader reader = cmd.ExecuteReader())
{
    while (reader.Read())
    {
        Console.WriteLine($"{reader["CourseName"]}: {reader["AverageScore"]:F2}");
    }
    Console.WriteLine();
}

// 4. Əlavə: Heç bir qiyməti olmayan tələbələr (LEFT JOIN + WHERE g.GradeId IS NULL)
Console.WriteLine("--- 4. Heç bir qiyməti olmayan tələbələr ---");
string noGradesQuery = @"
    SELECT s.FirstName, s.LastName
    FROM Students s
    LEFT JOIN Grades g ON s.StudentId = g.StudentId
    WHERE g.GradeId IS NULL";

using (SqlCommand cmd = new SqlCommand(noGradesQuery, conn))
using (SqlDataReader reader = cmd.ExecuteReader())
{
    while (reader.Read())
    {
        Console.WriteLine($"{reader["FirstName"]} {reader["LastName"]}");
    }
}