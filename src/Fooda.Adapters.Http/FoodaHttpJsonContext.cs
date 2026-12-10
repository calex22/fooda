using System.Text.Json;
using System.Text.Json.Serialization;
using Fooda.Adapters.Http.Health;
using Fooda.Adapters.Http.Identity;

namespace Fooda.Adapters.Http;

/// <summary>Source-generated JSON for every HTTP DTO (Native AOT: no reflection serialization).</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(HealthResponse))]
[JsonSerializable(typeof(MeResponse))]
internal sealed partial class FoodaHttpJsonContext : JsonSerializerContext;