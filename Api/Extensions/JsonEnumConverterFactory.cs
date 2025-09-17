using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mcp.Extensions;

public class JsonEnumConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    { 
        // Apply only to enum types
        return typeToConvert.IsEnum;
    }
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converterType = typeof(JsonStringEnumConverter<>).MakeGenericType(typeToConvert);
        var converterInstance = Activator.CreateInstance(converterType);
        if (converterInstance == null)
        {
            throw new InvalidOperationException($"Could not create an instance of {converterType}.");
        }
        return (JsonConverter)converterInstance;
    }
}