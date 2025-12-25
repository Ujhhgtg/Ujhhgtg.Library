namespace Ujhhgtg.Library.WinForms;

using Serilog;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;
using System;
using System.IO;
using System.Windows.Forms;

public sealed class TextBoxSink(TextBox textBox, ITextFormatter? formatter = null) : ILogEventSink
{
    private readonly TextBox _textBox = textBox ?? throw new ArgumentNullException(nameof(textBox));
    private readonly ITextFormatter _formatter = formatter ?? new MessageTemplateTextFormatter(
            "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}");

    public void Emit(LogEvent logEvent)
    {
        if (_textBox.IsDisposed)
            return;

        using var writer = new StringWriter();
        _formatter.Format(logEvent, writer);
        var message = writer.ToString();

        AppendTextSafe(message);
    }

    private void AppendTextSafe(string text)
    {
        if (_textBox.InvokeRequired)
        {
            _textBox.BeginInvoke(new Action<string>(AppendTextSafe), text);
            return;
        }

        try
        {
            _textBox.AppendText(text);
        }
        catch { }
    }
}

public static class TextBoxSinkExtensionMethods
{
    public static LoggerConfiguration TextBox(
        this LoggerSinkConfiguration loggerConfiguration,
        TextBox textBox,
        ITextFormatter? formatter = null,
        LogEventLevel restrictedToMinimumLevel = LogEventLevel.Verbose)
    {
        ArgumentNullException.ThrowIfNull(loggerConfiguration);
        ArgumentNullException.ThrowIfNull(textBox);
        return loggerConfiguration.Sink(new TextBoxSink(textBox, formatter), restrictedToMinimumLevel);
    }
}
