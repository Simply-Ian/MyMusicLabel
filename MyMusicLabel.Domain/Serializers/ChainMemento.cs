using MyMusicLabel.Domain.Collections.Chain;

namespace MyMusicLabel.Domain.Serializers;

public class ChainMemento<TValue> 
    where TValue: IComparable<TValue>, IEquatable<TValue>
{
    public TreeMemento<ChainRing<TValue>> Tree;
}