using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class QueryDirector
{
    private readonly ISqlBuilder builder;

    public QueryDirector(ISqlBuilder builder)
    {
        this.builder = builder;
    }

    public void MakeSimpleUserQuery()
    {
        builder.Select("*");
        builder.From("Users");
        builder.Where("IsActive = 1");
        builder.Limit(10);
    }

    public void MakeComplexReportQuery()
    {
        builder.Select("Id, Name, SUM(Sales) as TotalSales");
        builder.From("Orders");
        builder.Where("OrderDate >= '2026-01-01'");
        builder.Limit(100);
    }
}
