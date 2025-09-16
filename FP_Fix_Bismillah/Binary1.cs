using System;

namespace StrukturData
{
    public class TreeNode<T> where T : IComparable<T>
    {
        public T Data { get; set; }
        public TreeNode<T> Left { get; set; }
        public TreeNode<T> Right { get; set; }
        
        public TreeNode(T data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }
    
    public class CustomArray<T>
    {
        private T[] items;
        private int count;
        private int capacity;
        
        public CustomArray()
        {
            capacity = 4;
            items = new T[capacity];
            count = 0;
        }
        
        public void Add(T item)
        {
            if (count >= capacity)
            {
                Resize();
            }
            items[count] = item;
            count++;
        }
        
        private void Resize()
        {
            capacity *= 2;
            T[] newItems = new T[capacity];
            for (int i = 0; i < count; i++)
            {
                newItems[i] = items[i];
            }
            items = newItems;
        }
        
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException();
                return items[index];
            }
        }
        
        public int Count => count;
        
        public void Clear()
        {
            count = 0;
        }
        
        public T[] ToArray()
        {
            T[] result = new T[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = items[i];
            }
            return result;
        }
    }
    
    public class BinaryTree<T> where T : IComparable<T>
    {
        private TreeNode<T> root;
        
        public BinaryTree()
        {
            root = null;
        }
        
        public void Insert(T data)
        {
            root = InsertRec(root, data);
        }
        
        private TreeNode<T> InsertRec(TreeNode<T> root, T data)
        {
            if (root == null)
            {
                root = new TreeNode<T>(data);
                return root;
            }
            
            if (data.CompareTo(root.Data) < 0)
                root.Left = InsertRec(root.Left, data);
            else if (data.CompareTo(root.Data) > 0)
                root.Right = InsertRec(root.Right, data);
            
            return root;
        }
        
        public bool Search(T data)
        {
            return SearchRec(root, data);
        }
        
        private bool SearchRec(TreeNode<T> root, T data)
        {
            if (root == null)
                return false;
            
            if (data.CompareTo(root.Data) == 0)
                return true;
            
            if (data.CompareTo(root.Data) < 0)
                return SearchRec(root.Left, data);
            
            return SearchRec(root.Right, data);
        }
        
        public void Delete(T data)
        {
            root = DeleteRec(root, data);
        }
        
        private TreeNode<T> DeleteRec(TreeNode<T> root, T data)
        {
            if (root == null)
                return root;
            
            if (data.CompareTo(root.Data) < 0)
                root.Left = DeleteRec(root.Left, data);
            else if (data.CompareTo(root.Data) > 0)
                root.Right = DeleteRec(root.Right, data);
            else
            {
                if (root.Left == null)
                    return root.Right;
                else if (root.Right == null)
                    return root.Left;
                
                root.Data = MinValue(root.Right);
                root.Right = DeleteRec(root.Right, root.Data);
            }
            
            return root;
        }
        
        private T MinValue(TreeNode<T> root)
        {
            T minValue = root.Data;
            while (root.Left != null)
            {
                minValue = root.Left.Data;
                root = root.Left;
            }
            return minValue;
        }
        
        public void InorderTraversal()
        {
            Console.WriteLine("\nInorder Traversal:");
            InorderRec(root);
            Console.WriteLine();
        }
        
        private void InorderRec(TreeNode<T> root)
        {
            if (root != null)
            {
                InorderRec(root.Left);
                Console.Write($"{root.Data} ");
                InorderRec(root.Right);
            }
        }
        
        public void PreorderTraversal()
        {
            Console.WriteLine("\nPreorder Traversal:");
            PreorderRec(root);
            Console.WriteLine();
        }
        
        private void PreorderRec(TreeNode<T> root)
        {
            if (root != null)
            {
                Console.Write($"{root.Data} ");
                PreorderRec(root.Left);
                PreorderRec(root.Right);
            }
        }
        
        public void PostorderTraversal()
        {
            Console.WriteLine("\nPostorder Traversal:");
            PostorderRec(root);
            Console.WriteLine();
        }
        
        private void PostorderRec(TreeNode<T> root)
        {
            if (root != null)
            {
                PostorderRec(root.Left);
                PostorderRec(root.Right);
                Console.Write($"{root.Data} ");
            }
        }
        
        public void Display()
        {
            if (root == null)
            {
                Console.WriteLine("Tree is empty");
                return;
            }
            
            DisplayTree(root, "", true);
        }
        
        private void DisplayTree(TreeNode<T> node, string prefix, bool isLast)
        {
            if (node != null)
            {
                Console.WriteLine($"{prefix}{(isLast ? "└── " : "├── ")}{node.Data}");
                
                bool hasLeft = node.Left != null;
                bool hasRight = node.Right != null;
                
                if (hasLeft)
                {
                    string childPrefix = prefix + (isLast ? "    " : "│   ");
                    DisplayTree(node.Left, childPrefix, !hasRight);
                }
                
                if (hasRight)
                {
                    string childPrefix = prefix + (isLast ? "    " : "│   ");
                    DisplayTree(node.Right, childPrefix, true);
                }
            }
        }
        
        public CustomArray<T> GetInorderArray()
        {
            var result = new CustomArray<T>();
            GetInorderRec(root, result);
            return result;
        }
        
        private void GetInorderRec(TreeNode<T> root, CustomArray<T> result)
        {
            if (root != null)
            {
                GetInorderRec(root.Left, result);
                result.Add(root.Data);
                GetInorderRec(root.Right, result);
            }
        }
        
        public void LoadFromArray(T[] data)
        {
            root = null;
            for (int i = 0; i < data.Length; i++)
            {
                Insert(data[i]);
            }
        }
        
        public bool IsEmpty()
        {
            return root == null;
        }
        
        public int GetHeight()
        {
            return GetHeightRec(root);
        }
        
        private int GetHeightRec(TreeNode<T> node)
        {
            if (node == null)
                return 0;
            
            int leftHeight = GetHeightRec(node.Left);
            int rightHeight = GetHeightRec(node.Right);
            
            return Math.Max(leftHeight, rightHeight) + 1;
        }
        
        public int CountNodes()
        {
            return CountNodesRec(root);
        }
        
        private int CountNodesRec(TreeNode<T> node)
        {
            if (node == null)
                return 0;
            
            return 1 + CountNodesRec(node.Left) + CountNodesRec(node.Right);
        }
    }
}