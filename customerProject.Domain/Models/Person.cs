namespace customerProject.Domain.Models;

public abstract class Person
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Document { get; set; }
    public string Email { get; set; }

}