using System;
using System.Text;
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

            string? property = GetPropertyName(ref reader, options.PropertyNameCaseInsensitive);
            if (!reader.Read())
                throw new JsonException();

            if (property == "contentType")
                attachment.ContentType = reader.TokenType == JsonTokenType.String && reader.ValueTextEquals("application/vnd.microsoft.card.adaptive"u8)
                    ? AdaptiveCardAttachments.DefaultContentType
                    : reader.GetString() ?? throw new JsonException("contentType cannot be null.");
            else if (property == "contentUrl")
                attachment.ContentUrl = reader.GetString();
            else if (property == "content")
                attachment.Content = JsonSerializer.Deserialize(ref reader, SchemaJsonContext.Default.AdaptiveCard);
            else
                reader.Skip();
        }

        throw new JsonException("Incomplete Adaptive Card attachment.");
    }

    private static string? GetPropertyName(ref Utf8JsonReader reader, bool ignoreCase)
    {
        if (ignoreCase && !reader.HasValueSequence && !reader.ValueIsEscaped)
        {
            ReadOnlySpan<byte> name = reader.ValueSpan;
            if (Ascii.EqualsIgnoreCase(name, "contentType"u8))
                return "contentType";
            if (Ascii.EqualsIgnoreCase(name, "contentUrl"u8))
                return "contentUrl";
            if (Ascii.EqualsIgnoreCase(name, "content"u8))
                return "content";
            if (Ascii.IsValid(name))
                return null;
        }

        if (!ignoreCase)
            return reader.ValueTextEquals("contentType"u8) ? "contentType" :
                reader.ValueTextEquals("contentUrl"u8) ? "contentUrl" :
                reader.ValueTextEquals("content"u8) ? "content" : null;

        // Even fully escaped, the longest known name fits in 11 six-byte escapes.
        const int maxLength = 11 * 6;
        long length = reader.HasValueSequence ? reader.ValueSequence.Length : reader.ValueSpan.Length;
        Span<char> buffer = stackalloc char[maxLength];
        ReadOnlySpan<char> property = length <= maxLength
            ? buffer[..reader.CopyString(buffer)]
            : reader.GetString().AsSpan();

        if (property.Equals("contentType", StringComparison.OrdinalIgnoreCase))
            return "contentType";
        if (property.Equals("contentUrl", StringComparison.OrdinalIgnoreCase))
            return "contentUrl";
        return property.Equals("content", StringComparison.OrdinalIgnoreCase) ? "content" : null;
    }

    public override void Write(Utf8JsonWriter writer, AdaptiveCardAttachments value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("contentType"u8, value.ContentType);
        bool omitNulls = options.DefaultIgnoreCondition is JsonIgnoreCondition.WhenWritingNull or JsonIgnoreCondition.WhenWritingDefault;
        if (value.ContentUrl is not null || !omitNulls)
            writer.WriteString("contentUrl"u8, value.ContentUrl);
        if (value.Content is not null || !omitNulls)
        {
            writer.WritePropertyName("content"u8);
            JsonSerializer.Serialize(writer, value.Content, SchemaJsonContext.Default.AdaptiveCard);
        }
        writer.WriteEndObject();
    }
}
