using ABox.Umpire.Architectures.Models;
using ABox.Umpire.Architectures.Relations;
using ABox.Umpire.Architectures.Rules;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shapes.Definition;

public sealed record Call(IMethodSymbol Method, IMethodSymbol First, Location Location)
{
    public ITypeSymbol Target => TargetOf(Method);

    public ITypeSymbol Start => TargetOf(First);

    private static ITypeSymbol TargetOf(IMethodSymbol method)
    {
        return method.ReducedFrom?.Parameters[0].Type ?? method.ContainingType;
    }
}

public sealed record Calls(ILookup<INamedTypeSymbol, Call> ByOwner): IModel;

public sealed class CallsQuery(Solution solution, Model<AppTypes> appTypes): IQuery<Calls>
{
    public Calls Run()
    {
        return new Calls(appTypes.Value.All
            .SelectMany(type => Read(type.Symbol).Select(call => new { type.Symbol, Call = call }))
            .ToLookup(call => call.Symbol, call => call.Call, (IEqualityComparer<INamedTypeSymbol>)SymbolEqualityComparer.Default));
    }

    private static ExpressionSyntax First(ExpressionSyntax node)
    {
        return node is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: InvocationExpressionSyntax inner } } ? First(inner) : node;
    }

    private IEnumerable<Call> Read(INamedTypeSymbol type)
    {
        foreach(SyntaxReference reference in type.DeclaringSyntaxReferences)
        {
            Compilation? compilation = solution.Projects.Select(project => project.TryGetCompilation(out Compilation? found) ? found : null).FirstOrDefault(found => found?.ContainsSyntaxTree(reference.SyntaxTree) == true);
            SemanticModel? model = compilation?.GetSemanticModel(reference.SyntaxTree);
            foreach(ExpressionSyntax node in reference.GetSyntax().DescendantNodes(node => node is not AnonymousFunctionExpressionSyntax).OfType<ExpressionSyntax>().Where(node => node is InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax))
            {
                if(model?.GetSymbolInfo(node).Symbol is IMethodSymbol method)
                {
                    yield return new Call(method, model.GetSymbolInfo(First(node)).Symbol as IMethodSymbol ?? method, node.GetLocation());
                }
            }
        }
    }
}

public sealed record DeclaresOnlyEvaluator(string[] Names): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor descriptor = new("SHAPE001", "Extra member", "'{0}' declares '{1}', and it can declare only {2}. Fix: remove '{1}'.", "Rules", DiagnosticSeverity.Error, true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        return context.NamedTypeSymbol.GetMembers()
            .Where(member => !member.IsImplicitlyDeclared && member is not IMethodSymbol { AssociatedSymbol: not null } && !Names.Contains(member.Name))
            .Select(member => Diagnostic.Create(descriptor, member.Locations[0], context.Name, member.Name, string.Join(", ", Names)));
    }
}

public sealed record CallsOnlyEvaluator(Type[] Types): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor descriptor = new("SHAPE002", "Call outside the list", "'{0}' calls '{1}', and it can call only {2}. Fix: remove the call.", "Rules", DiagnosticSeverity.Error, true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        return context.Get<Calls>().ByOwner[context.NamedTypeSymbol]
            .Where(call => !Types.Any(type => IsOn(call.Start, type)))
            .Select(call => Diagnostic.Create(descriptor, call.Location, context.Name, $"{call.Method.ContainingType.Name}.{call.Method.Name}", string.Join(", ", Types.Select(type => type.Name))));
    }

    private static bool IsOn(ITypeSymbol target, Type type)
    {
        for(Type? current = type; current is not null && current != typeof(object); current = current.BaseType)
        {
            if(target is INamedTypeSymbol named && named.ToDisplayString() == current.FullName) { return true; }
        }
        return false;
    }
}

public sealed record PrefersEvaluator(Type Type, string Wanted, string Avoided): Evaluator<TypeContext>
{
    private static readonly DiagnosticDescriptor descriptor = new("SHAPE003", "Second choice", "'{0}' calls '{1}'. Fix: use '{2}', or say why '{1}' is necessary.", "Rules", DiagnosticSeverity.Warning, true);

    protected override IEnumerable<Diagnostic> Check(TypeContext context)
    {
        return context.Get<Calls>().ByOwner[context.NamedTypeSymbol]
            .Where(call => call.Method.Name == Avoided && call.Target.ToDisplayString() == Type.FullName)
            .Select(call => Diagnostic.Create(descriptor, call.Location, context.Name, Avoided, Wanted));
    }
}
