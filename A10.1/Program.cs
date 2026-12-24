
// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at TRUMPF Metamation.
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Tests the generic double-ended queue implementation.
// ------------------------------------------------------------------------------------------------
using static ESide;
using static System.Console;

#region Class TestCases ---------------------------------------------------------------------------
class TestCases {
   #region Implementation -------------------------------------------
   // Runs all test cases.
   static void Main () {
      WriteLine ("DOUBLE-ENDED QUEUE TEST CASES\n----------------------------------------");
      ThrowsException ();
      TestTailHeadOrder ();
      TestHeadTailOrder ();
      TestMixedOrder ();
      TestTailWrap ();
      TestHeadWrap ();
      TestTailResize ();
      TestHeadResize ();
      TestWrappedTailResize ();
      TestWrappedHeadResize ();
      TestMultipleResize ();
      TestReuse ();
      TestIsEmpty ();
      TestCount ();
      TestClear ();
      TestStringQueue ();
      WriteLine ($"----------------------------------------\nPassed: {sPass}, Failed: {sFail}");
   }

   // Tests removal from an empty queue.
   static void ThrowsException () {
      bool isPassed = DoesThrow (() => sQueue.DequeueHead ()) && DoesThrow (() => sQueue.DequeueTail ());
      PrintStatus ("Empty queue exceptions", isPassed);
   }

   // Tests insertion at tail and removal from head.
   static void TestTailHeadOrder () {
      Fill (0, sData.Length, Tail);
      PrintStatus ("Tail to head order", isCheck (0, sData.Length, Head));
   }

   // Tests insertion at head and removal from tail.
   static void TestHeadTailOrder () {
      Fill (0, sData.Length, Head);
      PrintStatus ("Head to tail order", isCheck (0, sData.Length, Tail));
   }

   // Tests insertion and removal at both ends.
   static void TestMixedOrder () {
      sQueue.EnqueueHead (20);
      sQueue.EnqueueTail (30);
      sQueue.EnqueueHead (10);
      sQueue.EnqueueTail (40);
      bool isPassed = sQueue.DequeueHead () == 10 && sQueue.DequeueTail () == 40 &&
                    sQueue.DequeueHead () == 20 && sQueue.DequeueTail () == 30 && sQueue.IsEmpty;
      PrintStatus ("Mixed operations", isPassed);
   }

   // Tests circular wrapping at the tail.
   static void TestTailWrap () {
      Fill (0, 4, Tail);
      isCheck (0, 2, Head);
      Fill (4, 6, Tail);
      PrintStatus ("Tail wraparound", isCheck (2, 6, Head));
   }

   // Tests circular wrapping at the head.
   static void TestHeadWrap () {
      Fill (0, 4, Head);
      isCheck (0, 2, Tail);
      Fill (4, 6, Head);
      PrintStatus ("Head wraparound", isCheck (2, 6, Tail));
   }

   // Tests resizing when inserting at the tail.
   static void TestTailResize () {
      Fill (0, sData.Length, Tail);
      bool isPassed = sQueue.Count == sData.Length && isCheck (0, sData.Length, Head);
      PrintStatus ("Tail resize", isPassed);
   }

   // Tests resizing when inserting at the head.
   static void TestHeadResize () {
      Fill (0, sData.Length, Head);
      bool isPassed = sQueue.Count == sData.Length && isCheck (0, sData.Length, Tail);
      PrintStatus ("Head resize", isPassed);
   }

   // Tests resizing after the circular array wraps at the tail.
   static void TestWrappedTailResize () {
      Fill (0, 4, Tail);
      isCheck (0, 2, Head);
      Fill (4, sData.Length, Tail);
      bool isPassed = sQueue.Count == sData.Length - 2 && isCheck (2, sData.Length, Head);
      PrintStatus ("Wrapped tail resize", isPassed);
   }

   // Tests resizing after the circular array wraps at the head.
   static void TestWrappedHeadResize () {
      Fill (0, 4, Tail);
      isCheck (0, 2, Head);
      Fill (4, 6, Tail);
      sQueue.EnqueueHead (-10);
      bool isPassed = sQueue.DequeueHead () == -10 && isCheck (2, 6, Head);
      PrintStatus ("Wrapped head resize", isPassed);
   }

