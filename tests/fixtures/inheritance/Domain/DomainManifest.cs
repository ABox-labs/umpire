using Inheritance.Infra;
using Inheritance.Host;

namespace Inheritance.Domain;

public sealed record DomainManifest(Reader Reader, Startup Startup): IManifest;
