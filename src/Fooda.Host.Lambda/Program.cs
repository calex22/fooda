using Amazon.Lambda.Serialization.SystemTextJson;
using Fooda.Adapters.DynamoDb;
using Fooda.Adapters.Http;
using Fooda.Host.Lambda;

// Composition root: the only place that knows every adapter.
var builder = WebApplication.CreateSlimBuilder(args);

// In Lambda this swaps Kestrel for the HTTP API (payload v2) event source; locally it does nothing.
builder.Services.AddAWSLambdaHosting(
    LambdaEventSource.HttpApi,
    new SourceGeneratorLambdaJsonSerializer<LambdaJsonContext>());

var dynamoDb = new DynamoDbSettings(
    TableName: builder.Configuration["TABLE_NAME"] ?? "fooda-local",
    ServiceUrl: builder.Configuration["DYNAMODB_ENDPOINT"] is { Length: > 0 } endpoint ? new Uri(endpoint) : null);
builder.Services.AddSingleton(_ => DynamoDbClientFactory.Create(dynamoDb));

builder.Services.AddFoodaHttp();

var app = builder.Build();
app.MapFoodaHttp();
app.Run();

/// <summary>Entry point; public so WebApplicationFactory can host it in tests.</summary>
public partial class Program;