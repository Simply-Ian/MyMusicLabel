using System.Collections;
using MoreLinq;
using MyMusicLabel.Domain.Collections.BinarySearchTree;
using MyMusicLabel.Domain.Serializers;

namespace MyMusicLabel.Domain.Collections.Chain;

/// <summary>
/// Представляет собой последовательность отсортированных значений. Позволяет для произвольного промежутка найти
/// количество элементов, находящихся в этом промежутке (включая концы).
/// Хранит элементы в BST, для каждого узла вместе со значением хранит количество элементов, больших него. Соответственно,
/// задача подсчета значений в промежутке сводится к поиску
/// 1. минимального узла, большего или равного левому концу
/// 2. максимального узла, не превосходящего правый конец
/// 3. расчету разности сопутствующих значений этих узлов.
/// BST выбрано в качестве нижележащей структуры данных, поскольку оно позволяет за логарифмическое время выполнять шаги
/// 1 и 2.
///
/// За поддержку количества бОльших элементов мы платим удорожанием вставки/удаления
/// </summary>
/// <typeparam name="T">Тип значения в узле. Должен поддерживать сравнение. </typeparam>
public class Chain<T> : ICollection<T> where T: IComparable<T>, IEquatable<T>
{
    /* private protected согласуется с internal модификатором у типа: разрешает доступ из этого класса или из 
    производных классов в этой сборке */
    private protected BinarySearchTree<ChainRing<T>> _tree = new();
    
    public IEnumerator<T> GetEnumerator() => _tree.Select(node => node.Value.StoredItem).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    
    public void Add(T item)
    {
        ChainRing<T> ring = new(item)
        {
            LargerElementsCount = (uint)_tree.Count(node => node.Value.StoredItem.CompareTo(item) >= 0)
        };
        _tree.Add(ring);
        _tree
            .Where(node => node.Value.StoredItem.CompareTo(item) <= 0)
            .ForEach(node => node.Value.LargerElementsCount++);
    }

    public void Clear() => _tree.Clear();
    public bool Contains(T item) => _tree.Any(node => node.Value.StoredItem.Equals(item));
    public void CopyTo(T[] array, int arrayIndex) 
        => _tree
            .Select(node => node.Value.StoredItem)
            .ToArray()
            .CopyTo(array, arrayIndex);
    
    public bool Remove(T item)
    {
        try
        {
            _tree.Remove(item);
            _tree
                .Where(node => node.Value.StoredItem.CompareTo(item) <= 0)
                .ForEach(node => node.Value.LargerElementsCount--);
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    public uint CountInInterval(T startInclusive, T endInclusive)
    {
        if (startInclusive.CompareTo(endInclusive) > 0) return 0;
        var startNode = _tree
            .FirstOrDefault(
                node => node.Value.StoredItem.CompareTo(startInclusive) >= 0
            )?.Value;
        if (startNode is null) return 0;
        if (startNode.CompareTo(endInclusive) == 0) return _tree.ItemCount(startNode.StoredItem);
        var endNode = _tree
                    .LastOrDefault(
                        node => node.Value.StoredItem.CompareTo(endInclusive) <= 0
                    )?.Value;
        if (endNode is null) return (uint)Count;
        return startNode.LargerElementsCount - endNode.LargerElementsCount + _tree.ItemCount(endNode.StoredItem);
    }

    public int Count => (int)_tree.Count;
    public bool IsReadOnly => false;
    
    #region Serialization
    public static implicit operator ChainMemento<T>(Chain<T> chain) =>
        new() { Tree = chain._tree };
    public static explicit operator Chain<T>(ChainMemento<T> memento) =>
        new() {_tree = memento.Tree};
    #endregion
}