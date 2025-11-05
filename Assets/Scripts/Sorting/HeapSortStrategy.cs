using System;
using System.Collections.Generic;
using UnityEngine;

public class HeapSortStrategy<T> : ISortStrategy<T>
{
    public IComparer<T> comparer = Comparer<T>.Default;

    public HeapSortStrategy(IComparer<T> comparer)
    {
        this.comparer = comparer;
    }

    public HeapSortStrategy()
    {
    }

    public void Sorting(T[] values)
    {
        var heap = new List<T>();

        for (int i = 0; i < values.Length; i++)
        {
            HeapifyUp(heap, values[i]);
        }

        for (int i = values.Length-1; i >= 0; i--)
        {
            var maxValue = heap[0];
            values[i] = maxValue;
            heap[0] = heap[i];

            HeapifyDown(heap, i+1);
        }
    }

    private void HeapifyUp(List<T> heap, T t)
    {
        heap.Add(t);

        int index = heap.Count - 1;
        while (index > 0)
        {
            var parent = (index - 1) / 2;
            if (parent < 0)
                break;

            if (comparer.Compare(heap[parent], heap[index]) < 0)
            {
                T temp = heap[parent];
                heap[parent] = heap[index];
                heap[index] = temp;
            }

            index = parent;
        }
    }
    
    private void HeapifyDown(List<T> heap, int size)
    {
        int index = 0;

        while (index < size)
        {
            var leftChild = index * 2 + 1;
            var rightChild = index * 2 + 2;

            int largest = index;

            if (leftChild < size && comparer.Compare(heap[largest], heap[leftChild]) < 0)
            {
                largest = leftChild;
            }

            if (rightChild < size && comparer.Compare(heap[largest], heap[rightChild]) < 0)
            {
                largest = rightChild;
            }

            if (largest != index)
            {
                T temp = heap[largest];
                heap[largest] = heap[index];
                heap[index] = temp;
                index = largest;
            }
            else
            {
                break;
            }
        }
    }
}
