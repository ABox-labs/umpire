using System.ComponentModel;
using ABox.Messages.Contracts;

namespace ABox.Umpire.Validation.Validate;

[Description("Checks the app in the folder with the architecture of its .umpireconfig.")]
public sealed record ValidateCommand([property: Description("The folder of the app. Without it: the current folder.")] string Folder = "."): ICommand<Report>
{
    public static Effect Effect => Effect.Read;
}
