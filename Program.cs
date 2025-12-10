using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {  
            string[] lines = File.ReadAllLines("input.txt"); // Чтение строк из файла
            MyArrayList<string> tags = new MyArrayList<string>();// Создание динамического массива для хранения тегов
            foreach (string line in lines)
            {
                ExtractTagsFromLine(line.Trim(), tags); // Извлечение тегов из каждой строки
            }

            Console.WriteLine("Все найденные теги:");
            foreach (string tag in tags)
            {
                Console.WriteLine(tag);
            }
            Console.WriteLine($"\nВсего найдено тегов: {tags.Size()}");
            RemoveDuplicateTags(tags);

            Console.WriteLine("\nУникальные теги после удаления дубликатов:");
            foreach (string tag in tags)
            {
                Console.WriteLine(tag);
            }
            Console.WriteLine($"\nУникальных тегов: {tags.Size()}");

            SaveTagsToFile("output.txt", tags);

            Console.WriteLine("\nРезультат сохранен в файл output.txt");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Ошибка: Файл input.txt не найден.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void ExtractTagsFromLine(string line, MyArrayList<string> tags)
    {
        int i = 0;
        while (i < line.Length)
        {
            if (line[i] == '<')
            {
                int start = i;
                i++;

                if (i < line.Length && line[i] == '/')
                {
                    i++;
                }

                if (i < line.Length && char.IsLetter(line[i]))
                {
                    while (i < line.Length && line[i] != '>')
                    { 
                        if (!char.IsLetterOrDigit(line[i]))  // Проверяем, что символы валидные (буквы или цифры)
                        {
                            break; // Невалидный тег
                        }
                        i++;
                    }


                    if (i < line.Length && line[i] == '>')  // Если нашли закрывающую скобку
                    {
                        string tag = line.Substring(start, i - start + 1); // Извлекаем полный тег со скобками
                        tags.Add(tag);
                    }
                }
            }
            i++;
        }
    }


    static void RemoveDuplicateTags(MyArrayList<string> tags)   // Метод для удаления дубликатов тегов (без учета регистра и символа /)
    {  
        MyArrayList<string> uniqueTags = new MyArrayList<string>(); // Создаем новый список для уникальных тегов

        for (int i = 0; i < tags.Size(); i++)
        {
            string currentTag = tags.Get(i);
            string normalizedTag = NormalizeTag(currentTag);
            bool isDuplicate = false;

            for (int j = 0; j < uniqueTags.Size(); j++) // Проверяем, есть ли такой тег уже в уникальных
            {
                string uniqueTag = uniqueTags.Get(j);
                string normalizedUniqueTag = NormalizeTag(uniqueTag);

                if (normalizedTag == normalizedUniqueTag)
                {
                    isDuplicate = true;
                    break;
                }
            }


            if (!isDuplicate)
            {
                uniqueTags.Add(currentTag);
            }
        }

        
        tags.Clear(); // Очищаем исходный список и добавляем уникальные теги
        for (int i = 0; i < uniqueTags.Size(); i++)
        {
            tags.Add(uniqueTags.Get(i));
        }
    }

    
    static string NormalizeTag(string tag) // Метод для нормализации тега (приведение к нижнему регистру и удаление /)
    {
        if (string.IsNullOrEmpty(tag) || tag.Length < 3)
            return tag;

        
        int startIndex = 1; // Начинаем со второго символа (после <)

        
        if (tag[1] == '/') // Пропускаем / если есть
        {
            startIndex = 2;
        }

        
        string content = tag.Substring(startIndex, tag.Length - startIndex - 1); // Извлекаем содержимое тега без <, > и возможного /


        return content.ToLower(); // Приводим к нижнему регистру
    }


    static void SaveTagsToFile(string filename, MyArrayList<string> tags) // Метод для сохранения тегов в файл
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            for (int i = 0; i < tags.Size(); i++)
            {
                writer.WriteLine(tags.Get(i));
            }
        }
    }
}
public class MyArrayList<T> : IEnumerable<T>
{
    private T[] elementData;
    private int size;

    // Конструкторы
    public MyArrayList()
    {
        elementData = new T[0];
        size = 0;
    }

    public MyArrayList(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        size = array.Length;
        elementData = new T[size];
        Array.Copy(array, elementData, size);
    }

    public MyArrayList(int capacity)
    {
        if (capacity < 0)
            throw new ArgumentOutOfRangeException(nameof(capacity), "Емкость не может быть отрицательной");

        elementData = new T[capacity];
        size = 0;
    }

    // Основные методы
    public int Count => size;

    public void Add(T item)
    {
        EnsureCapacity(size + 1);
        elementData[size] = item;
        size++;
    }

