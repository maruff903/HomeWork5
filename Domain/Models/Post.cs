namespace Domain.Models;

public class Post
{
    public int Id{get;set;}
    public string Title {get;set;}="";
    public string Description {get;set;}="";
    public int VoleAmount {get;set;}
    public DateTime CreatedAl {get;set;}
    public Post()
    {}
    public Post(int id, string title,  string description, int voleAmount, DateTime createdAl)
    {
        Id=id;
        Title=title;
        Description=description;
        VoleAmount=voleAmount;
        CreatedAl=createdAl;
    }
}
