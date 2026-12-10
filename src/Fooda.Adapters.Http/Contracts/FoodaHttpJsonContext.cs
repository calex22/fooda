using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fooda.Adapters.Http.Contracts;

/// <summary>Source-generated JSON for every HTTP DTO (Native AOT: no reflection serialization).</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(HealthResponse))]
[JsonSerializable(typeof(MeResponse))]
internal sealed partial class FoodaHttpJsonContext : JsonSerializerContext;