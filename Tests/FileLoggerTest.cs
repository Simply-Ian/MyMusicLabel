using MyMusicLabel.Infrastructure.Services.Logging;
namespace Tests;

public class FileLoggerTest
{
    private readonly MemoryStream _stream = new (1024*16);
    private FileCustomLogger _logger;
    
    [SetUp]
    public void Setup()
    {
        _logger = new FileCustomLogger(_stream);
    }

    [Test]
    public void TestLogInfo()
    {
        var reader = new StreamReader(_stream);
        var message = "In the wooden {0} beside my {1}, I wear a face born in the falling rain";
        string[] args = ["chair", "window"];
        
        _logger.LogInfo(message, args);

        _stream.Seek(0, SeekOrigin.Begin);
        var content = reader.ReadToEnd();
        Assert.That(content, Is.EqualTo(LogFormatter.FormatInfo(message, args)));
    }

    [TearDown]
    public void TearDown()
    {
        _logger.Dispose();
    }
}