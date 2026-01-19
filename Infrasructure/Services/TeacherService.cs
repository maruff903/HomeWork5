using Domain.Models;

namespace Infrasructure.Services;

public class TeacherService
{
    List<Teacher> _teachers = new List<Teacher>();
    public List<Teacher> GetTeacher()
    {
        return _teachers;
    }
    public void AddTeacher(Teacher teacher)
    {
        _teachers.Add(teacher);
    }
    public void UpdateTeacher(Teacher teacher)
    {
        foreach (var item in _teachers)
        {
            if (item.Id == teacher.Id)
            {
                item.Firstname = teacher.Firstname;
                item.Lastname = teacher.Lastname;
                item.Position = teacher.Position;
                item.ExperienceAmount = teacher.ExperienceAmount;
            }
        }
    }
    public void DeleteTeacher(int id)
    {
        foreach (var item in _teachers)
        {
            if (item.Id == id)
            {
                _teachers.Remove(item);
                break;
            }
        }
    }
}
