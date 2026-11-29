using Wolverine;
using Amiasea.Tannin.Endpoint.Core;
using Amiasea.Tannin.Contract.Common.Configuration;
using Amiasea.Tannin.Host.Api.GraphQL;

var builder = WebApplication.CreateBuilder(args);

var capabilities = builder.Configuration
    .GetSection("Capabilities")
    .Get<CapabilityOptions>() ?? new();

if (capabilities.Core)
    builder.Services.AddCoreEndpoints(builder.Configuration);

builder.Host.UseWolverine();

builder.Services.AddSingleton<GraphQLSchemaExporter>();

var app = builder.Build();

if (args.Length > 0 && args[0] == "schema-export")
{
    var outputDirectory = args.Length > 1
        ? args[1]
        : Path.Combine(AppContext.BaseDirectory, "Schemas");

    var exporter = app.Services.GetRequiredService<GraphQLSchemaExporter>();

    await exporter.ExportAsync(outputDirectory);

    return;
}

if (capabilities.Core)
    app.MapCoreEndpoints();

await app.RunWithGraphQLCommandsAsync(args);