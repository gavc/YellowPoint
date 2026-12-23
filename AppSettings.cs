using System.Text.Json.Serialization;

namespace YellowPoint;

public sealed class AppSettings
{
    public const int MinDiameter = 10;
    public const int MaxDiameter = 200;
    public const double MinOpacity = 0.1;
    public const double MaxOpacity = 1.0;

    public int Diameter { get; set; } = 40;
    public double Opacity { get; set; } = 0.5;
    public int ColorArgb { get; set; } = Color.Gold.ToArgb();

    [JsonIgnore]
    public Color HighlightColor => Color.FromArgb(ColorArgb);
}
