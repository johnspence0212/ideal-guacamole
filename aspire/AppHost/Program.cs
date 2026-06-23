var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("postgres-password", "PostgresDev123!", secret: true);

var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    .WithDataVolume();

var db = postgres.AddDatabase("templatedb");

var api = builder.AddProject<Projects.Api>("api")
    .WithReference(db)
    .WaitFor(db)
    .WithEnvironment("Database__Provider", "PostgreSQL")
    .WithEnvironment(
        "Database__ConnectionString",
        ReferenceExpression.Create($"{db.Resource.ConnectionStringExpression}"))
    .WithHttpHealthCheck("/health");

// Must end with /api — see apps/web/src/lib/apiBaseUrl.ts
var apiBaseUrl = ReferenceExpression.Create($"{api.GetEndpoint("http")}/api");

var web = builder.AddViteApp("web", "../../apps/web")
    .WithReference(api)
    .WaitFor(api)
    .WithEnvironment("VITE_API_BASE_URL", apiBaseUrl)
    .WithEnvironment("VITE_API_PROXY_TARGET", api.GetEndpoint("http"))
    .WithExternalHttpEndpoints();

builder.Build().Run();
