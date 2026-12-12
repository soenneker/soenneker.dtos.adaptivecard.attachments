using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Soenneker.AdaptiveCards.Dtos;

namespace Soenneker.Dtos.AdaptiveCard.Attachments;

/// <summary>Serializes Teams attachments using generated metadata for the embedded Adaptive Card.</summary>
public sealed class AdaptiveCardAttachmentsJsonConverter : JsonConverter<AdaptiveCardAttachments>
{
    public override AdaptiveCardAttachments Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("An Adaptive Card attachment must be an object.");

        var attachment = new AdaptiveCardAttachments();
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                return attachment;
            if (reader.TokenType != JsonTokenType.PropertyName)
                throw new JsonException();

            string? property = reader.ValueTextEquals("contentType"u8) ? "contentType" :
                reader.ValueTextEquals("contentUrl"u8) ? "contentUrl" :
                reader.ValueTextEquals("content"u8) ? "content" :
                options.PropertyNameCaseInsensitive ? reader.GetString() : null;

            if (!reader.Read())
                throw new JsonException();

            if (string.Equals(property, "contentType", StringComparison.OrdinalIgnoreCase))
                attachment.ContentType = reader.GetString() ?? throw new JsonException("contentType cannot be null.");
            else if (string.Equals(property, "contentUrl", StringComparison.OrdinalIgnoreCase))
                attachment.ContentUrl = reader.GetString();
            else if (string.Equals(property, "content", StringComparison.OrdinalIgnoreCase))
                attachment.Content = JsonSerializer.Deserialize(ref reader, SchemaJsonContext.Default.AdaptiveCard);
            else
                reader.Skip();
        }

        throw new JsonException("Incomplete Adaptive Card attachment.");
    }

    public override void Write(Utf8JsonWriter writer, AdaptiveCardAttachments value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("contentType", value.ContentType);
        bool omitNulls = options.DefaultIgnoreCondition is JsonIgnoreCondition.WhenWritingNull or JsonIgnoreCondition.WhenWritingDefault;
        if (value.ContentUrl is not null || !omitNulls)
            writer.WriteString("contentUrl", value.ContentUrl);
        if (value.Content is not null || !omitNulls)
        {
            writer.WritePropertyName("content");
            JsonSerializer.Serialize(writer, value.Content, SchemaJsonContext.Default.AdaptiveCard);
        }
        writer.WriteEndObject();
    }
}
