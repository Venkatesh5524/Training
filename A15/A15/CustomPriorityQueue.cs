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
   #region Constructor ----------------------------------------------
   public CustomPriorityQueue () => mData = [];
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Returns true if the queue is empty</summary>
   public bool IsEmpty => Count == 0;

   /// <summary>Returns the number of elements in the queue</summary>
   public int Count => mData.Count;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Clears all elements from the queue</summary>
   public void Clear () => mData.Clear ();

   /// <summary>Adds an element to the priority queue</summary>
   public void Enqueue (T value) {
      mData.Add (value);
      SiftUp (Count - 1);
   }

   /// <summary>Removes and returns the minimum element</summary>
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("Queue is empty");
      T min = mData[0];
      mData[0] = mData[Count - 1];
      mData.RemoveAt (Count - 1);
      SiftDown (0);
      return min;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Moves the element up to maintain the heap property
   void SiftUp (int pos) {
      if (pos == 0) return;
      int parent = (pos - 1) / 2;
      if (mData[parent].CompareTo (mData[pos]) < 0) return;
      else {
         (mData[parent], mData[pos]) = (mData[pos], mData[parent]);
         SiftUp (parent);
      }
   }

   // Moves the element down to maintain the heap property
   void SiftDown (int pos) {
      int child = pos * 2 + 1;
      if (child > Count - 1) return;
      if (child < Count - 1 && mData[child + 1].CompareTo (mData[child]) < 0) child++;
      if (mData[pos].CompareTo (mData[child]) <= 0) return;
      else {
         (mData[child], mData[pos]) = (mData[pos], mData[child]);
         SiftDown (child);
      }
   }
   #endregion

   #region Private data ---------------------------------------------
   List<T> mData;
   #endregion
}
#endregion