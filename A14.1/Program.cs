// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Finds all anagram groups in a word list and prints them sorted by group size in descending order
// ------------------------------------------------------------------------------------------------
using System.Reflection;

#region Class Program -----------------------------------------------------------------------------
class Program {
   #region Method ---------------------------------------------------
   static void Main () {
      var groups = ReadWords ().GroupBy (w => new string ([.. w.Order ()]))
         .Where (g => g.Count () > 1)
         .OrderByDescending (g => g.Count ());
      foreach(var group in groups) {
         Console.WriteLine ($"{ group.Count ()}: { string.Join (", ", group.OrderBy (w => w))}");
      }
   }
   #endregion

   #region Implementation -------------------------------------------
   static string[] ReadWords () {
      string resource = Assembly.GetExecutingAssembly ().GetManifestResourceNames ()
                                .First (a => a.EndsWith ("words.txt"));
      using var stream = Assembly.GetExecutingAssembly ().GetManifestResourceStream (resource)
         ?? throw new InvalidOperationException ("Could not find embedded resource 'words.txt'");
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ().Split (Environment.NewLine, StringSplitOptions.RemoveEmptyEntries
         | StringSplitOptions.TrimEntries);
   }
   #endregion
}
#endregion