using System.Collections.Generic;
using UnityEngine;

public class BubbleSortStrategy<T> : ISortStrategy<T>
{
    public IComparer<T> comparer = Comparer<T>.Default;

    public BubbleSortStrategy(IComparer<T> comparer)
    {
        this.comparer = comparer;
    }

    public BubbleSortStrategy()
    {
    }

    public void Sorting(T[] values)
    {
        for (int i = 0; i < values.Length-1; i++)
        {
            for (int j = 0; j < values.Length - i - 1; j++)
            {
                if (comparer.Compare(values[j], values[j+1]) > 0)
                {
                    T temp = values[j];
                    values[j] = values[j + 1];
                    values[j + 1] = temp;
                }
            }
        }
    }
}