    public void AddAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        EnsureCapacity(size + array.Length);
        Array.Copy(array, 0, elementData, size, array.Length);
        size += array.Length;
    }

    public void Clear()
    {
        Array.Clear(elementData, 0, size);
        size = 0;
    }

    public bool Contains(T item)
    {
        return IndexOf(item) >= 0;
    }

    public bool ContainsAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        foreach (var item in array)
        {
            if (!Contains(item))
                return false;
        }
        return true;
    }

    public bool IsEmpty()
    {
        return size == 0;
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index >= 0)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }

    public int RemoveAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        int removedCount = 0;
        for (int i = size - 1; i >= 0; i--)
        {
            if (Array.IndexOf(array, elementData[i]) >= 0)
            {
                RemoveAt(i);
                removedCount++;
            }
        }
        return removedCount;
    }

    public int RetainAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        int retainedCount = 0;
        for (int i = size - 1; i >= 0; i--)
        {
            if (Array.IndexOf(array, elementData[i]) < 0)
            {
                RemoveAt(i);
            }
            else
            {
                retainedCount++;
            }
        }
        return retainedCount;
    }

    public int Size()
    {
        return size;
    }

    public T[] ToArray()
    {
        T[] result = new T[size];
        Array.Copy(elementData, result, size);
        return result;
    }

    public T[] ToArray(T[] array)
    {
        if (array == null)
            return ToArray();

        if (array.Length < size)
        {
            Array.Copy(elementData, array, size);
            return array;
        }
        else
        {
            Array.Copy(elementData, array, size);
            if (array.Length > size)
                array[size] = default;
            return array;
        }
    }

    public void Add(int index, T item)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        EnsureCapacity(size + 1);

        if (index < size)
        {
            Array.Copy(elementData, index, elementData, index + 1, size - index);
        }

        elementData[index] = item;
        size++;
    }

    public void AddAll(int index, T[] array)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        if (array.Length == 0)
            return;

        EnsureCapacity(size + array.Length);

        if (index < size)
        {
            Array.Copy(elementData, index, elementData, index + array.Length, size - index);
        }

        Array.Copy(array, 0, elementData, index, array.Length);
        size += array.Length;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        return elementData[index];
    }

    public T this[int index]
    {
        get => Get(index);
        set => Set(index, value);
    }

    public int IndexOf(T item)
    {
        for (int i = 0; i < size; i++)
        {
            if (Equals(elementData[i], item))
                return i;
        }
        return -1;
    }

    public int LastIndexOf(T item)
    {
        for (int i = size - 1; i >= 0; i--)
        {
            if (Equals(elementData[i], item))
                return i;
        }
        return -1;
    }

    public T RemoveAt(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T removedItem = elementData[index];

        int numToMove = size - index - 1;
        if (numToMove > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numToMove);
        }

        elementData[size - 1] = default;
        size--;

        return removedItem;
    }

    public T Set(int index, T item)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T oldValue = elementData[index];
        elementData[index] = item;
        return oldValue;
    }

    public MyArrayList<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex > size)
            throw new ArgumentOutOfRangeException(nameof(fromIndex), "Начальный индекс вне допустимого диапазона");

        if (toIndex < fromIndex || toIndex > size)
            throw new ArgumentOutOfRangeException(nameof(toIndex), "Конечный индекс вне допустимого диапазона");

        int newSize = toIndex - fromIndex;
        MyArrayList<T> subList = new MyArrayList<T>(newSize);

        for (int i = fromIndex; i < toIndex; i++)
        {
            subList.Add(elementData[i]);
        }

        return subList;
    }

    private void EnsureCapacity(int minCapacity)
    {
        if (elementData.Length < minCapacity)
        {
            int newCapacity = elementData.Length == 0 ? 4 : (int)(elementData.Length * 1.5) + 1;
            if (newCapacity < minCapacity)
                newCapacity = minCapacity;

            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, newArray, size);
            elementData = newArray;
        }
    }

    public int Capacity => elementData.Length;

    // Реализация интерфейса IEnumerable<T>
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < size; i++)
        {
            yield return elementData[i];
        }
    }

    // Реализация интерфейса IEnumerable (явная реализация)
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    // Дополнительные методы
    public void TrimExcess()
    {
        if (size < elementData.Length * 0.9)
        {
            T[] newArray = new T[size];
            Array.Copy(elementData, newArray, size);
            elementData = newArray;
        }
    }

    public void Push(T item)
    {
        EnsureCapacity(size + 1);
        elementData[size++] = item;
    }

    public T Pop()
    {
        if (size == 0)
            throw new InvalidOperationException("Список пуст");

        T item = elementData[--size];
        elementData[size] = default;
        return item;
    }
}