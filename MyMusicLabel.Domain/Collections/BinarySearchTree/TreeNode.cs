using MyMusicLabel.Domain.Serializers;

namespace MyMusicLabel.Domain.Collections.BinarySearchTree;

internal class TreeNode<T>(T val, TreeNode<T>? parent) 
    where T : IComparable<T>, IEquatable<T>
{
    public TreeNode<T>? LeftChild
    {
        get;
        set
        {
            field = value;
            value?.Parent = this;
        }
    }
    public TreeNode<T>? RightChild {
        get;
        set
        {
            field = value;
            value?.Parent = this;
        }
    }

    public TreeNode<T>? Parent { get; private set; } = parent;
    
    public T Value { get; } = val;
    
    public bool HasLeftChild => LeftChild is not null;
    public bool HasRightChild => RightChild is not null;
    public bool HasParent => Parent is not null;
    
    public static implicit operator TreeNode<T>(T value) => new (value, null);
    
    public override string ToString() 
        => $"TreeNode({Value.ToString() ?? "null"})";

    public void DeleteChildrenRecursively()
    {
        if (HasLeftChild)
        {
            LeftChild!.DeleteChildrenRecursively();
            LeftChild = null;
        }
        if (HasRightChild)
        {
            RightChild!.DeleteChildrenRecursively();
            RightChild = null;
        }
    }

    #region Equality
    public bool Equals(TreeNode<T>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return EqualityComparer<T>.Default.Equals(Value, other.Value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((TreeNode<T>)obj);
    }

    public override int GetHashCode()
    {
        return EqualityComparer<T>.Default.GetHashCode(Value);
    }

    public static bool operator ==(TreeNode<T>? left, TreeNode<T>? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(TreeNode<T>? left, TreeNode<T>? right)
    {
        return !Equals(left, right);
    }
    #endregion
    
    #region Serialization
    public static implicit operator TreeNodeMemento<T>? (TreeNode<T>? node) =>
        node is null? null
            : new TreeNodeMemento<T>
            {
                LeftChild = node.LeftChild, 
                RightChild = node.RightChild,
                Value = node.Value
            };

    public static implicit operator TreeNode<T>?(TreeNodeMemento<T>? memento)
    {
        if (memento is null) return null;
        var node = new TreeNode<T>(memento.Value, null)
            {
                LeftChild = memento.LeftChild, 
                RightChild = memento.RightChild
            };
        node.LeftChild?.Parent = node;
        node.RightChild?.Parent = node;
        return node;
    }
    #endregion
}