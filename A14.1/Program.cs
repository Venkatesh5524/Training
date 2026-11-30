// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Finds anagrams in a word list and sorts them by the number of words in each group.
// ------------------------------------------------------------------------------------------------

#region class Program -----------------------------------------------------------------------------
class Program {
   #region Methods --------------------------------------------------
   /// <summary>Groups anagrams and displays them in descending order of group size</summary>
   static void Main () {
      var words = File.ReadLines ("words.txt");
      var anagrams = words.GroupBy (a => string.Concat (a.Order ()))
                          .Select (a => (Count: a.Count (), Words: a)).Where (a => a.Count > 1)
                          .OrderByDescending (a => a.Count);
      foreach (var (count, anagram) in anagrams) Console.WriteLine ($"{count} {string.Join (" ", anagram)}");
   }
   #endregion
}
#endregion