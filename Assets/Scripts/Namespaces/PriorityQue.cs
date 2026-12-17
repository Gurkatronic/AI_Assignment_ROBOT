using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PriorityQue<T>
{
    public int Count => list.Count;
    List<(T item, int value)> list = new();

    public void Enqueue(T item, int value) {

        list.Add((item, value));

        int topIndex = Count - 1;

        while (topIndex > 0 && list[(topIndex - 1) / 2].value > list[topIndex].value) {
            (T temp, int tempValue) = list[topIndex];
            list[topIndex] = list[(topIndex - 1) / 2];
            list[(topIndex - 1) / 2] = (temp, tempValue);

            topIndex = (topIndex - 1) / 2;

        }
    }

    public T Dequeue() {
        T temp = list[0].item;
        (T tempItem, int tempValue) lastNode = list[Count - 1];
        list.RemoveAt(Count - 1);

        if (Count > 0) {
            list[0] = lastNode;

            int index = 0;

            while (true) {
                int leftChild = (2 * index) + 1;
                int rightChild = (2 * index) + 2;
                int smallest = index;

                if (leftChild < Count && list[leftChild].value < list[smallest].value) {
                    smallest = leftChild;
                }
                if (rightChild < Count && list[rightChild].value < list[smallest].value) {
                    smallest = rightChild;
                }
                if (smallest == index) {
                    break;
                }

                (T item, int value) swapTemp = list[index];
                list[index] = list[smallest];
                list[smallest] = swapTemp;
                index = smallest;
            }
        }

        return temp;
    }

    public int PeekValue() {
        return list[0].value;
    }

    public T PeekItem() {
        return list[0].item;
    }
}

