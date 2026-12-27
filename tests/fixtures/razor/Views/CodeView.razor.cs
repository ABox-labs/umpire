using Razor.Domain;

namespace Razor.Views;

public partial class CodeView
{
    private string Text => new Order("Tea").Text;
}
