using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;

namespace ABox.Umpire.Architectures;

public sealed class AppModel(Solution solution)
{
    private readonly ConcurrentDictionary<object, object> models = new();

    public Solution Solution { get; } = solution;

    public TModel Get<TModel>(IQuery<TModel> query) where TModel : class
    {
        return (TModel)models.GetOrAdd(query, _ => query.Run(this));
    }
}
