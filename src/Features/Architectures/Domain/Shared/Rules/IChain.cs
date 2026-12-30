namespace ABox.Umpire.Architectures.Rules;

public interface IChain<TStep, TValue> where TStep : IChain<TStep, TValue>
{
    internal Action<Operation, TValue> Append
    {
        get;
    }
}
