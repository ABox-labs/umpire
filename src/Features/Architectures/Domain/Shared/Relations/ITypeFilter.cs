namespace ABox.Umpire.Architectures.Relations;

internal interface ITypeFilter
{
    bool Matches(TypeContext context);
}
