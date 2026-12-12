using Soenneker.Tests.HostedUnit;

namespace Soenneker.Dtos.AdaptiveCard.Attachments.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class AdaptiveCardAttachmentsTests : HostedUnitTest
{
    public AdaptiveCardAttachmentsTests(Host host) : base(host)
    {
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
