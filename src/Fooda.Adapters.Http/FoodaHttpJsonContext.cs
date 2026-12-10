using System.Text.Json;
using System.Text.Json.Serialization;
using Fooda.Adapters.Http.Health;

namespace Fooda.Adapters.Http;

/// <summary>Source-generated JSON for every HTTP DTO (Native AOT: no reflection serialization).</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(HealthResponse))]
internal sealed partial class FoodaHttpJsonContext : JsonSerializerContext;