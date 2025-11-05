using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SortContext<T> : ISortContext<T>
{
    private ISortStrategy<T> sortStrategy;

    public void SetStrategy(ISortStrategy<T> sortStrategy)
    {
        this.sortStrategy = sortStrategy;
    }

    public void Sort(T[] values)
    {
        sortStrategy.Sorting(values);
    }
}
