using MyMusicLabel.Domain;
using MyMusicLabel.Domain.Collections.Chain;
using System.Xml.Serialization;
using MyMusicLabel.Domain.Serializers;

namespace MyMusicLabel.Infrastructure.Serializers;

public class ChainXmlSerializer<TVal> : ISerializer<Chain<TVal>> where TVal : IComparable<TVal>, IEquatable<TVal>
{
    private readonly XmlSerializer _serializer = new (typeof(ChainMemento<TVal>));
    
    public string Serialize(Chain<TVal> obj)
    {
        /* Оказывается, StringStream (которым я намеревался воспользоваться по аналогии с C++), добавили только
         в .NET 11, т. е. месяц назад. Не знаю даже, какой вопрос правильней: "Как мы 20 лет жили без него?" или "Зачем
         его добавили, когда есть связка MemoryStream + StreamReader?" */
        using MemoryStream sstream = new(1024*1024);
        _serializer.Serialize(sstream, (ChainMemento<TVal>)obj);
        sstream.Seek(0, SeekOrigin.Begin);
        using StreamReader sr = new(sstream);
        return sr.ReadToEnd();
    }

    public Chain<TVal>? Deserialize(string value)
    {
        using MemoryStream sstream = new(1024*1024);
        using StreamWriter sw = new(sstream);
        sw.Write(value);   
        sw.Flush();
        sstream.Seek(0, SeekOrigin.Begin);
        var result = (ChainMemento<TVal>?)_serializer.Deserialize(sstream);
        return result is null ? null : (Chain<TVal>)result;
    }
}