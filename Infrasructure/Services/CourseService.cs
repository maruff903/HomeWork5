using Domain.Models;

namespace Infrasructure.Services;

public class CourseService
{
    public List<Cource> _courses = new List<Cource>();
    public List<Cource> GetCourse()
    {
        return _courses;
    }
    public void CreateCourse(Cource course)
    {
        _courses.Add(course);
    }

    public void AddCourse(Cource course)
    {
        _courses.Add(course);
    }
    public void UpdateCourse(Cource course)
    {
        foreach (var item in _courses)
        {
            if (item.Id == course.Id)
            {
                item.Title = course.Title;
                item.Description = course.Description;
                item.Fee = course.Fee;
                item.HasDiscount = course.HasDiscount;
            }
        }
    }
    public void DeleteCourse(int id)
    {
        foreach (var item in _courses)
        {
            if (item.Id == id)
            {
                _courses.Remove(item);
                break;
            }
        }
    }
}
