// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch- July 2026.
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Guesses the user's number by determining its binary digits from right to left.
// ------------------------------------------------------------------------------------------------
using static System.Console;

#region class Program -----------------------------------------------------------------------------
class Program {
   static void Main () {
      const int MAX = 128;
      int number = 0, divisor = 2;
      WriteLine ($"Think of a number between 1 and {MAX}.\nAnswer each question with Y or N.");
      while (divisor / 2 <= MAX) {
         int remainder = number + divisor / 2;
         Write ($"\nIs the remainder {remainder} when divided by {divisor}? (Y/N): ");
         char answer;
         while (true) {
            answer = char.ToUpper (ReadKey (true).KeyChar);
            if (answer is 'Y' or 'N') break;
         }
         Write (answer);
         if (answer == 'Y') number = remainder;
         divisor *= 2;
      }
      WriteLine ($"\nYour number is {number}.");
   }
}
#endregion