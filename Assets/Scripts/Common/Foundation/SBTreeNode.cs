using System.Collections.Generic;

namespace Snowballs.Client.Foundation
{
    public class SBTreeNode<T>
    {
        public T Data { get; }
        public List<SBTreeNode<T>> Children { get; } = new List<SBTreeNode<T>>();

        public SBTreeNode(T data)
        {
            this.Data = data;
        }

        public void AddChild(SBTreeNode<T> child)
        {
            this.Children.Add(child);
        }
    }

    public class SBTree<T>
    {
        public SBTreeNode<T> Root { get; set; }

        public SBTree(T rootData)
        {
            this.Root = new SBTreeNode<T>(rootData);
        }
    }
}
