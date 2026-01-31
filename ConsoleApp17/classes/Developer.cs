namespace ConsoleApp17.classes;

public class Developer
{
    private string _name;
    public string Name
    {
        get => _name;

        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty");
            _name = value;
        }
    }
    
    public ProjectDetails ProjectDetails { get; set; }

    public Developer Clone()
    {
        return new Developer
        {
            Name = this.Name,
            ProjectDetails = this.ProjectDetails.Clone()
        };
    }
}