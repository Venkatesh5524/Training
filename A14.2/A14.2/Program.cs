// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Implements a console-based Wordle game with interactive gameplay and automated testing
// ------------------------------------------------------------------------------------------------

namespace Wordle;

using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using static System.Console;
using static System.ConsoleColor;

#region class WordleGame --------------------------------------------------------------------------
/// <summary>Handles game logic, user input, board display, game state, and test output generation</summary>
public class WordleGame {
   #region Constructor ----------------------------------------------
   /// <summary>Loads the dictionary and puzzle words from embedded resources and selects a random secret word</summary>
   public WordleGame () {
      mDict = LoadStrings ("dict-5.txt");
      mWord = SelectWord (LoadStrings ("puzzle-5.txt"));
   }
   #endregion

   #region Properties -----------------------------------------------
   /// <summary>Gets or sets the test mode flag</summary>
   public bool IsTest { get; set; } = false;
   /// <summary>Gets or sets the secret word used in the game</summary>
   public string SecretWord { get => mWord; set => mWord = value; }

   // Check if the game is over
   bool GameOver => mSucceeded || mFailed || (mLength == mIndex && IsTest);
   #endregion

   #region Methods --------------------------------------------------
   [ExcludeFromCodeCoverage]
   /// <summary>Public interface routine to run the game</summary>
   public void Run () {
      mWindowWidth = WindowWidth;
      ClearScreen ();
      DisplayBoard ();
      while (!GameOver) {
         ConsoleKey key = ReadKey (true).Key;
         UpdateGameState (key);
         DisplayBoard ();
      }
      PrintResult ();
   }

   /// <summary>Simulates gameplay using predefined inputs and writes the game output to a text file</summary>
   public void RunTest (string[] words, ConsoleKey key, string fileName) {
      mFileName = Path.Combine (mFilePath, fileName);
      if (File.Exists (mFileName)) File.Delete (mFileName);
      mLength = words.Sum (word => word.Length);
      mWindowWidth = 0;
      DisplayBoard ();
      foreach (string word in words) {
         foreach (char c in word) {
            UpdateGameState ((ConsoleKey)c);
            DisplayBoard ();
            mIndex++;
         }
         UpdateGameState (key);
      }
      DisplayBoard ();
      PrintResult ();
   }
   #endregion

   #region Implementation -------------------------------------------
   [ExcludeFromCodeCoverage]
   // Set up suitable colors and clear the screen
   void ClearScreen () {
      BackgroundColor = Black;
      Clear ();
      GRIDX = mWindowWidth / 2 - 7;
      KBDX = mWindowWidth / 2 - 16;
      CursorVisible = false;
      OutputEncoding = System.Text.Encoding.Unicode;
   }


   // Select a word at random
   string SelectWord (string[] words) => words[new Random ().Next (words.Length)];

   // Display the current state of the board
   void DisplayBoard () {
      // First, display the game state
      for (int y = 0; y < 6; y++)
         for (int x = 0; x < 5; x++) {
            char ch = mGuess[y][x];
            ConsoleColor color = Gray;
            if (y < mY) {
               color = DarkGray;
               if (mWord[x] == ch) color = Green;
               else if (mWord.Contains (ch)) color = Blue;
            }
            if (ch == ' ') ch = '\u00b7';
            if (x == mX && y == mY) ch = '\u25cc';
            Put (x * 3 + GRIDX, y * 2 + GRIDY, color, ch);
         }

      // Then, add the 'keyboard hint display' - this shows the keys
      // that we've already used along with some color codes
      Put (KBDX, KBDY - 2, Gray, new string ('_', 31));
      string recent = mY == 0 ? "     " : mGuess[mY - 1];
      for (int i = 0; i < 26; i++) {
         int x = i % 7, y = i / 7;
         char ch = (char)('A' + i);
         ConsoleColor color = White;                                 // Not yet used
         if (mGuess.Take (mY).Any (a => a.Contains (ch))) color = DarkGray;    // Already used
         if (recent.Contains (ch) && mWord.Contains (ch)) {
            color = Blue;     // Used in an incorrect position in the recent guess
            int a = recent.IndexOf (ch), b = mWord.IndexOf (ch);
            if (a == b) color = Green;
         }
         Put (x * 5 + KBDX, y * 1 + KBDY, color, ch);
      }

      // If the user has recently typed in a word that is not in the
      // dictionary, display that
      string error = (mBadWord != "") ? $"{mBadWord} is not a word" : new string (' ', 20);
      if (!IsTest || mBadWord != "") Put (mWindowWidth / 2 - 10, RESULTY + 1, Yellow, error);
   }

