using System.Collections.Generic;
using System.Linq;

public static class MemoryRepository
{
    public static List<Group> Groups { get; } = new();
    public static List<Teacher> Teachers { get; } = new();
    public static List<Subject> Subjects { get; } = new();

    static MemoryRepository()
    {
        var t1 = new Teacher { Name = "Иванов И.И." };
        var t2 = new Teacher { Name = "Петров П.П." };

        var s1 = new Subject { Name = "Математика", Teacher = t1 };
        var s2 = new Subject { Name = "Физика", Teacher = t1 };
        var s3 = new Subject { Name = "Информатика", Teacher = t2 };

        t1.Subjects.AddRange(new[] { s1, s2 });
        t2.Subjects.Add(s3);

        Subjects.AddRange(new[] { s1, s2, s3 });
        Teachers.AddRange(new[] { t1, t2 });

        var g1 = new Group { Name = "Группа A" };
        var g2 = new Group { Name = "Группа B" };

        g1.Subjects.AddRange(new[] { s1, s3 });
        g2.Subjects.AddRange(new[] { s2, s3 });

        Groups.AddRange(new[] { g1, g2 });
    }

    public static List<Subject> GetSubjectsByTeacherAndGroup(Teacher teacher, Group group) =>
        group.Subjects.Where(s => s.Teacher == teacher).ToList();

    public static List<Teacher> GetTeachersBySubjectAndGroup(Subject subject, Group group) =>
        group.Subjects.Where(s => s.Name == subject.Name).Select(s => s.Teacher).Distinct().ToList();

    public static List<Group> GetGroupsByTeacher(Teacher teacher) =>
        Groups.Where(g => g.Subjects.Any(s => s.Teacher == teacher)).ToList();
}
