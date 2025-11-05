using System;
using System.Collections.Generic;
using UnityEngine;

public class QuickSortStrategy<T> : ISortStrategy<T>
{
    public IComparer<T> comparer = Comparer<T>.Default;

    public QuickSortStrategy(IComparer<T> comparer)
    {
        this.comparer = comparer;
    }

    public QuickSortStrategy()
    {
    }

    public void Sorting(T[] values)
    {
        QuickSort(values, 0, values.Length-1);
    }

    private void QuickSort(T[] values, int start, int end)
    {
        if(start < end)
        {
            var index = MovingPivot(values, start, end);
            QuickSort(values, start, index - 1);
            QuickSort(values, index + 1, end);
        }
    }

    private int MovingPivot(T[] values, int start, int end)
    {
        T pivot = values[end];
        int last = end - 1;
        while (start <= last)
        {
            if (comparer.Compare(values[start], pivot) > 0)
            {
                T high = values[last];
                values[last] = values[start];
                values[start] = high;
                last--;
            }
            else
            {
                start++;
            }
        }

        T temp = values[end];
        values[end] = values[start];
        values[start] = temp;

        return start;
    }
}
