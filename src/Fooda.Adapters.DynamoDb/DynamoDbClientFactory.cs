using Amazon.DynamoDBv2;

namespace Fooda.Adapters.DynamoDb;

/// <summary>Creates the low-level client (AOT-safe; the object persistence model is not used).</summary>
public static class DynamoDbClientFactory
{
    public static IAmazonDynamoDB Create(DynamoDbSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (settings.ServiceUrl is null)
        {
            return new AmazonDynamoDBClient();
        }

        // DynamoDB Local accepts any credentials.
        return new AmazonDynamoDBClient(
            new Amazon.Runtime.BasicAWSCredentials("local", "local"),
            new AmazonDynamoDBConfig { ServiceURL = settings.ServiceUrl.ToString() });
    }
}