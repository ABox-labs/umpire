namespace ABox.Umpire.Architectures.Models;

public sealed class Model<TModel>(IQuery<TModel> query) where TModel : class
{
    private readonly Lazy<TModel> value = new(query.Run);

    public TModel Value => value.Value;
}
