// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Wordle.cs
// Console implementation of the Wordle word guessing game
// ------------------------------------------------------------------------------------------------
using System.Text;
using static System.Console;

#region Class Wordle ------------------------------------------------------------------------------
///<summary>Console implementation of the Wordle word guessing game.</summary>
class Wordle {
   #region Constructors ---------------------------------------------
   public Wordle () {
      mWordBank = new ();
      mSecretWord = mWordBank.GetRandomSecretWord ();
      mSeperator = new (LINECHAR, BOARDWIDTH);
      mWindowWidth = WindowWidth;
   }
   #endregion

   #region Properties -----------------------------------------------
   public bool GameOver => mIsWon || mGuesses.Count == MAXGUESSES;
   static int BoardLeft => Math.Max (0, (WindowWidth - BOARDWIDTH) / 2);
   #endregion

   #region Methods --------------------------------------------------
   public void Run () {
      ClearScreen ();
      DisplayBoard ();
      while (!GameOver) {
         HandleKey (ReadKey (true));
         DisplayBoard ();
      }
      WaitForKey ();
   }
   #endregion

   #region Implementation -------------------------------------------
   static void ClearScreen () {
      OutputEncoding = Encoding.UTF8;
      CursorVisible = false;
      ResetColor ();
      Clear ();
   }

   void DisplayBoard () {
      if (WindowWidth != mWindowWidth) {
         Clear ();
         mWindowWidth = WindowWidth;
      }
      DrawGrid ();
      DrawLine (KEYBOARDTOP - 1);
      DrawKeyboard ();
      DisplayMessage ();
   }

   void DisplayMessage () {
      for (int row = MESSAGETOP; row < BOARDHEIGHT; row++)
         WriteAt (0, row, new string (' ', WindowWidth - 1));
      if (!GameOver) {
         if (mMessage != "") WriteCentered (MESSAGETOP + 1, mMessage, ConsoleColor.Yellow);
         return;
      }
      DrawLine (MESSAGETOP);
      string result = mIsWon
         ? $"You found the word in {mGuesses.Count} {(mGuesses.Count == 1 ? "try" : "tries")};"
         : $"Sorry - the word was {mSecretWord}";
      WriteCentered (MESSAGETOP + 1, result, mIsWon ? ConsoleColor.Green : ConsoleColor.Yellow);
      WriteCentered (MESSAGETOP + 3, "Press any key to quit.");
   }

   void DrawGrid () {
      for (int row = 0; row < MAXGUESSES; row++) {
         bool submitted = row < mGuesses.Count;
         string word = submitted ? mGuesses[row] : row == mGuesses.Count ? mCurrentGuess : "";
         ELetterState[] states = submitted ? GetLetterStates (word) : new ELetterState[WORDLENGTH];
         for (int col = 0; col < WORDLENGTH; col++) {
            char letter = col < word.Length ? word[col] :
               col == word.Length && !GameOver && !submitted ? NEXTCELL : EMPTYCELL;
            ConsoleColor color = submitted ? GetColor (states[col]) :
               word.Length > 0 || row == mGuesses.Count
               ? ConsoleColor.White : ConsoleColor.DarkGray;
            WriteAt (BoardLeft + GRIDLEFT + col * SPACING, 1 + row * SPACING, letter, color);
         }
      }
   }

   void DrawKeyboard () {
      var bestStates = new ELetterState[ALPHABETLENGTH];
      foreach (string guess in mGuesses) {
         ELetterState[] states = GetLetterStates (guess);
         for (int i = 0; i < WORDLENGTH; i++) {
            int index = guess[i] - 'A';
            bestStates[index] = (ELetterState)Math.Max ((int)bestStates[index], (int)states[i]);
         }
      }
      for (int i = 0; i < ALPHABETLENGTH; i++) {
         WriteAt (BoardLeft + 1 + i % KEYSPERROW * KEYSPACING, KEYBOARDTOP + i / KEYSPERROW,
            (char)('A' + i), GetColor (bestStates[i]));
      }
   }
   void DrawLine (int row) => WriteAt (BoardLeft, row, mSeperator, ConsoleColor.DarkGray);

