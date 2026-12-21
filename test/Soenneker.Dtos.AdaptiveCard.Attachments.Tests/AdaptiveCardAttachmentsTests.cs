using Soenneker.Tests.HostedUnit;

namespace Soenneker.Dtos.AdaptiveCard.Attachments.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class AdaptiveCardAttachmentsTests : HostedUnitTest
{
    public AdaptiveCardAttachmentsTests(Host host) : base(host)
    {
    }

    [Test]
    public void ReadsFullyEscapedPropertyAfterLongUnknownName()
    {
        const string json = """{"\u0041abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefghij":{},"\u0043\u004f\u004e\u0054\u0045\u004e\u0054\u0054\u0059\u0050\u0045":"custom"}""";
        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var attachment = System.Text.Json.JsonSerializer.Deserialize<AdaptiveCardAttachments>(json, options)!;
        if (attachment.ContentType != "custom")
            throw new System.InvalidOperationException("Fully escaped content type was ignored.");
    }

    [Test]
    public void PreservesCaseSensitivityAndEscapedContentType()
    {
        const string json = """{"contentType":"application\u002fvnd.microsoft.card.adaptive","ContentType":"other","ContentUrl":"ignored"}""";
        var attachment = System.Text.Json.JsonSerializer.Deserialize<AdaptiveCardAttachments>(json)!;
        if (attachment.ContentType != "application/vnd.microsoft.card.adaptive" || attachment.ContentUrl != null)
            throw new System.InvalidOperationException("Incorrect case-sensitive attachment.");
    }

    [Test]
    public void PreservesCustomContentTypeAndSkipsUnknownNames()
    {
        const string json = """{"\u00e9":[{}],"CONTENTTYPE":"custom","CONTENTURL":"next","CONTENT":null}""";
        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var attachment = System.Text.Json.JsonSerializer.Deserialize<AdaptiveCardAttachments>(json, options)!;
        if (attachment.ContentType != "custom" || attachment.ContentUrl != "next" || attachment.Content != null)
            throw new System.InvalidOperationException("Incorrect case-insensitive attachment.");
    }

    [Test]
    public void ReadsNestedUnknownPropertiesAndMixedCaseNames()
    {
        const string json = """[{"other":{"ignored":[1,2]},"ContentType":"example","contentUrl":null},{"content\u0055rl":"next"}]""";
        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var values = System.Text.Json.JsonSerializer.Deserialize<AdaptiveCardAttachments[]>(json, options)!;
        if (values.Length != 2 || values[0].ContentType != "example" || values[0].ContentUrl != null || values[1].ContentUrl != "next")
            throw new System.InvalidOperationException("Incorrect property or reader position.");
    }

    [Test]
    public void NonStringContentTypeIsAJsonError()
    {
        Assert.Throws<System.Text.Json.JsonException>(() =>
            System.Text.Json.JsonSerializer.Deserialize<AdaptiveCardAttachments>("""{"contentType":3}"""));
    }
}