   // Tests multiple capacity expansions.
   static void TestMultipleResize () {
      const int COUNT = 20;
      for (int i = 0; i < COUNT; i++) sQueue.EnqueueTail (i);
      bool isPassed = sQueue.Count == COUNT;
      for (int i = 0; i < COUNT; i++) isPassed &= sQueue.DequeueHead () == i;
      PrintStatus ("Multiple resize", isPassed && sQueue.IsEmpty);
   }

   // Tests reusing the queue after removing all elements.
   static void TestReuse () {
      Fill (0, 3, Tail);
      isCheck (0, 3, Head);
      Fill (0, sData.Length, Tail);
      bool isPassed = isCheck (0, sData.Length, Head);
      PrintStatus ("Queue reuse", isPassed);
   }

   // Tests the IsEmpty property.
   static void TestIsEmpty () {
      bool isPassed = sQueue.IsEmpty;
      sQueue.EnqueueHead (10);
      isPassed &= !sQueue.IsEmpty;
      sQueue.DequeueTail ();
      isPassed &= sQueue.IsEmpty;
      PrintStatus ("IsEmpty property", isPassed);
   }

   // Tests the Count property.
   static void TestCount () {
      bool isPassed = sQueue.Count == 0;
      sQueue.EnqueueHead (10);
      sQueue.EnqueueTail (20);
      isPassed &= sQueue.Count == 2;
      sQueue.DequeueHead ();
      isPassed &= sQueue.Count == 1;
      sQueue.DequeueTail ();
      isPassed &= sQueue.Count == 0;
      PrintStatus ("Count property", isPassed);
   }

   // Tests clearing the queue.
   static void TestClear () {
      Fill (0, sData.Length, Tail);
      sQueue.Clear ();
      bool isPassed = sQueue.IsEmpty && sQueue.Count == 0;
      sQueue.EnqueueHead (100);
      isPassed &= sQueue.DequeueTail () == 100;
      PrintStatus ("Clear operation", isPassed);
   }

   // Tests the queue with string values.
   static void TestStringQueue () {
      TDeque<string> queue = new ();
      queue.EnqueueTail ("C#");
      queue.EnqueueHead ("DotNet");
      queue.EnqueueTail ("WPF");
      bool isPassed = queue.DequeueHead () == "DotNet" && queue.DequeueTail () == "WPF" &&
                       queue.DequeueHead () == "C#" && queue.IsEmpty;
      PrintStatus ("String queue", isPassed);
   }
   #endregion

   #region Helpers --------------------------------------------------
   // Inserts test values at the specified end.
   static void Fill (int from, int to, ESide side) {
      for (int i = from; i < to; i++) {
         if (side == Head) sQueue.EnqueueHead (sData[i]);
         else sQueue.EnqueueTail (sData[i]);
      }
   }

   // Removes and verifies test values from the specified end.
   static bool isCheck (int from, int to, ESide side) {
      bool isPassed = true;
      for (int i = from; i < to; i++) {
         int actual = side == Head ? sQueue.DequeueHead () : sQueue.DequeueTail ();
         isPassed &= actual == sData[i];
      }
      return isPassed;
   }

   // Checks whether an operation throws InvalidOperationException.
   static bool DoesThrow (Action action) {
      try {
         action ();
      } catch (InvalidOperationException) {
         return true;
      }
      return false;
   }

   // Displays the test result.
   static void PrintStatus (string name, bool isPassed) {
      if (isPassed) sPass++; else sFail++;
      Write ("[");
      ForegroundColor = isPassed ? ConsoleColor.Green : ConsoleColor.Red;
      Write (isPassed ? "PASS" : "FAIL");
      ResetColor ();
      WriteLine ($"] {name}");
      sQueue.Clear ();
   }
   #endregion

   #region Private data ---------------------------------------------
   static readonly int[] sData = { 0, 10, 20, 30, 40, 50, 60 };
   static readonly TDeque<int> sQueue = new ();
   static int sPass, sFail;
   #endregion
}
#endregion