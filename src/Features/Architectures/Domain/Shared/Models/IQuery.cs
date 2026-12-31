namespace ABox.Umpire.Architectures.Models;

public interface IQuery<out TModel> where TModel : class
{
    TModel Run();
}
