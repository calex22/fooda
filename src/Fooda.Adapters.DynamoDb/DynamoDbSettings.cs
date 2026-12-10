namespace Fooda.Adapters.DynamoDb;

/// <param name="TableName">Single-table name, e.g. <c>fooda-staging</c>.</param>
/// <param name="ServiceUrl">Override endpoint (DynamoDB Local); null in AWS.</param>
public sealed record DynamoDbSettings(string TableName, Uri? ServiceUrl = null);