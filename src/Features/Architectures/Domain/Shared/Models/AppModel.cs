using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures.Models;

internal sealed class AppModel(Solution solution, IEnumerable<IModelSource> sources)
{
    private readonly Dictionary<Type, IModelSource> models = sources.ToDictionary(source => source.Type);

    public Solution Solution => solution;

    public TModel Get<TModel>() where TModel : class, IModel
    {
        return models.TryGetValue(typeof(TModel), out IModelSource? model)
            ? ((Model<TModel>)model).Value
            : throw new InvalidOperationException($"No query fills the model '{typeof(TModel).Name}'. Add a class that implements 'IQuery<{typeof(TModel).Name}>'.");
    }
}
