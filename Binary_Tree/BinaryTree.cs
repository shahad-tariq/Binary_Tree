using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Binary_Tree
{
    class BinaryTree<T>
    {
        private Node<T> Root { get; set; }
        private int Counter { get; set; } = 0;
        private class Node<V>
        {
            public V Data { get; set; }
            public Node<V> Left { get; set; }
            public Node<V> Right { get; set; }

            public Node(V _data)
            {
                Data = _data;
                Left = null;
                Right = null;
            }

            public void InOrderTriversal()
            {
                if (Left != null)
                    Left.InOrderTriversal();
                Console.WriteLine(Data + " ");

                if (Right != null)
                    Right.InOrderTriversal();

            }

            public void PreOrdertriversal()
            {
                Console.WriteLine(Data + " ");

                if (Left != null)
                    Left.PreOrdertriversal();
                if (Right != null)
                    Right.PreOrdertriversal();
            }

            public Node<T> FindMax(Node<T> node)
            {
                if (node.Right != null)
                    FindMax(node.Right);
                return node;
            }


        }

        public void InOrderTriversal()
        {
            if (Root != null)
                Root.InOrderTriversal();
        }

        public void PreOrdertriversal()
        {
            if (Root != null)
                Root.PreOrdertriversal();
        }

        private void InsertNode(Node<T> treeNode, T value)
        {
            if (Comparer<T>.Default.Compare(value, treeNode.Data) < 0)
            {
                if (treeNode.Left == null)
                {
                    treeNode.Left = new Node<T>(value);
                    Counter++;

                    Console.WriteLine("value " + value + " Was Added to the left ");
                    return;
                }
                else
                    InsertNode(treeNode.Left, value);
            }

            if (Comparer<T>.Default.Compare(value, treeNode.Data) > 0)
            {
                if (treeNode.Right == null)
                {
                    treeNode.Right = new Node<T>(value);
                    Counter++;

                    Console.WriteLine("value " + value + " Was Added to the right");
                    return;
                }
                else
                    InsertNode(treeNode.Right, value);

            }

        }

        public void InsertNode(T value)
        {
            if (Root == null)
            {
                Root = new Node<T>(value);
                Counter++;
                Console.WriteLine("root was inserted with value " + value);
                return;
            }
            InsertNode(Root, value);

        }

        public bool SearchBinaryTree(T value)
        {
            if (Root == null)
                return false;

            if (Comparer<T>.Default.Compare(value, Root.Data) == 0)
                return true;
            return SearchBinaryTree(Root, value);

        }

        private bool SearchBinaryTree(Node<T> treeNode, T value)
        {
            if (Comparer<T>.Default.Compare(value, treeNode.Data) == 0)
                return true;
            if (treeNode.Left != null)
            {
                if (Comparer<T>.Default.Compare(value, treeNode.Data) < 0)
                    SearchBinaryTree(treeNode.Left, value);
            }

            if (treeNode.Right != null)
            {
                if (Comparer<T>.Default.Compare(value, treeNode.Data) > 0)
                    SearchBinaryTree(treeNode.Right, value);
            }

            return false;
        }

        private Node<T> GetTreeNode(T value)
        {
            if (Root == null)
                return null;

            if (Comparer<T>.Default.Compare(value, Root.Data) == 0)
                return Root;
            return GetTreeNode(Root, value);

        }

        private Node<T> GetTreeNode(Node<T> treeNode, T value)
        {
            if (Comparer<T>.Default.Compare(value, treeNode.Data) == 0)
                return treeNode;
            if (treeNode.Left != null)
            {
                if (Comparer<T>.Default.Compare(value, treeNode.Data) < 0)
                    GetTreeNode(treeNode.Left, value);
            }

            if (treeNode.Right != null)
            {
                if (Comparer<T>.Default.Compare(value, treeNode.Data) > 0)
                    GetTreeNode(treeNode.Right, value);
            }

            return null;
        }


        public T FindMaxNode()
        {
            if (Root == null)
                return default;

            return Root.FindMax(Root).Data;
        }
        private void RemoveNodeFromTree(Node<T> node)
        {
            if (node == null)
                throw new Exception("node is null in RemoveNodeFromTree");
            // case when node is a leaf
            if (node.Right == null && node.Left == null)
                node = null;

            // case node has two children
            else if (node.Right != null && node.Left != null)
            {
                Node<T> maxNode = MaxLeft(node);
                node.Data = maxNode.Data;
                node.Right = GetTreeNode(maxNode.Data);
                RemoveNodeFromTree(maxNode);
            }

            // node has one child
            else
            {
                Node<T> child = node.Right != null ? node.Right : node.Left;
                node = child;
            }

        }

        public void DeleteNode(T value)
        {
            Node<T> node = GetTreeNode(value);
            if (node == null)
                throw new Exception("node dont Exists");

            RemoveNodeFromTree(node);
        }

        public T SumOfAllKeys()
        {
            if (typeof(T) != typeof(string) && typeof(T) != typeof(char))
            {
                if (Root == null)
                    return default;
                return SumAllNodes(Root, Root.Data);
            }

            else
                return default;


        }

        private T SumAllNodes(Node<T> node, T sum)
        {
            if (node.Left != null)
                sum += SumAllNodes(node.Left, node.Left.Data) as dynamic;
            if (node.Right != null)
                sum += SumAllNodes(node.Right, node.Right.Data) as dynamic;
            return sum;
        }

        private void DisplayLess(Node<T> node, T value)
        {
            if (Comparer<T>.Default.Compare(value, node.Data) > 0)
                Console.WriteLine(node.Data);
            if (node.Left != null)
                DisplayLess(node.Left, value);
            if (node.Right != null)
                DisplayLess(node.Right, value);



        }


        private bool balanced(Node<T> node)
        {
            if (node == null)
                return false;
            int lDepth = MaxDepth(node.Left);
            int rDepth = MaxDepth(node.Right);

            if (Math.Abs(lDepth - rDepth) <=1 )
                return true;
            else
                return false;
        }

        public bool IsBalanced()
        {
            if (Root == null)
                return false;
            return balanced(Root);
        }

        private int MaxDepth(Node<T> node)
        {
            if (node == null)
                return 0;
            int lDepth = MaxDepth(node.Left);
            int rDepth = MaxDepth(node.Right);

            if (lDepth > rDepth)
                return lDepth + 1;
            else
                return rDepth + 1;
        }
        public int MaxLevelOfTree()
        {
            if (Root == null)
                return 0;
            return MaxDepth(Root);
        }
        private Node<T> MaxLeft(Node<T> node)
        {
            if (node.Left != null)
                MaxLeft(node.Left);
            return node;
        }
        public void DisplayLess(T value)
        {
            if (Root == null)
                Console.WriteLine("Empty");
            DisplayLess(Root, value);

        }


        public int Count()
        {
            return Counter;
        }
    }
}
