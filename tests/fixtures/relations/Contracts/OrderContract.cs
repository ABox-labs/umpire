namespace Relations.Contracts;

public sealed record OrderContract(int Id)
{
    public sealed record Line(int Amount);
}
