using System.ComponentModel;
using ABox.Messages.Messages;

namespace ABox.Umpire.Validation.Validate;

[Description("Checks the app in the folder with the architecture of its .umpireconfig.")]
public sealed record ValidateCommand([property: Description("The folder of the app. Without it: the current folder.")] string Folder = "."): Command<Report>
{
    public override string Key => "validate";

    public override Effect Effect => Effect.Read;
}
