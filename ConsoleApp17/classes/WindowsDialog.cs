namespace ConsoleApp17.classes;

public class WindowsDialog : Dialog
{
    public override IButton CreateButton() => new WindowsButton();
}