using Amazon.Lambda.Serialization.SystemTextJson;
using Fooda.Adapters.DynamoDb;
using Fooda.Adapters.Http.Extensions;
using Fooda.Application.Identity;
using Fooda.Host.Lambda;
using Fooda.Host.Lambda.Extensions;

// Composition root: the only place that knows every adapter.
var builder = WebApplication.CreateSlimBuilder(args);
builder.AddFoodaSerilog();

// In Lambda this swaps Kestrel for the HTTP API (payload v2) event source; locally it does nothing.
builder.Services.AddAWSLambdaHosting(
    LambdaEventSource.HttpApi,
    new SourceGeneratorLambdaJsonSerializer<LambdaJsonContext>());

var dynamoDb = new DynamoDbSettings(
    TableName: builder.Configuration["TABLE_NAME"] ?? "fooda-local",
    ServiceUrl: builder.Configuration["DYNAMODB_ENDPOINT"] is { Length: > 0 } endpoint ? new Uri(endpoint) : null);
builder.Services.AddSingleton(_ => DynamoDbClientFactory.Create(dynamoDb));

builder.Services.AddFoodaHttp();

// Use cases (explicit registration – no assembly scanning under Native AOT).
builder.Services.AddScoped<GetMe>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDevelopmentUser();
}

app.MapFoodaHttp();
app.Run();

/// <summary>Entry point; public so WebApplicationFactory can host it in tests.</summary>
public partial class Program;