using HotChocolate.Execution;
using HotChocolate.Execution.Configuration;
using Microsoft.Extensions.Options;

namespace Amiasea.Tannin.Host.Api.GraphQL;

public sealed class GraphQLSchemaExporter(
    IServiceProvider services)
{
    public async Task ExportAsync(string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);

        var schemaNames = services
            .GetServices<IConfigureOptions<RequestExecutorSetup>>()
            .OfType<ConfigureNamedOptions<RequestExecutorSetup>>()
            .Select(options => options.Name)
            .Where(name => !string.IsNullOrEmpty(name))
            .Distinct(StringComparer.Ordinal);

        var provider = services.GetRequiredService<IRequestExecutorProvider>();

        foreach (var schemaName in schemaNames)
        {
            var executor = await provider.GetExecutorAsync(schemaName!);

            var outputPath = Path.Combine(
                outputDirectory,
                $"{schemaName}.graphql");

            await File.WriteAllTextAsync(
                outputPath,
                executor.Schema.ToString());
        }
    }
}