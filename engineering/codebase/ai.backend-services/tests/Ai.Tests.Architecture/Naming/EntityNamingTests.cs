using System.Reflection;
using WoD.Sdk.Beta.Be.Ai.Module.Persistence;
using WoD.Sdk.Beta.Be.Testing.Architecture;

namespace Ai.Tests.Architecture.Naming;

/// <summary>Every <c>IEntity</c> type the Ai module ships ends with <c>Entity</c> (entity convention § Type name).</summary>
public sealed class EntityNamingTests : EntityNamingTestBase
{
    protected override IEnumerable<Assembly> Assemblies => [typeof(AiDbContext).Assembly];
}