   static ConsoleColor GetColor (ELetterState state) => state switch {
      ELetterState.Correct => ConsoleColor.Green,
      ELetterState.Present => ConsoleColor.Blue,
      ELetterState.Absent => ConsoleColor.DarkGray,
      _ => ConsoleColor.White
   };

   ELetterState[] GetLetterStates (string guess) {
      var states = new ELetterState[WORDLENGTH];
      var remaining = new int[ALPHABETLENGTH];
      for (int i = 0; i < WORDLENGTH; i++) {
         if (guess[i] == mSecretWord[i]) states[i] = ELetterState.Correct;
         else remaining[mSecretWord[i] - 'A']++;
      }
      for (int i = 0; i < WORDLENGTH; i++) {
         if (states[i] == ELetterState.Correct) continue;
         int index = guess[i] - 'A';
         states[i] = remaining[index] > 0 ? ELetterState.Present : ELetterState.Absent;
         if (remaining[index] > 0) remaining[index]--;
      }
      return states;
   }

   void HandleKey (ConsoleKeyInfo key) {
      mMessage = "";
      switch (key.Key) {
         case ConsoleKey.Enter:
            SubmitGuess ();
            break;
         case ConsoleKey.Backspace or ConsoleKey.LeftArrow:
            if (mCurrentGuess.Length > 0) mCurrentGuess = mCurrentGuess[..^1];
            break;
         default:
            char letter = char.ToUpper (key.KeyChar);
            if (letter is >= 'A' and <= 'Z' && mCurrentGuess.Length < WORDLENGTH)
               mCurrentGuess += letter;
            break;
      }
   }

   void SubmitGuess () {
      if (mCurrentGuess.Length != WORDLENGTH) return;
      if (!mWordBank.IsValidWord (mCurrentGuess)) {
         mMessage = $"{mCurrentGuess} is not a valid word.";
         return;
      }
      mGuesses.Add (mCurrentGuess);
      mIsWon = mCurrentGuess == mSecretWord;
      mCurrentGuess = "";
   }

   static void WaitForKey () {
      ReadKey (true);
      ResetColor ();
      SetCursorPosition (0, BOARDHEIGHT);
      CursorVisible = true;
   }

   void WriteAt (int column, int row, object value, ConsoleColor color = ConsoleColor.White) {
      SetCursorPosition (column, row);
      ForegroundColor = color;
      Write (value);
   }

   void WriteCentered (int row, string value, ConsoleColor color = ConsoleColor.White)
      => WriteAt (Math.Max (0, (WindowWidth - value.Length) / 2), row, value, color);
   #endregion

   #region Constants ------------------------------------------------
   const int WORDLENGTH = 5;
   const int MAXGUESSES = 6;
   const int BOARDWIDTH = 21;
   const int GRIDLEFT = 6;
   const int SPACING = 2;
   const int KEYBOARDTOP = 13;
   const int KEYSPERROW = 7;
   const int KEYSPACING = 3;
   const int MESSAGETOP = 17;
   const int BOARDHEIGHT = 22;
   const int ALPHABETLENGTH = 26;

   const char EMPTYCELL = '\u00b7';
   const char NEXTCELL = '\u25cc';
   const char LINECHAR = '\u2500';
   #endregion

   #region Private data ---------------------------------------------
   readonly WordBank mWordBank;
   readonly List<string> mGuesses = [];
   readonly string mSecretWord;
   readonly string mSeperator;

   string mCurrentGuess = "";
   string mMessage = "";
   bool mIsWon;
   int mWindowWidth;
   #endregion
}
#endregion

/// <summary> Represents the state of a guessed letter.</summary>
#region Enum ELetterState -------------------------------------------------------------------------
enum ELetterState {
   Unused, Absent, Present, Correct
}
#endregion