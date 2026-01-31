namespace ConsoleApp17.classes;

public class HtmlDialog : Dialog
{
    public override IButton CreateButton() => new HtmlButton();
}