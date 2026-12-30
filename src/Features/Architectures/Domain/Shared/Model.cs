namespace ABox.Umpire.Architectures;

public sealed class Model<TModel>(IQuery<TModel> query) where TModel : class
{
    private readonly Lazy<TModel> value = new(query.Run);

    public TModel Value => value.Value;
}
