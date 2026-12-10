using System.Text.Json.Serialization;
using Amazon.Lambda.APIGatewayEvents;

namespace Fooda.Host.Lambda;

/// <summary>Source-generated serializer for the Lambda event envelope (Native AOT).</summary>
[JsonSerializable(typeof(APIGatewayHttpApiV2ProxyRequest))]
[JsonSerializable(typeof(APIGatewayHttpApiV2ProxyResponse))]
internal sealed partial class LambdaJsonContext : JsonSerializerContext;