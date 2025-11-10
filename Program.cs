using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
class Program
{
    static void Main()
    {
        MyVector<int> v = new MyVector<int>(3, 0);
        Console.WriteLine("Добавляем 5 чисел:");
        v.Add(10);
        v.Add(20);
        v.Add(30);
        v.Add(40);
        v.Add(50);
        Console.WriteLine("Размер: " + v.Size());
        Console.WriteLine("Элементы:");
        for (int i = 0; i < v.Size(); i++)
            Console.Write(v.Get(i) + " ");
        Console.WriteLine();
        Console.WriteLine("Добавляем в позицию 2 значение 99");
        v.Add(2, 99);
        for (int i = 0; i < v.Size(); i++)
            Console.Write(v.Get(i) + " ");
        Console.WriteLine();
        Console.WriteLine("Remove index 3 -> " + v.Remove(3));
        for (int i = 0; i < v.Size(); i++)
            Console.Write(v.Get(i) + " ");
        Console.WriteLine();
        int[] arr = { 100, 200 };
        Console.WriteLine("AddAll массив {100,200}");
        v.AddAll(arr);
        for (int i = 0; i < v.Size(); i++)
            Console.Write(v.Get(i) + " ");
        Console.WriteLine();
        Console.WriteLine("FirstElement: " + v.FirstElement());
        Console.WriteLine("LastElement: " + v.LastElement());
        Console.WriteLine("IndexOf 99: " + v.IndexOf(99));
        Console.WriteLine("LastIndexOf 100: " + v.LastIndexOf(100));
        Console.WriteLine("Create sublist from 1 to 4:");
        MyVector<int> sub = v.SubList(1, 4);
        for (int i = 0; i < sub.Size(); i++)
            Console.Write(sub.Get(i) + " ");
        Console.WriteLine();
        Console.WriteLine("RemoveRange 1..3");
        v.RemoveRange(1, 3);
        for (int i = 0; i < v.Size(); i++)
            Console.Write(v.Get(i) + " ");
        Console.WriteLine();
        Console.WriteLine("\nДемонстрация завершена.");
    }
}
public class MyVector<T>
{
    private T[] elementData;
    private int elementCount;
    private int capacityIncrement;
    public MyVector(int initialCapacity, int increment)
    {
        if (initialCapacity < 0)
            initialCapacity = 10;
        elementData = new T[initialCapacity];
        elementCount = 0;
        capacityIncrement = increment;
    }
    public MyVector(int initialCapacity)
    {
        if (initialCapacity < 0)
            initialCapacity = 10;
        elementData = new T[initialCapacity];
        elementCount = 0;
        capacityIncrement = 0;
    }
    public MyVector()
    {
        elementData = new T[10];
        elementCount = 0;
        capacityIncrement = 0;
    }
    public MyVector(T[] a)
    {
        if (a == null)
        {
            elementData = new T[10];
            elementCount = 0;
            capacityIncrement = 0;
            return;
        }
        elementData = new T[a.Length];
        for (int i = 0; i < a.Length; i++)
            elementData[i] = a[i];
        elementCount = a.Length;
        capacityIncrement = 0;
    }
    private void EnsureCapacity()
    {
        if (elementCount < elementData.Length)
            return;
        int newCapacity;
        if (capacityIncrement > 0)
        {
            newCapacity = elementData.Length + capacityIncrement;
            if (newCapacity <= elementData.Length)
                newCapacity = elementData.Length + 1;
        }
        else
        {
            if (elementData.Length == 0)
                newCapacity = 1;
            else
                newCapacity = elementData.Length * 2;
        }

        T[] newArr = new T[newCapacity];
        for (int i = 0; i < elementData.Length; i++)
            newArr[i] = elementData[i];
        elementData = newArr;
    }
    public void Add(T e)
    {
        EnsureCapacity();
        elementData[elementCount] = e;
        elementCount = elementCount + 1;
    }
    public void AddAll(T[] a)
    {
        if (a == null)
            return;
        for (int i = 0; i < a.Length; i++)
            Add(a[i]);
    }
    public void Clear()
    {
        elementCount = 0;
    }
    public bool Contains(T o)
    {
        for (int i = 0; i < elementCount; i++)
        {
            if (Equals(elementData[i], o))
                return true;
        }
        return false;
    }
    public bool ContainsAll(T[] a)
    {
        if (a == null)
            return true;
        for (int i = 0; i < a.Length; i++)
            if (!Contains(a[i]))
                return false;
        return true;
    }
    public bool IsEmpty()
    {
        return elementCount == 0;
    }
    public bool Remove(T o)
    {
        int idx = IndexOf(o);
        if (idx == -1)
            return false;
        Remove(idx);
        return true;
    }
    public void RemoveAll(T[] a)
    {
        if (a == null)
            return;
        for (int i = 0; i < a.Length; i++)
        {
            bool again = true;
            while (again)
            {
                again = Remove(a[i]);
            }
        }
    }
    public void RetainAll(T[] a)
    {
        if (a == null)
        {
            Clear();
            return;
        }
        int write = 0;
        for (int i = 0; i < elementCount; i++)
        {
            bool keep = false;
            for (int j = 0; j < a.Length; j++)
            {
                if (Equals(elementData[i], a[j]))
                {
                    keep = true;
                    break;
                }
            }
            if (keep)
            {
                elementData[write] = elementData[i];
                write++;
            }
        }
        elementCount = write;
    }
    public int Size()
    {
        return elementCount;
    }
    public T[] ToArray()
    {
        T[] res = new T[elementCount];
        for (int i = 0; i < elementCount; i++)
            res[i] = elementData[i];
        return res;
    }
    public T[] ToArray(T[] a)
    {
        if (a == null || a.Length < elementCount)
            return ToArray();
        for (int i = 0; i < elementCount; i++)
            a[i] = elementData[i];
        return a;
    }
    public void Add(int index, T e)
    {
        if (index < 0 || index > elementCount)
            return;
        EnsureCapacity();
        for (int i = elementCount; i > index; i--)
            elementData[i] = elementData[i - 1];
        elementData[index] = e;
        elementCount = elementCount + 1;
    }
    public void AddAll(int index, T[] a)
    {
        if (index < 0 || index > elementCount)
            return;
        if (a == null || a.Length == 0)
            return;
        for (int i = 0; i < a.Length; i++)
            Add(index + i, a[i]);
    }
    public T Get(int index)
    {
        if (index < 0 || index >= elementCount)
            return default(T);
        return elementData[index];
    }
    public int IndexOf(T o)
    {
        for (int i = 0; i < elementCount; i++)
            if (Equals(elementData[i], o))
                return i;
        return -1;
    }
    public int LastIndexOf(T o)
    {
        for (int i = elementCount - 1; i >= 0; i--)
            if (Equals(elementData[i], o))
                return i;
        return -1;
    }
    public T Remove(int index)
    {
        if (index < 0 || index >= elementCount)
            return default(T);
        T removed = elementData[index];
        for (int i = index; i < elementCount - 1; i++)
            elementData[i] = elementData[i + 1];
        elementCount = elementCount - 1;
        elementData[elementCount] = default(T); 
        return removed;
    }
    public void Set(int index, T e)
    {
        if (index < 0 || index >= elementCount)
            return;
        elementData[index] = e;
    }
    public MyVector<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0)
            fromIndex = 0;
        if (toIndex > elementCount)
            toIndex = elementCount;
        MyVector<T> result = new MyVector<T>();
        for (int i = fromIndex; i < toIndex; i++)
            result.Add(elementData[i]);
        return result;
    }
    public T FirstElement()
    {
        if (elementCount == 0)
            return default(T);
        return elementData[0];
    }
    public T LastElement()
    {
        if (elementCount == 0)
            return default(T);
        return elementData[elementCount - 1];
    }
    public void RemoveElementAt(int pos)
    {
        Remove(pos);
    }
    public void RemoveRange(int begin, int end)
    {
        if (begin < 0)
            begin = 0;
        if (end > elementCount)
            end = elementCount;
        if (begin >= end)
            return;
        int shift = end - begin;
        for (int i = end; i < elementCount; i++)
            elementData[i - shift] = elementData[i];
        for (int i = elementCount - shift; i < elementCount; i++)
            elementData[i] = default(T);
        elementCount = elementCount - shift;
    }
}
