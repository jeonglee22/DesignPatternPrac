using System.Collections.Generic;
using UnityEngine;

public class InsertionSortStrategy<T> : ISortStrategy<T>
{
    public IComparer<T> comparer = Comparer<T>.Default;

    public InsertionSortStrategy(IComparer<T> comparer)
    {
        this.comparer = comparer;
    }

    public InsertionSortStrategy()
    {
    }

    public void Sorting(T[] values)
    {
        for (int i = 1; i < values.Length; i++)
        {
            int pos = i;
            
            while(pos > 0)
            {
                if (comparer.Compare(values[pos], values[pos - 1]) > 0)
                    break;
                
                T temp = values[pos];
                values[pos] = values[pos - 1];
                values[pos - 1] = temp;
                pos--;
            }
        }
    }
}
