namespace MyMusicLabel.Infrastructure.Services.Logging;

public class FileCustomLogger(Stream stream) : ICustomLogger, IDisposable
{
    private readonly StreamWriter _writer = new(stream);

    public FileCustomLogger(string filename)
        : this(new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.Read))
    {
    }

    public void LogInfo(string message, params object[] args)
    {
        _writer.Write(LogFormatter.FormatInfo(message, args));
        _writer.Flush();
    }

    public void LogWarning(string message, params object[] args)
    {
        _writer.Write(LogFormatter.FormatWarning(message, args));
        _writer.Flush();
    }

    public void LogWarning<TException>(string message, TException exc, params object[] args) where TException : Exception
    {
        _writer.Write(LogFormatter.FormatWarning(message, exc, args));
        _writer.Flush();
    }

    public void LogCritical<TException>(string message, TException exc, params object[] args) where TException : Exception
    {
        _writer.Write(LogFormatter.FormatCritical(message, exc, args));
        _writer.Flush();
    }

    public void Dispose()
    {
        stream.Dispose();
        _writer.Dispose();
    }
}
