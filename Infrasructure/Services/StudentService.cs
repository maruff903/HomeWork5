using Domain.Models;

namespace Infrasructure.Services;

public class StudentService
{
    public List<Student> _students=new List<Student>();
    public List<Student> GetStudents()
    {
        return _students;
    }
    public void CreateStudent(Student student)
    {
        _students.Add(student);
    }

    public void AddStudent(Student student)
    {
        _students.Add(student);
    }
    public void UpdateStudent(Student student)
    {
        foreach (var item in _students)
        {
            if (item.Id == student.Id)
            {
                item.Firstname=student.Firstname;
                item.Lastname=student.Lastname;
                item.BirthDate=student.BirthDate;
                item.Address=student.Address;
            }
        }
    }
     public void DeleteStudent(int id)
    {
        foreach (var item in _students)
        {
            if (item.Id == id)
            {
                _students.Remove(item);
                break;
            }
        }
    }
}
