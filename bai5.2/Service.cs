namespace Bai5_2;
public sealed record Service(string Id, string Name, string Category, decimal Price)
{
    public override string ToString() => $"{Name} - {Price:N0} đ";
}
