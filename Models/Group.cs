using System.Collections.Generic;

public class Group
{
    public string Name { get; set; }
    public List<Subject> Subjects { get; set; } = new();
}
