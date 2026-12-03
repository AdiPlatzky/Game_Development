using System.Collections.Generic;

namespace Garden.Core
{
    /// <summary>Binary min-heap used as the A* open list (.NET in Unity has no PriorityQueue).</summary>
    public sealed class MinHeap
    {
        private readonly List<KeyValuePair<float, int>> items = new List<KeyValuePair<float, int>>();

        public int Count => items.Count;

        public void Push(float priority, int value)
        {
            items.Add(new KeyValuePair<float, int>(priority, value));
            SiftUp(items.Count - 1);
        }

        /// <summary>Removes and returns the value with the smallest priority.</summary>
        public int Pop()
        {
            int top = items[0].Value;
            int last = items.Count - 1;
            items[0] = items[last];
            items.RemoveAt(last);
            if (items.Count > 0)
                SiftDown(0);
            return top;
        }

        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (items[parent].Key <= items[index].Key)
                    return;
                Swap(parent, index);
                index = parent;
            }
        }

        private void SiftDown(int index)
        {
            while (true)
            {
                int left = index * 2 + 1;
                int right = left + 1;
                int smallest = index;
                if (left < items.Count && items[left].Key < items[smallest].Key)
                    smallest = left;
                if (right < items.Count && items[right].Key < items[smallest].Key)
                    smallest = right;
                if (smallest == index)
                    return;
                Swap(smallest, index);
                index = smallest;
            }
        }

        private void Swap(int a, int b)
        {
            KeyValuePair<float, int> temp = items[a];
            items[a] = items[b];
            items[b] = temp;
        }
    }
}
