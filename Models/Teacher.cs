using System.Collections.Generic;

public class Teacher
{
    public string Name { get; set; }
    public List<Subject> Subjects { get; set; } = new();
}
