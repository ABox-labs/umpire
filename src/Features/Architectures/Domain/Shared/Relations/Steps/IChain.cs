using ABox.Umpire.Architectures.Rules;

namespace ABox.Umpire.Architectures.Relations.Steps;

public interface IChain<TStep, TValue> where TStep : IChain<TStep, TValue>
{
    internal Action<Operation, TValue> Append
    {
        get;
    }
}
