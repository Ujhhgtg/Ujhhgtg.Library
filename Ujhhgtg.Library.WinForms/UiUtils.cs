namespace Ujhhgtg.Library.WinForms;

using System.Net;
using TaskDialog = Ookii.Dialogs.WinForms.TaskDialog;
using TaskDialogIcon = Ookii.Dialogs.WinForms.TaskDialogIcon;

public static class UiUtils
{
    public static int ShowDialog(string message, List<string>? buttons = null, string? title = null, TaskDialogIcon? icon = null)
    {
        title ??= "信息";
        buttons ??= ["确定"];
        icon ??= TaskDialogIcon.Information;

        var dialog = new TaskDialog
        {
            WindowTitle = "提示",
            MainInstruction = title,
            Content = message,
            MainIcon = (TaskDialogIcon)icon
        };
        foreach (var button in buttons)
        {
            dialog.Buttons.Add(new Ookii.Dialogs.WinForms.TaskDialogButton(button));
        }
        var result = dialog.Show();
        return buttons.FindIndex(b => result.Text == b);
    }

    public static void ShowWarningDialog(string message)
    {
        ShowDialog(message, null, "警告", TaskDialogIcon.Warning);
    }

    public static void ShowErrorDialog(string message)
    {
        ShowDialog(message, null, "错误", TaskDialogIcon.Error);
    }

    public static (bool ok, string? text) ShowInputDialog(
        string message,
        string? title = null,
        string? defaultText = null,
        bool? password = null,
        Func<string, bool>? validator = null)
    {
        title ??= "输入";
        defaultText ??= "";
        password ??= false;

        using var form = new Form
        {
            Text = title,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new Size(360, 140)
        };

        var label = new Label
        {
            Text = message,
            Location = new Point(12, 12),
            AutoSize = true,
        };

        var textBox = new TextBox
        {
            Text = defaultText,
            Location = new Point(12, 82),
            Size = new Size(336, 20),
            UseSystemPasswordChar = (bool)password
        };

        var okButton = new Button
        {
            Text = "确定",
            DialogResult = DialogResult.OK,
            Location = new Point(192, 110),
            Size = new Size(75, 23),
            FlatStyle = FlatStyle.System,
            Cursor = Cursors.Hand
        };

        var cancelButton = new Button
        {
            Text = "取消",
            DialogResult = DialogResult.Cancel,
            Location = new Point(273, 110),
            Size = new Size(75, 23),
            FlatStyle = FlatStyle.System,
            Cursor = Cursors.Hand
        };

        bool IsValid() => validator?.Invoke(textBox.Text) ?? true;

        okButton.Enabled = IsValid();

        textBox.TextChanged += (_, _) =>
        {
            okButton.Enabled = IsValid();
        };

        form.Controls.AddRange([label, textBox, okButton, cancelButton]);
        form.AcceptButton = okButton;
        form.CancelButton = cancelButton;

        var result = form.ShowDialog();

        if (result == DialogResult.OK && okButton.Enabled)
            return (true, textBox.Text);

        return (false, null);
    }

    public static bool ValidateInt(string input, int min = int.MinValue, int max = int.MaxValue)
    {
        return int.TryParse(input, out var value) && value >= min && value <= max;
    }

    public static bool ValidateIp(string input)
    {
        return IPAddress.TryParse(input, out _);
    }
}
