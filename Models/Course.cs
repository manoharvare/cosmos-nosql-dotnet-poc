public class Course
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? Title { get; set; }
    public string? Category { get; set; }
    public int Credits { get; set; }
}
