namespace Generics.Kernel;

public abstract record LabelCommand<TLabel, TResponse>: ICommand<TResponse>;
