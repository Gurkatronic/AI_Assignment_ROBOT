using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PriorityQue<T>
{
    public int Count => list.Count;
    private readonly List<(T, int prio)> list = new();

    public void Enqueue(T item, int prioValue) {
        list.Add((item, prioValue));
        int index = Count - 1;

        while(index > 0) {
            int parentIndex = (index - 1) / 2;
            if (list[parentIndex] <= item)
        }
    }
}
