namespace MyMusicLabel.Domain.Serializers;

public class TreeNodeMemento<TValue>
{
    public TreeNodeMemento<TValue>? LeftChild;
    public TreeNodeMemento<TValue>? RightChild;
    public TValue Value;
}