public class Student
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? Name { get; set; }
    public int Age { get; set; }
    public string? Department { get; set; }
}
