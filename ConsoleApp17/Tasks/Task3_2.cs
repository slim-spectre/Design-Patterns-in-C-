using ConsoleApp17.classes;

namespace ConsoleApp14.Tasks;

public class Task3_2
{
    public static void Run()
    {
        const string os = "Windows"; 
        Dialog dialog;

        if (os == "Windows")
            dialog = new WindowsDialog();
        else
            dialog = new HtmlDialog();

        dialog.RenderWindow(); 
    }
}