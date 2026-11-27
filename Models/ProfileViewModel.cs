namespace MyMvcApp.Models;

public class ProfileViewModel
{
    public string FullName { get; set; } = "";
    public string Course { get; set; } = "";
    public string Section { get; set; } = "";
    public string Bio {get; set;} = "";
    public List<PortfolioItem> Portfolio { get; set; } = new();
}

public class PortfolioItem
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string? Url { get; set; }
    public List<string> Tags { get; set; } = new();
}