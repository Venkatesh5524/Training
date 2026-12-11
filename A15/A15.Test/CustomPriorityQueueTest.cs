// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// CustomPriorityQueueTests.cs
// Tests the custom priority queue implementation.
// ------------------------------------------------------------------------------------------------

using PriorityQueue;

#region class CustomPriorityQueueTest -------------------------------------------------------------
[TestClass]
public sealed class CustomPriorityQueueTest {
   #region Constructor ----------------------------------------------
   public CustomPriorityQueueTest () => queue = new ();
   #endregion

   #region Tests ----------------------------------------------------
   [TestMethod]
   public void TestEmptyDequeue () {
      queue.Clear ();
      Assert.ThrowsExactly<InvalidOperationException> (() => queue.Dequeue ());
      Assert.IsTrue (queue.IsEmpty);
      queue.Enqueue (45);
      Assert.IsFalse (queue.IsEmpty);
      queue.Dequeue ();
      Assert.IsTrue (queue.IsEmpty);
   }

   [TestMethod]
   public void TestEnqueueDequeue () {
      queue.Clear ();
      List<int> nums = [85, 42, 96, 27, 42, 18, 74, 9, 51, 33];
      nums.ForEach (queue.Enqueue);
      nums.Sort ();
      int idx = 0, count = nums.Count;
      while (!queue.IsEmpty) {
         Assert.AreEqual (count--, queue.Count);
         Assert.AreEqual (nums[idx++], queue.Dequeue ());
      }
   }

   [TestMethod]
   public void TestRandom () {
      queue.Clear ();
      Random random = new ();
      List<int> nums = [];
      for (int i = 0, n = 0; i < 10; i++) {
         n = random.Next (100);
         queue.Enqueue (n);
         nums.Add (n);
      }
      nums.Sort ();
      int idx = 0;
      while (!queue.IsEmpty) Assert.AreEqual (nums[idx++], queue.Dequeue ());
   }
   #endregion

   #region Private data ---------------------------------------------
   CustomPriorityQueue<int> queue;
   #endregion
}
#endregion