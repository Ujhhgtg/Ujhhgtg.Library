namespace Ujhhgtg.Library.WinForms;

using Serilog;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public sealed class RichTextBoxSink(RichTextBox richTextBox, ITextFormatter? formatter = null)
    : ILogEventSink
{
    private readonly RichTextBox _richTextBox =
        richTextBox ?? throw new ArgumentNullException(nameof(richTextBox));

    private readonly ITextFormatter _formatter =
        formatter ?? new MessageTemplateTextFormatter(
            "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}");

    public void Emit(LogEvent logEvent)
    {
        if (_richTextBox.IsDisposed)
            return;

        using var writer = new StringWriter();
        _formatter.Format(logEvent, writer);
        var message = writer.ToString();

        AppendTextSafe(message, logEvent.Level);
    }

    private void AppendTextSafe(string text, LogEventLevel level)
    {
        if (_richTextBox.InvokeRequired)
        {
            _richTextBox.BeginInvoke(
                new Action<string, LogEventLevel>(AppendTextSafe),
                text,
                level);
            return;
        }

        try
        {
            _richTextBox.SelectionStart = _richTextBox.TextLength;
            _richTextBox.SelectionLength = 0;
            _richTextBox.SelectionColor = GetColorForLevel(level);

            _richTextBox.AppendText(text);
            _richTextBox.SelectionColor = _richTextBox.ForeColor;
        }
        catch
        {
            // intentionally ignored; UI sinks must never throw
        }
    }

    private static Color GetColorForLevel(LogEventLevel level) =>
        level switch
        {
            LogEventLevel.Verbose => Color.DarkGray,
            LogEventLevel.Debug => Color.Gray,
            LogEventLevel.Information => Color.Black,
            LogEventLevel.Warning => Color.DarkOrange,
            LogEventLevel.Error => Color.DarkRed,
            LogEventLevel.Fatal => Color.Red,
            _ => Color.Black
        };
}

public static class RichTextBoxSinkExtensionMethods
{
    public static LoggerConfiguration RichTextBox(
        this LoggerSinkConfiguration loggerConfiguration,
        RichTextBox richTextBox,
        ITextFormatter? formatter = null,
        LogEventLevel restrictedToMinimumLevel = LogEventLevel.Verbose)
    {
        ArgumentNullException.ThrowIfNull(loggerConfiguration);
        ArgumentNullException.ThrowIfNull(richTextBox);

        return loggerConfiguration.Sink(
            new RichTextBoxSink(richTextBox, formatter),
            restrictedToMinimumLevel);
    }
}
