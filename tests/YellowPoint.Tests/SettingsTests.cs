using System.Drawing;
using System.Text.Json;
using Xunit;

namespace YellowPoint.Tests;

public sealed class SettingsTests
{
    [Fact]
    public void SerializedSettingsOmitDerivedColor()
    {
        var json = JsonSerializer.Serialize(new AppSettings(), AppSettingsJsonContext.Default.AppSettings);

        Assert.DoesNotContain(nameof(AppSettings.HighlightColor), json);
    }

    [Fact]
    public void SettingsFilesContainingDerivedColorStillLoad()
    {
        const string json = """
            {"Diameter":100,"Opacity":0.3,"ColorArgb":-3786350,"HighlightColor":{"A":255,"Name":"ffc63992"}}
            """;

        var settings = JsonSerializer.Deserialize(json, AppSettingsJsonContext.Default.AppSettings)!;

        Assert.Equal(100, settings.Diameter);
        Assert.Equal(0.3, settings.Opacity);
        Assert.Equal(-3786350, settings.ColorArgb);
    }

    [Fact]
    public void SettingsFormReturnsUneditedValuesUnchanged()
    {
        using var form = new SettingsForm(new AppSettings
        {
            Diameter = 75,
            Opacity = 0.29,
            ColorArgb = Color.Magenta.ToArgb()
        });

        var updated = form.UpdatedSettings;

        Assert.Equal(75, updated.Diameter);
        Assert.Equal(0.29, updated.Opacity);
        Assert.Equal(Color.Magenta.ToArgb(), updated.ColorArgb);
    }
}
