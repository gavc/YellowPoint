using System.Diagnostics;

namespace YellowPoint;

public sealed class SettingsForm : Form
{
    private const string RepositoryUrl = "https://github.com/gavc/YellowPoint";

    private readonly NumericUpDown _diameterInput;
    private readonly NumericUpDown _opacityInput;
    private readonly Button _colorButton;
    private readonly Label _colorNameLabel;

    public SettingsForm(AppSettings current)
    {
        SuspendLayout();

        // ProductVersion carries a "+<commit>" suffix that is noise in a title bar.
        Text = $"YellowPoint Settings v{Application.ProductVersion.Split('+')[0]}";
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;

        _diameterInput = CreateNumberInput(
            AppSettings.MinDiameter,
            AppSettings.MaxDiameter,
            current.Diameter);

        _opacityInput = CreateNumberInput(
            (decimal)(AppSettings.MinOpacity * 100),
            (decimal)(AppSettings.MaxOpacity * 100),
            (decimal)(current.Opacity * 100));

        _colorButton = new Button
        {
            AccessibleName = "Choose highlight color",
            Size = new Size(48, 26),
            Margin = new Padding(3, 3, 6, 3),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _colorButton.FlatAppearance.BorderColor = SystemColors.GrayText;
        _colorButton.Click += (_, _) => ChooseColor();

        _colorNameLabel = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            ForeColor = SystemColors.GrayText
        };

        ShowColor(current.HighlightColor);

        var colorPanel = CreateFlowPanel();
        colorPanel.Controls.AddRange([_colorButton, _colorNameLabel]);

        var hotkeyLabel = new Label
        {
            Text = "Press Ctrl+Alt+Y to show or hide the highlight.",
            AutoSize = true,
            Margin = new Padding(3, 12, 3, 12),
            ForeColor = SystemColors.GrayText
        };

        var repoLink = new LinkLabel
        {
            Text = "YellowPoint on GitHub",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            LinkColor = Application.IsDarkModeEnabled ? Color.LightSkyBlue : Color.RoyalBlue
        };
        repoLink.LinkClicked += (_, _) =>
            Process.Start(new ProcessStartInfo(RepositoryUrl) { UseShellExecute = true })?.Dispose();

        var okButton = CreateDialogButton("OK", DialogResult.OK);
        var cancelButton = CreateDialogButton("Cancel", DialogResult.Cancel);

        var buttonPanel = CreateFlowPanel();
        buttonPanel.Anchor = AnchorStyles.Right;
        buttonPanel.Margin = new Padding(24, 0, 0, 0);
        buttonPanel.Controls.AddRange([okButton, cancelButton]);

        var layout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            Padding = new Padding(16)
        };
        AddRow(layout, CreateFieldLabel("&Diameter (px):"), _diameterInput);
        AddRow(layout, CreateFieldLabel("&Opacity (%):"), _opacityInput);
        AddRow(layout, CreateFieldLabel("&Color:"), colorPanel);
        layout.Controls.Add(hotkeyLabel, 0, 3);
        layout.SetColumnSpan(hotkeyLabel, 2);
        layout.Controls.Add(repoLink, 0, 4);
        layout.Controls.Add(buttonPanel, 1, 4);

        Controls.Add(layout);
        AcceptButton = okButton;
        CancelButton = cancelButton;

        ResumeLayout(performLayout: true);
    }

    public AppSettings UpdatedSettings => new()
    {
        Diameter = (int)_diameterInput.Value,
        Opacity = (double)_opacityInput.Value / 100d,
        ColorArgb = _colorButton.BackColor.ToArgb()
    };

    private void ChooseColor()
    {
        using var dialog = new ColorDialog
        {
            FullOpen = true,
            Color = _colorButton.BackColor,
            AnyColor = true,
            SolidColorOnly = true
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            ShowColor(dialog.Color);
        }
    }

    private void ShowColor(Color color)
    {
        _colorButton.BackColor = color;
        _colorNameLabel.Text = GetColorDisplayName(color);
    }

    private static void AddRow(TableLayoutPanel layout, Control label, Control input)
    {
        var row = layout.RowCount++;
        layout.Controls.Add(label, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    private static Label CreateFieldLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Anchor = AnchorStyles.Left
    };

    private static NumericUpDown CreateNumberInput(decimal minimum, decimal maximum, decimal value) => new()
    {
        Minimum = minimum,
        Maximum = maximum,
        Value = Math.Clamp(value, minimum, maximum),
        Width = 120,
        Margin = new Padding(3, 5, 3, 5)
    };

    private static Button CreateDialogButton(string text, DialogResult result) => new()
    {
        Text = text,
        DialogResult = result,
        AutoSize = true,
        MinimumSize = new Size(84, 30)
    };

    private static FlowLayoutPanel CreateFlowPanel() => new()
    {
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Margin = Padding.Empty,
        WrapContents = false
    };

    private static string GetColorDisplayName(Color color)
    {
        foreach (var knownColor in Enum.GetValues<KnownColor>())
        {
            var known = Color.FromKnownColor(knownColor);
            if (!known.IsSystemColor && known.ToArgb() == color.ToArgb())
            {
                return knownColor.ToString();
            }
        }

        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}