   // Update the game-state based on the key the user pressed
   void UpdateGameState (ConsoleKey key) {
      mBadWord = "";
      if (key is ConsoleKey.LeftArrow or ConsoleKey.Backspace && mX > 0) {
         // First, handle left / backspace to erase the last character
         Set (--mX, mY, ' ');
         return;
      }
      if (key is ConsoleKey.Enter && mX == 5) {
         // Handle the Enter key to submit a new word
         // First, if the current word is not in the dictionar, don't
         // accept it
         if (!mDict.Contains (mGuess[mY])) {
            mBadWord = mGuess[mY];
            return;
         }
         mX = 0;
         if (mGuess[mY++] == mWord) { mSucceeded = true; } else if (mY == 6) mFailed = true;
         return;
      }
      char ch = char.ToUpper ((char)key);
      if (ch is >= 'A' and <= 'Z' && mX < 5) {
         // Handle letter keys to input a new character
         Set (mX++, mY, ch);
         return;
      }

      // Set a particular character of a particular guess string
      void Set (int x, int y, char ch) {
         var array = mGuess[y].ToCharArray ();
         array[x] = ch;
         mGuess[y] = new string (array);
      }
   }

   // Print the final result
   void PrintResult () {
      Put (KBDX, RESULTY, Gray, new string ('_', 31));
      if (mSucceeded)
         Put (mWindowWidth / 2 - 15, RESULTY + 2, Green, $"You found the word in {mY} tries");
      if (mFailed)
         Put (mWindowWidth / 2 - 13, RESULTY + 2, Yellow, $"Sorry - the word was {mWord}");
      if (!IsTest) {
         Put (mWindowWidth / 2 - 11, RESULTY + 4, White, "Press any key to quit");
         ReadKey ();
         WriteLine ();
      }
   }

   // Displays the given data at the specified console position or redirects it to the output file in test mode
   void Put (int x, int y, ConsoleColor color, object data) {
      if (IsTest && GameOver) WriteOutput (data, color, y);
      if (!IsTest) {
         CursorLeft = x; CursorTop = y; ForegroundColor = color;
         Write (data);
         ResetColor ();
      }
   }

   // Appends formatted data to the output file, moving to a new line when the row changes
   void WriteOutput (object data, ConsoleColor color, int currRow) {
      using var writer = new StreamWriter (mFileName, true);
      if (mRow != currRow) {
         writer.WriteLine ();
         mRow = currRow;
      }
      writer.Write (UpdateColor (data, color));
   }

   // Formats the data with different symbols based on the specified console color.
   string UpdateColor (object data, ConsoleColor color) => color switch {
      Green => $"{{{data}}}",
      Yellow or Blue => $"[{data}]",
      DarkGray => $"({data})",
      _ => $" {data} ",
   };

   // Helper routine to load strings from a assembly-manifest resource file
   string[] LoadStrings (string file) {
      using var stream = Assembly.GetExecutingAssembly ().GetManifestResourceStream ($"Wordle.data.{file}")
                         ?? throw new FileNotFoundException ("Resource file not found");
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ().Split ('\n');
   }
   #endregion

   #region Private data ---------------------------------------------
   string[] mDict;   // The dictionary of all possible words
   string mWord;     // The word the computer has selected
   string[] mGuess = { "     ", "     ", "     ", "     ", "     ", "     " };   // The 6 guesses of the user
   int mY = 0;       // The word we're typing into now
   int mX = 0;       // The letter within that word we're typing in
   string mBadWord = "";  // This is set if the user types in a word not in the dictionary
   string mFilePath = Path.GetFullPath (@"..\..\..\..\A14.2.Test\", AppContext.BaseDirectory);
   string mFileName = "";
   int mWindowWidth = 0, mLength = 0, mIndex = 0, mRow = 0;
   int GRIDX = 3, GRIDY = 1, KBDX = 3, KBDY = 14, RESULTY = 18;
   bool mSucceeded;     // User succeeded in guessing the word
   bool mFailed;        // User failed to guess the word
   #endregion
}
#endregion

#region class Program -----------------------------------------------------------------------------
[ExcludeFromCodeCoverage]
/// <summary>Initializes the game and executes normal gameplay</summary>
class Program {
   #region Methods --------------------------------------------------
   static void Main () {
      WordleGame wordle = new ();
      wordle.Run ();
   }
   #endregion
}
#endregion