using Microsoft.EntityFrameworkCore;
using WoW.Two.Sdk.Beta.Be.Ai.Module.Persistence;
using WoW.Two.Sdk.Beta.Be.Testing.Data.Architecture;

namespace Ai.Tests.Architecture.Naming;

/// <summary>Every entity <see cref="AiDbContext"/> maps ends with <c>Entity</c>; the model builds without connecting.</summary>
public sealed class MappedEntityNamingTests : MappedEntityNamingTestBase
{
    protected override DbContext CreateContext() =>
        new AiDbContext(
            new DbContextOptionsBuilder<AiDbContext>()
                .UseNpgsql("Host=127.0.0.1;Port=1;Database=unused;Timeout=1")
                .Options);
}
