namespace ABox.Umpire.Architectures.Models;

public interface IQuery<out TModel> where TModel : class, IModel
{
    TModel Run();
}
