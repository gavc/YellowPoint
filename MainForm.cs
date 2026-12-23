using System.Runtime.InteropServices;

namespace YellowPoint;

public sealed class MainForm : Form
{
    // WM_TIMER is quantized to ~15.6 ms, so anything above that skips ticks and halves the update rate.
    private const int CursorTimerIntervalMs = 15;
    private const string HotkeyText = "Ctrl+Alt+Y";

    private readonly NotifyIcon _trayIcon;
    private readonly ContextMenuStrip _trayMenu;
    private readonly ToolStripMenuItem _toggleItem;
    private readonly OverlayForm _overlay;
    private readonly System.Windows.Forms.Timer _cursorTimer;
    private readonly SettingsService _settingsService;
    private readonly Icon? _appIcon;
    private readonly Icon? _trayAppIcon;
    private AppSettings _settings;
    private SettingsForm? _settingsDialog;
    private bool _highlightEnabled;
    private bool _hotkeyRegistered;

    public MainForm()
    {
        Text = "YellowPoint";
        ShowInTaskbar = false;
        WindowState = FormWindowState.Minimized;

        _settingsService = new SettingsService();
        _settings = _settingsService.Load();

        _overlay = new OverlayForm(_settings);

        var iconPath = Path.Combine(AppContext.BaseDirectory, "cursor.ico");
        if (File.Exists(iconPath))
        {
            _appIcon = new Icon(iconPath);
            _trayAppIcon = new Icon(_appIcon, SystemInformation.SmallIconSize);
            Icon = _appIcon;
        }

        _toggleItem = new ToolStripMenuItem("Toggle Highlight", null, (_, _) => ToggleHighlight())
        {
            ShortcutKeyDisplayString = HotkeyText
        };

        _trayMenu = new ContextMenuStrip();
        _trayMenu.Items.AddRange(
        [
            _toggleItem,
            new ToolStripMenuItem("Settings...", null, (_, _) => OpenSettings()),
            new ToolStripSeparator(),
            new ToolStripMenuItem("Exit", null, (_, _) => Close())
        ]);

        _trayIcon = new NotifyIcon
        {
            Icon = _trayAppIcon ?? SystemIcons.Information,
            Visible = true,
            Text = "YellowPoint",
            ContextMenuStrip = _trayMenu
        };

        _trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                // Without foreground activation the menu stays open when the user clicks elsewhere.
                NativeMethods.SetForegroundWindow(Handle);
                _trayMenu.Show(Cursor.Position);
            }
        };

        _trayIcon.DoubleClick += (_, _) =>
        {
            // The first click of the double-click has already opened the menu.
            _trayMenu.Close();
            ToggleHighlight();
        };

        _cursorTimer = new System.Windows.Forms.Timer { Interval = CursorTimerIntervalMs };
        _cursorTimer.Tick += (_, _) => UpdateOverlayPosition();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        RegisterHotkey();
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnregisterHotkey();
        base.OnHandleDestroyed(e);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Hide();
    }

    // Clean up here rather than in OnFormClosing, which also runs for a Windows shutdown that is later cancelled.
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cursorTimer.Dispose();
            _overlay.Dispose();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _trayMenu.Dispose();
            _trayAppIcon?.Dispose();
            _appIcon?.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void WndProc(ref Message m)
    {
        if (MainWindowMessageRouter.GetAction(m.Msg, m.WParam) == MainWindowMessageAction.ToggleHighlight)
        {
            ToggleHighlight();
            return;
        }

        base.WndProc(ref m);
    }

    private void ToggleHighlight()
    {
        _highlightEnabled = !_highlightEnabled;
        _toggleItem.Checked = _highlightEnabled;

        if (_highlightEnabled)
        {
            UpdateOverlayPosition();
            _overlay.Show();
            _cursorTimer.Start();
        }
        else
        {
            _cursorTimer.Stop();
            _overlay.Hide();
        }
    }

    private void UpdateOverlayPosition()
    {
        var cursor = Cursor.Position;
        var radius = _settings.Diameter / 2;
        _overlay.MoveTo(new Point(cursor.X - radius, cursor.Y - radius));
    }

    private void OpenSettings()
    {
        // The tray menu stays usable while the dialog is modal.
        if (_settingsDialog is not null)
        {
            _settingsDialog.Activate();
            return;
        }

        using var dialog = new SettingsForm(_settings);
        _settingsDialog = dialog;
        try
        {
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
        }
        finally
        {
            _settingsDialog = null;
        }

        _settings = dialog.UpdatedSettings;
        if (!_settingsService.Save(_settings))
        {
            ShowWarning("Unable to save settings. Running with in-memory settings for this session.");
        }

        _overlay.ApplySettings(_settings);
        if (_highlightEnabled)
        {
            UpdateOverlayPosition();
        }
    }

    private void RegisterHotkey()
    {
        _hotkeyRegistered = NativeMethods.RegisterHotKey(
            Handle,
            MainWindowMessageRouter.HotkeyId,
            NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT,
            (int)Keys.Y);

        if (!_hotkeyRegistered)
        {
            var errorCode = Marshal.GetLastWin32Error();
            AppLogger.LogWarning($"Failed to register hotkey {HotkeyText} (Win32 error {errorCode}).");
            ShowWarning($"Failed to register hotkey {HotkeyText} (error {errorCode}). It may already be in use.");
        }
    }

    private void UnregisterHotkey()
    {
        if (!_hotkeyRegistered)
        {
            return;
        }

        if (!NativeMethods.UnregisterHotKey(Handle, MainWindowMessageRouter.HotkeyId))
        {
            var errorCode = Marshal.GetLastWin32Error();
            AppLogger.LogWarning($"Failed to unregister hotkey {HotkeyText} (Win32 error {errorCode}).");
        }

        _hotkeyRegistered = false;
    }

    private void ShowWarning(string message) =>
        _trayIcon.ShowBalloonTip(4000, "YellowPoint", message, ToolTipIcon.Warning);
}
