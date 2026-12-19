namespace CoffeeShope.Mvc.ViewModels;

public class ArrayListDemoSection
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Lines { get; set; } = new();
}

public class ArrayListDemoViewModel
{
    public string Intro { get; set; } = string.Empty;
    public List<ArrayListDemoSection> Sections { get; set; } = new();
}
