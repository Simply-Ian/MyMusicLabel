using MoreLinq;
using MyMusicLabel.Domain.Collections.BinarySearchTree;

namespace Tests.BstTests;

[TestOf(typeof(BinarySearchTree<>))]
public class EqualityTests
{
    [Test]
    public void TestEmptyTreesAreEqual()
    {
        BinarySearchTree<int> tree1 = [], tree2 = [];
        
        Assert.That(tree1, Is.EqualTo(tree2));
    }

    [Test]
    [TestCase(new []{1, 2, 3, 4}, new []{1, 2, 3, 4}, ExpectedResult = true    , Category = "Degenerate")]
    [TestCase(new []{1, 2, 3, 4}, new []{1, 2, 3, 5}, ExpectedResult = false   , Category = "Degenerate")]
    [TestCase(new []{1, 2, 3, 4}, new []{1, 2, 3, 4, 5}, ExpectedResult = false, Category = "Degenerate")]
    [TestCase(new []{4, 3, 2, 1}, new []{4, 3, 2, 1}, ExpectedResult = true    , Category = "Degenerate")]
    [TestCase(new []{4, 3, 2, 1}, new []{5, 3, 2, 1}, ExpectedResult = false   , Category = "Degenerate")]
    [TestCase(new []{4, 3, 2, 1}, new []{5, 4, 3, 2, 1}, ExpectedResult = false, Category = "Degenerate")]
    
    [TestCase(new []{8, 1, 3, 7, 4, 10, 9, 11, 6}, new []{8, 1, 3, 7, 4, 10, 9, 11, 6}, ExpectedResult = true    , Category = "Generic")]
    [TestCase(new []{8, 1, 3, 7, 4, 10, 9, 11, 6}, new []{8, 1, 3, 7, 4, 10, 9, 11}, ExpectedResult = false   , Category = "Generic")]
    [TestCase(new []{8, 1, 3, 7, 4, 10, 9, 11, 6}, new []{8, 1, 3, 7, 9, 11, 6, 4, 10}, ExpectedResult = false, Category = "Generic")]
    [TestCase(new []{8, 1, 3, 7, 4, 10, 9, 11, 6}, new []{8, 1, 3, 7, 4, 12, 9, 11, 6}, ExpectedResult = false    , Category = "Generic")]
    public bool TestGenericTrees(int[] contents1, int[] contents2)
    {
        BinarySearchTree<int> tree1 = [], tree2 = [];
        contents1.ForEach(tree1.Add);
        contents2.ForEach(tree2.Add);

        return tree1 == tree2;
    }
}