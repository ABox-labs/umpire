using Umpire.App.Features.Validation.Domain.Shared;
using Umpire.App.Plugins.Messages;

namespace Umpire.App.Features.Validation.Slices.Validate;

public sealed record ValidateCommand(string Project): Command<Report>;
