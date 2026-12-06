using System.Reflection;
using WoW.Two.Sdk.Beta.Be.Ai.Module.Persistence;
using WoW.Two.Sdk.Beta.Be.Testing.Architecture;

namespace Ai.Tests.Architecture.Naming;

/// <summary>Every <c>IEntity</c> type the Ai module ships ends with <c>Entity</c> (entity convention § Type name).</summary>
public sealed class EntityNamingTests : EntityNamingTestBase
{
    protected override IEnumerable<Assembly> Assemblies => [typeof(AiDbContext).Assembly];
}
