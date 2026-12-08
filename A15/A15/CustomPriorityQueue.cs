// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// CustomPriorityQueueTests.cs
// Tests the custom priority queue implementation.
// ------------------------------------------------------------------------------------------------

namespace PriorityQueue;

#region class CustomPriorityQueue -----------------------------------------------------------------
public class CustomPriorityQueue<T> where T : IComparable<T> {
   #region Properties -----------------------------------------------
   /// <summary>Returns true if the queue is empty</summary>
   public bool IsEmpty => Count == 0;

   /// <summary>Returns the number of elements in the queue</summary>
   public int Count => mQueue.Count - 1;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds an element to the priority queue</summary>
   public void Enqueue (T value) {
      mQueue.Add (value);
      SiftUp (Count);
   }

   /// <summary>Removes and returns the minimum element</summary>
   public T Dequeue () {
      if (Count == 0) throw new InvalidOperationException ("Queue is empty");
      T min = mQueue[1];
      mQueue[1] = mQueue[^1];
      mQueue.RemoveAt (Count);
      SiftDown (1);
      return min;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Moves the element up to maintain the heap property
   void SiftUp (int pos) {
      if (pos == 1) return;
      int parent = pos / 2;
      if (mQueue[parent].CompareTo (mQueue[pos]) < 0) return;
      else {
         (mQueue[parent], mQueue[pos]) = (mQueue[pos], mQueue[parent]);
         SiftUp (pos / 2);
      }
   }

   // Moves the element down to maintain the heap property
   void SiftDown (int pos) {
      int child = pos * 2;
      if (child > Count) return;
      if (child < Count && mQueue[child + 1].CompareTo (mQueue[child]) < 0) ++child;
      if (mQueue[pos].CompareTo (mQueue[child]) <= 0) return;
      else {
         (mQueue[child], mQueue[pos]) = (mQueue[pos], mQueue[child]);
         SiftDown (child);
      }
   }
   #endregion

   #region Private data ---------------------------------------------
   List<T> mQueue = [default!];
   #endregion
}
#endregion