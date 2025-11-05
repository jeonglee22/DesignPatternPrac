using System.Collections.Generic;
using UnityEngine;

public interface ISortStrategy<T>
{
    public void Sorting(T[] values);
}
