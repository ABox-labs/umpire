namespace ABox.Umpire.Architectures;

public interface IQuery<out TModel> where TModel : class
{
    TModel Run(AppModel appModel);
}
