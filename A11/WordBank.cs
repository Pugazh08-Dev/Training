// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordBank.cs
// Loads possible secret words and all valid words.
// ------------------------------------------------------------------------------------------------
using System.Reflection;

/// <summary>Provides secret words and validates guessed words.</summary>
class WordBank {
   #region Constructors ---------------------------------------------
   /// <summary>Load secret words and valid words from embedded resources.</summary>
   public WordBank () {
      mSecretWords = ReadWords (sSecretWordsResource);
      mValidWords = [.. ReadWords (sValidWordsResource), .. mSecretWords];
   }
   #endregion

   #region Methods --------------------------------------------------
   public string GetRandomSecretWord () => mSecretWords[Random.Shared.Next (mSecretWords.Length)];
   public bool IsValidWord (string word) => mValidWords.Contains (word);
   #endregion

   #region Implementation -------------------------------------------
   static string[] ReadWords (string fileName) {
      string resourceName = Assembly.GetExecutingAssembly ()
         .GetManifestResourceNames ()
         .FirstOrDefault (name => name.EndsWith (
            fileName, StringComparison.OrdinalIgnoreCase))
         ?? throw new FileNotFoundException ($"Resource not found: {fileName}");

      using Stream stream = Assembly.GetExecutingAssembly ()
         .GetManifestResourceStream (resourceName)!;

      using StreamReader reader = new (stream);

      return [.. reader.ReadToEnd ().Split (
      Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)];
   }   
   #endregion

   #region Constants ------------------------------------------------
   const string sSecretWordsResource = "guess.txt";
   const string sValidWordsResource = "Validate.txt";
   #endregion

   #region Private data ---------------------------------------------
   readonly string[] mSecretWords;
   readonly HashSet<string> mValidWords;
   #endregion
}