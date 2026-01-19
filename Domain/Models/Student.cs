namespace Domain.Models;

public class Student
{
    public int Id { get; set; }
    public string Firstname { get; set; } = "";
    public string Lastname { get; set; } = "";
    public int BirthDate { get; set; }
    public string Address { get; set; } = string.Empty;

    public Student()
    { }
    public Student(int id, string firstname, string lastname, int birthDate, string address)
    {
        Id = id;
        Firstname = firstname;
        Lastname = lastname;
        BirthDate = birthDate;
        Address = address;
    }
}
