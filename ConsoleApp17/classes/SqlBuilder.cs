using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class SqlBuilder : ISqlBuilder
{
    private string select;
    private string from;
    private string where;
    private string limit;

    public void Select(string columns) => select = $"SELECT {columns}";
    public void From(string table) => from = $"FROM {table}";
    public void Where(string condition) => where = $"WHERE {condition}";
    public void Limit(int count) => limit = $"LIMIT {count}";

    public string GetQuery()
    {
        return $"{select} {from} {where} {limit}".Trim();
    }
}
