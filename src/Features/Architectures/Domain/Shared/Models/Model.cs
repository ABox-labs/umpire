namespace ABox.Umpire.Architectures.Models;

public sealed class Model<TModel>(IQuery<TModel> query): IModelSource where TModel : class, IModel
{
    private readonly Lazy<TModel> value = new(query.Run);

    public TModel Value => value.Value;

    Type IModelSource.Type => typeof(TModel);
}
