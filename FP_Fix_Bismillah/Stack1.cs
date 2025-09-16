using System;

namespace StrukturData
{
    public class CustomStack<T>
    {
        private T[] items;
        private int top;
        private int capacity;

        public CustomStack(int initialCapacity = 4)
        {
            capacity = initialCapacity;
            items = new T[capacity];
            top = -1;
        }

        public void Push(T item)
        {
            if (top >= capacity - 1)
            {
                Resize();
            }
            
            top++;
            items[top] = item;
        }

        private void Resize()
        {
            int newCapacity = capacity * 2;
            T[] newItems = new T[newCapacity];

            for (int i = 0; i <= top; i++)
            {
                newItems[i] = items[i];
            }
            
            items = newItems;
            capacity = newCapacity;
        }

        public T Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty");

            T item = items[top];
            items[top] = default(T); 
            top--;
            return item;
        }

        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty");

            return items[top];
        }

        public bool IsEmpty()
        {
            return top == -1;
        }

        public int Size()
        {
            return top + 1;
        }

        public void Display()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Stack is empty");
                return;
            }

            Console.WriteLine("Top");
            Console.WriteLine(" ↓");
            for (int i = top; i >= 0; i--)
            {
                Console.WriteLine($"[{items[i]}]");
            }
            Console.WriteLine("Bottom");
            Console.WriteLine($"Size: {Size()}, Capacity: {capacity}");
        }

        public T[] ToArray()
        {
            T[] result = new T[Size()];
            for (int i = 0; i <= top; i++)
            {
                result[i] = items[i];
            }
            return result;
        }

        public void LoadFromArray(T[] data)
        {
            Clear();
            
            if (data.Length > capacity)
            {
                capacity = data.Length;
                items = new T[capacity];
            }
            
            for (int i = 0; i < data.Length; i++)
            {
                Push(data[i]);
            }
        }

        public void Clear()
        {
            for (int i = 0; i <= top; i++)
            {
                items[i] = default(T);
            }
            top = -1;
        }

        public bool IsFull()
        {
            return top >= capacity - 1;
        }

        public int Capacity()
        {
            return capacity;
        }

        public int Search(T item)
        {
            for (int i = top; i >= 0; i--)
            {
                if (items[i].Equals(item))
                {
                    return top - i; 
                }
            }
            return -1; 
        }

        public void Duplicate()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack is empty");
                
            T topItem = Peek();
            Push(topItem);
        }

        public void Swap()
        {
            if (Size() < 2)
                throw new InvalidOperationException("Stack must have at least 2 elements");
                
            T first = Pop();
            T second = Pop();
            Push(first);
            Push(second);
        }

        public void Rotate()
        {
            if (Size() < 2)
                return;
                
            T[] temp = new T[Size()];
            int tempIndex = 0;
            
            while (!IsEmpty())
            {
                temp[tempIndex++] = Pop();
            }
            
            Push(temp[tempIndex - 1]);
            
            for (int i = 0; i < tempIndex - 1; i++)
            {
                Push(temp[i]);
            }
        }
    }
}