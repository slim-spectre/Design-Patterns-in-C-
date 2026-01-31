namespace ConsoleApp17.classes;

public class ProjectDetails
{
    private string _projectName;
    private int _durationInMonths;

    public string ProjectName
    {
        get => _projectName;

        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Project name cannot be empty.");
            _projectName = value;
            
        }
    }

    public int DurationInMonths
    {
        get => _durationInMonths;

        set
        {
            if(value < 0)
                throw new ArgumentException("Duration in months cannot be negative.");
            _durationInMonths = value;
        }
    }

    public ProjectDetails Clone()
    {
        return new ProjectDetails()
        {
            ProjectName = this.ProjectName,
            DurationInMonths = this.DurationInMonths,
        };
    }
}