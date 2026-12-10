using MyMusicLabel.Domain;
using MyMusicLabel.Domain.Collections.Chain;
using MyMusicLabel.Infrastructure.Serializers;

namespace Tests.ChainTests;

[TestOf("ISerializer<Chain<>>")]
public class SerializationTests
{
    private readonly ISerializer<Chain<int>> _jsonSerializer = new ChainJsonSerializer<int>();
    private readonly ISerializer<Chain<int>> _xmlSerializer = new ChainXmlSerializer<int>();
    private readonly Chain<int> _chain = [8, 1, 3, 7, 4, 10, 9, 11, 6];
    
    [Test]
    public void TestJsonSerialization()
    {
      var serialized = _jsonSerializer.Serialize(_chain);
      var deserialized = _jsonSerializer.Deserialize(serialized);
      
      Assert.That(deserialized, Is.EqualTo(_chain));
    }
    
    [Test]
    public void TestXmlSerialization()
    {
        var serialized = _xmlSerializer.Serialize(_chain);
        var deserialized = _xmlSerializer.Deserialize(serialized);
      
        Assert.That(deserialized, Is.EqualTo(_chain));
    }
}