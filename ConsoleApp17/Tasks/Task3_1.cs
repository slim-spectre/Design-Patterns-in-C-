using ConsoleApp17.classes;
using ConsoleApp17.interfaces;

namespace ConsoleApp14.Tasks;

public class Task3_1
{
    public static void Run()
    {
        ISqlBuilder builder = new SqlBuilder();
        QueryDirector director = new QueryDirector(builder);

        director.MakeSimpleUserQuery();
        Console.WriteLine(builder.GetQuery());

        director.MakeComplexReportQuery();
        Console.WriteLine(builder.GetQuery());


    }
}