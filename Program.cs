using HotChocolate.Execution;
using HotChocolate.Types;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine($"ProcessArchitecture={System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Framework={System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");

var services = new ServiceCollection();
var framework = new DemoGraphQlFramework();

framework.AddSchema(services, "api-a");
framework.AddSchema(services, "api-b");

await using var provider = services.BuildServiceProvider();
var executorProvider = provider.GetRequiredService<IRequestExecutorProvider>();

Console.WriteLine("Building api-a through IRequestExecutorProvider");
await executorProvider.GetExecutorAsync("api-a");

Console.WriteLine("Building api-b through IRequestExecutorProvider");
await executorProvider.GetExecutorAsync("api-b");

Console.WriteLine("Both schemas built.");

internal sealed class DemoGraphQlFramework
{
    private readonly ObjectTypeExtension _queryExtension = new(d =>
    {
        d.Name(OperationTypeNames.Query);
        d.Field("customers")
            .Resolve(GetCustomers())
            .UseProjection()
            .UseFiltering()
            .UseSorting();
    });

    public void AddSchema(IServiceCollection services, string schemaName)
    {
        services
            .AddGraphQLServer(schemaName)
            .AddQueryType(d => d.Name(OperationTypeNames.Query))
            .AddProjections()
            .AddFiltering()
            .AddSorting()
            .AddTypeExtension(_queryExtension);
    }

    private static IQueryable<CustomerDto> GetCustomers() =>
        new[]
        {
            new CustomerDto
            {
                Id = 1,
                Code = "C-001",
                Provider = new ProviderDto { Id = 10, Name = "Provider" }
            }
        }.AsQueryable();
}

public sealed class CustomerDto
{
    public required long Id { get; init; }
    public required string Code { get; init; }
    public required ProviderDto Provider { get; init; }
}

public sealed class ProviderDto
{
    public required long Id { get; init; }
    public required string Name { get; init; }
}
