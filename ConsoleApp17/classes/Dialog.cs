namespace ConsoleApp17.classes;

public abstract class Dialog
{
    public abstract IButton CreateButton();

    public void RenderWindow()
    {
        var button = CreateButton();
        button.Render();
    }


}