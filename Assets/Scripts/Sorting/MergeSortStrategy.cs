using System;
using System.Collections.Generic;
using UnityEngine;

public class MergeSortStrategy<T> : ISortStrategy<T>
{
    public IComparer<T> comparer = Comparer<T>.Default;

    public MergeSortStrategy(IComparer<T> comparer)
    {
        this.comparer = comparer;
    }

    public MergeSortStrategy()
    {
    }

    public void Sorting(T[] values)
    {
        MergeSort(values, 0, values.Length-1);
    }

    private void MergeSort(T[] values, int start, int end)
    {
        if(start < end)
        {
            int middle = (end + start) / 2;
            MergeSort(values, start, middle);
            MergeSort(values, middle + 1, end);
            Merge(values, start, middle ,end);
        }
    }

    private void Merge(T[] values, int start, int middle, int end)
    {
        var leftList = new List<T>();
        var rightList = new List<T>();

        for (int i = start; i < middle + 1; i++)
        {
            leftList.Add(values[i]);
        }

        for (int i = middle + 1; i <= end; i++)
        {
            rightList.Add(values[i]);
        }

        for (int i = start; i <= end; i++)
        {
            if (leftList.Count > 0 && rightList.Count > 0)
            {
                if (comparer.Compare(leftList[0], rightList[0]) > 0)
                {
                    values[i] = rightList[0];
                    rightList.RemoveAt(0);
                }
                else
                {
                    values[i] = leftList[0];
                    leftList.RemoveAt(0);
                }
            }
            else if (leftList.Count == 0)
            {
                values[i] = rightList[0];
                rightList.RemoveAt(0);
            }
            else
            {
                values[i] = leftList[0];
                leftList.RemoveAt(0);
            }
        }
    }
}
