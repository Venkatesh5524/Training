// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Finds anagrams in a word list and sorts them by the number of words in each group.
// ------------------------------------------------------------------------------------------------

using System.Diagnostics;
using static System.Console;

#region class Program -----------------------------------------------------------------------------
class Program {
   #region Methods --------------------------------------------------
   /// <summary>Groups anagrams and displays them in descending order of group size</summary>
   static void Main () {
      Stopwatch timer = Stopwatch.StartNew ();
      var words = File.ReadLines ("words.txt");
      var anagrams = words.GroupBy (a => new string ([.. a.Order ()]))
                          .Select (a => (Count: a.Count (), Words: a)).Where (a => a.Count > 1)
                          .OrderByDescending (a => a.Count);
      foreach (var (Count, Words) in anagrams) WriteLine ($"{Count} {string.Join (" ", Words)}");
      timer.Stop ();
      WriteLine ($"Time taken: {timer.Elapsed}");
   }
   #endregion
}
#endregion