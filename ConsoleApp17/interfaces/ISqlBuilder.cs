namespace ConsoleApp17.interfaces;

public interface ISqlBuilder
{
    void Select(string columns);
    void From(string table);
    void Where(string condition);
    void Limit(int count);
    string GetQuery();
}
