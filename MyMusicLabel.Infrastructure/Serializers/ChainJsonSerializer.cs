using System.Text.Json;
using MyMusicLabel.Domain;
using MyMusicLabel.Domain.Collections.Chain;
using MyMusicLabel.Domain.Serializers;

namespace MyMusicLabel.Infrastructure.Serializers;

public class ChainJsonSerializer<TVal> : ISerializer<Chain<TVal>> where TVal : IComparable<TVal>, IEquatable<TVal>
{
    private JsonSerializerOptions _opts = new() { IncludeFields = true};
    public string Serialize(Chain<TVal> obj) => JsonSerializer.Serialize((ChainMemento<TVal>)obj, _opts);

    public Chain<TVal>? Deserialize(string value)
    {
        var result = JsonSerializer.Deserialize<ChainMemento<TVal>>(value, _opts);
        return result is null ? null : (Chain<TVal>)result;
    }
}