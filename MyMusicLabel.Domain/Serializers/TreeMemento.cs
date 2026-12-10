using MyMusicLabel.Domain.Collections.BinarySearchTree;

namespace MyMusicLabel.Domain.Serializers;

public class TreeMemento<TValue>
    where TValue : IComparable<TValue>, IEquatable<TValue>
{
    public TreeNodeMemento<TValue>? Root;
    public uint Count;
}