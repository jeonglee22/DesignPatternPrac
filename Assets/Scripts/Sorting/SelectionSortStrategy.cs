using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class SelectionSortStrategy<T> : ISortStrategy<T>
{
    public IComparer<T> comparer = Comparer<T>.Default;

    public SelectionSortStrategy(IComparer<T> comparer)
    {
        this.comparer = comparer;
    }

    public SelectionSortStrategy()
    {
    }

    public void Sorting(T[] values)
    {
        for (int i = 0; i < values.Length - 1; i++)
        {
            var minPos = i;
            for (int j = i + 1; j < values.Length; j++)
            {
                if (comparer.Compare(values[minPos], values[j]) > 0)
                    minPos = j;
            }
            
            T temp = values[minPos];
            values[minPos] = values[i];
            values[i] = temp;
        }
    }
}
