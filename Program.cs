using System;

namespace task12
{
    public class MyVector<T>
    {
        private T[] elementData;
        private int elementCount;
        private int capacityIncrement;

        public MyVector(int initialCapacity, int capacityIncrement)
        {
            if (initialCapacity < 0)
                throw new ArgumentException("Начальная емкость не может быть отрицательной");

            this.elementData = new T[initialCapacity];
            this.capacityIncrement = capacityIncrement;
            this.elementCount = 0;
        }

        public MyVector(int initialCapacity) : this(initialCapacity, 0) { }

        public MyVector() : this(10, 0) { }

        public MyVector(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            this.elementData = new T[a.Length];
            Array.Copy(a, 0, elementData, 0, a.Length);
            this.elementCount = a.Length;
            this.capacityIncrement = 0;
        }

        public void Add(T e)
        {
            EnsureCapacity(elementCount + 1);
            elementData[elementCount] = e;
            elementCount++;
        }

        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            EnsureCapacity(elementCount + a.Length);
            Array.Copy(a, 0, elementData, elementCount, a.Length);
            elementCount += a.Length;
        }

        public void Clear()
        {
            for (int i = 0; i < elementCount; i++)
            {
                elementData[i] = default(T);
            }
            elementCount = 0;
        }

        public bool Contains(object o)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (object.Equals(elementData[i], o))
                    return true;
            }
            return false;
        }

        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                if (!Contains(item))
                    return false;
            }
            return true;
        }

        public bool IsEmpty()
        {
            return elementCount == 0;
        }

        public bool RemoveElement(object o)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (object.Equals(elementData[i], o))
                {
                    RemoveAtInternal(i);
                    return true;
                }
            }
            return false;
        }

        public void RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                while (RemoveElement(item)) { }
            }
        }

        public void RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            int writeIndex = 0;
            for (int i = 0; i < elementCount; i++)
            {
                bool found = false;
                foreach (var item in a)
                {
                    if (object.Equals(elementData[i], item))
                    {
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    elementData[writeIndex] = elementData[i];
                    writeIndex++;
                }
            }

            for (int i = writeIndex; i < elementCount; i++)
            {
                elementData[i] = default(T);
            }
            elementCount = writeIndex;
        }

        public int Size()
        {
            return elementCount;
        }

        public T[] ToArray()
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, 0, result, 0, elementCount);
            return result;
        }

        public T[] ToArray(T[] a)
        {
            if (a == null)
                return ToArray();

            if (a.Length < elementCount)
            {
                a = new T[elementCount];
            }

            Array.Copy(elementData, 0, a, 0, elementCount);

            if (a.Length > elementCount)
            {
                for (int i = elementCount; i < a.Length; i++)
                {
                    a[i] = default(T);
                }
            }

            return a;
        }

        public void Add(int index, T e)
        {
            CheckIndexForAdd(index);
            EnsureCapacity(elementCount + 1);

            Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
            elementData[index] = e;
            elementCount++;
        }

        public void AddAll(int index, T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            CheckIndexForAdd(index);
            EnsureCapacity(elementCount + a.Length);

            Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
            Array.Copy(a, 0, elementData, index, a.Length);
            elementCount += a.Length;
        }

        public T Get(int index)
        {
            CheckIndex(index);
            return elementData[index];
        }

        public int IndexOf(object o)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (object.Equals(elementData[i], o))
                    return i;
            }
            return -1;
        }

        public int LastIndexOf(object o)
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (object.Equals(elementData[i], o))
                    return i;
            }
            return -1;
        }

        public T Remove(int index)
        {
            CheckIndex(index);
            T removed = elementData[index];
            RemoveAtInternal(index);
            return removed;
        }

        public T Set(int index, T e)
        {
            CheckIndex(index);
            T old = elementData[index];
            elementData[index] = e;
            return old;
        }

        public MyVector<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > elementCount || fromIndex > toIndex)
                throw new ArgumentException($"Некорректные индексы: fromIndex={fromIndex}, toIndex={toIndex}, size={elementCount}");

            int length = toIndex - fromIndex;
            T[] subArray = new T[length];
            Array.Copy(elementData, fromIndex, subArray, 0, length);
            return new MyVector<T>(subArray);
        }

        public T FirstElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");
            return elementData[0];
        }

        public T LastElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");
            return elementData[elementCount - 1];
        }

        public void RemoveElementAt(int pos)
        {
            CheckIndex(pos);
            RemoveAtInternal(pos);
        }

        public void RemoveRange(int begin, int end)
        {
            if (begin < 0 || end > elementCount || begin > end)
                throw new ArgumentException($"Некорректный диапазон: begin={begin}, end={end}, size={elementCount}");

            int length = end - begin;
            if (length > 0)
            {
                Array.Copy(elementData, end, elementData, begin, elementCount - end);
                elementCount -= length;

                for (int i = elementCount; i < elementCount + length; i++)
                {
                    elementData[i] = default(T);
                }
            }
        }

        private void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementData.Length)
            {
                int newCapacity;
                if (capacityIncrement > 0)
                {
                    newCapacity = elementData.Length + capacityIncrement;
                }
                else
                {
                    newCapacity = elementData.Length * 2;
                }

                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;

                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, 0, newArray, 0, elementCount);
                elementData = newArray;
            }
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new IndexOutOfRangeException($"Индекс {index} выходит за границы вектора [0, {elementCount - 1}]");
        }

        private void CheckIndexForAdd(int index)
        {
            if (index < 0 || index > elementCount)
                throw new IndexOutOfRangeException($"Индекс {index} выходит за границы для добавления [0, {elementCount}]");
        }

        private void RemoveAtInternal(int index)
        {
            for (int i = index; i < elementCount - 1; i++)
            {
                elementData[i] = elementData[i + 1];
            }
            elementCount--;
            elementData[elementCount] = default(T);
        }
    }

    public class MyStack<T> : MyVector<T>
    {
        public MyStack() : base() { }

        public MyStack(int initialCapacity) : base(initialCapacity) { }

        public MyStack(int initialCapacity, int capacityIncrement) : base(initialCapacity, capacityIncrement) { }

        public MyStack(T[] a) : base(a) { }

        public void Push(T item)
        {
            Add(item);
        }

        public T Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Стек пуст. Невозможно извлечь элемент.");

            return Remove(Size() - 1);
        }

        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Стек пуст. Невозможно получить элемент.");

            return Get(Size() - 1);
        }

        public bool Empty()
        {
            return IsEmpty();
        }

        public int Search(T item)
        {
            for (int i = Size() - 1; i >= 0; i--)
            {
                T current = Get(i);

                if ((item == null && current == null) ||
                    (item != null && item.Equals(current)))
                {
                    return Size() - i;
                }
            }

            return -1;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("ТЕСТИРОВАНИЕ MyStack\n");

            Console.WriteLine("1. Создание стека и добавление элементов:");
            MyStack<int> stack = new MyStack<int>();

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            Console.WriteLine($"   Добавлены элементы: 10, 20, 30");
            Console.WriteLine($"   Размер стека: {stack.Size()}");
            Console.WriteLine($"   Стек пуст? {stack.Empty()}");

            Console.WriteLine("\n2. Метод Peek():");
            Console.WriteLine($"   Вершина стека: {stack.Peek()}");
            Console.WriteLine($"   Размер стека после Peek: {stack.Size()}");

            Console.WriteLine("\n3. Метод Search():");
            Console.WriteLine($"   Глубина элемента 30: {stack.Search(30)}");
            Console.WriteLine($"   Глубина элемента 20: {stack.Search(20)}");
            Console.WriteLine($"   Глубина элемента 10: {stack.Search(10)}");
            Console.WriteLine($"   Глубина элемента 99: {stack.Search(99)}");

            Console.WriteLine("\n4. Метод Pop():");
            Console.WriteLine($"   Извлечен элемент: {stack.Pop()}");
            Console.WriteLine($"   Размер стека: {stack.Size()}");
            Console.WriteLine($"   Вершина стека: {stack.Peek()}");

            Console.WriteLine("\n5. Обработка ошибок:");
            MyStack<int> emptyStack = new MyStack<int>();

            try
            {
                emptyStack.Pop();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"   Попытка Pop() из пустого стека: {ex.Message}");
            }

            try
            {
                emptyStack.Peek();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"   Попытка Peek() в пустом стеке: {ex.Message}");
            }

            Console.WriteLine("\n6. Дополнительные тесты:");
            stack.Push(40);
            stack.Push(50);
            Console.WriteLine($"   Добавлены 40, 50");
            Console.WriteLine($"   Размер стека: {stack.Size()}");

            Console.WriteLine($"   Извлечен элемент: {stack.Pop()}");
            Console.WriteLine($"   Извлечен элемент: {stack.Pop()}");
            Console.WriteLine($"   Извлечен элемент: {stack.Pop()}");
            Console.WriteLine($"   Размер стека: {stack.Size()}");
            Console.WriteLine($"   Стек пуст? {stack.Empty()}");

            Console.WriteLine("\n7. Тестирование с разными типами данных:");
            MyStack<string> stringStack = new MyStack<string>();
            stringStack.Push("Hello");
            stringStack.Push("World");
            Console.WriteLine($"   String stack Peek: {stringStack.Peek()}");
            Console.WriteLine($"   Search 'Hello': {stringStack.Search("Hello")}");

            Console.WriteLine("\n8. Тестирование с null значениями:");
            MyStack<object> objStack = new MyStack<object>();
            objStack.Push(null);
            objStack.Push("test");
            Console.WriteLine($"   Search null: {objStack.Search(null)}");
            Console.WriteLine($"   Search 'test': {objStack.Search("test")}");

            Console.WriteLine("\n9. Тестирование разных конструкторов:");
            MyStack<int> stack2 = new MyStack<int>(5);
            stack2.Push(100);
            stack2.Push(200);
            Console.WriteLine($"   Стек с начальной емкостью 5: Size={stack2.Size()}");

            MyStack<int> stack3 = new MyStack<int>(new int[] { 1, 2, 3, 4, 5 });
            Console.WriteLine($"   Стек из массива: Size={stack3.Size()}, Peek={stack3.Peek()}");

            Console.ReadKey();
        }
    }
}
