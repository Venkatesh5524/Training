// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTests.cs
// Validates Wordle gameplay scenarios by comparing generated output files with reference files
// ------------------------------------------------------------------------------------------------

using System.Diagnostics;
using Wordle;

#region class WordleTests -------------------------------------------------------------------------
[TestClass]
public sealed class WordleTests {
   #region Tests ----------------------------------------------------
   [TestMethod]
   public void TestGameWin () {
      WordleGame wordleGame = new () {
         IsTest = true,
         SecretWord = "PUPPY"
      };
      wordleGame.RunTest (["APPLE", "PAPER", "PUPPY"], ConsoleKey.Enter, "Output_1.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_1.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_1.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   [TestMethod]
   public void TestGameLoss () {
      WordleGame wordleGame = new () {
         IsTest = true,
         SecretWord = "TRAIN"
      };
      wordleGame.RunTest (["BREAD", "CLOUD", "PLANT", "GRAPE", "SMILE", "START"], ConsoleKey.Enter, "Output_2.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_2.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_2.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   [TestMethod]
   public void TestBackspace () {
      WordleGame wordleGame = new () {
         IsTest = true,
         SecretWord = "TRAIN"
      };
      wordleGame.RunTest (["TOWEL", ""], ConsoleKey.Backspace, "Output_3.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_3.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_3.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }

   [TestMethod]
   public void TestInvalidWord () {
      WordleGame wordleGame = new () {
         IsTest = true,
         SecretWord = "TRAIN"
      };
      wordleGame.RunTest (["BREAD", "PLANT", "SMILE", "SAAAA"], ConsoleKey.Enter, "Output_4.txt");
      string outputFile = Path.Combine (mOutputFilePath, "Output_4.txt");
      string referenceFile = Path.Combine (mReferenceFilePath, "Test_Reference_4.txt");
      Assert.IsTrue (CheckTextFilesEqual (referenceFile, outputFile));
      File.Delete (outputFile);
   }
   #endregion

   #region Implementation -------------------------------------------
   // Returns true if both files are equal, else opens WinMerge to show the difference
   bool CheckTextFilesEqual (string reference, string output) {
      if (File.Exists (reference) && File.ReadAllText (reference) == File.ReadAllText (output))
         return true;
      Process.Start (@"C:\Program Files\WinMerge\WinMergeU.exe", $"\"{reference}\" \"{output}\"")?
                                                                                   .WaitForExit ();
      return false;
   }
   #endregion

   #region Private data ---------------------------------------------
   string mReferenceFilePath = Path.GetFullPath (@"..\..\..\Test_Reference", AppContext.BaseDirectory);
   string mOutputFilePath = Path.GetFullPath (@"..\..\..\", AppContext.BaseDirectory);
   #endregion
}
#endregion