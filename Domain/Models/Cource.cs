namespace Domain.Models;

public class Cource
{
    public int Id{get;set;}
    public string Title {get;set;}=string.Empty;
    public string Description {get;set;}="";
    public decimal Fee {get;set;}
    public bool HasDiscount {get;set;}

    public Cource()
    {}
    public Cource(int id, string title,  string description, decimal fee, bool hasDiscount)
    {
        Id=id;
        Title=title;
        Description=description;
        Fee=fee;
        HasDiscount=hasDiscount;
    }
}
