using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SpreadsheetUtilities;
namespace DevelopmentTests
{
    /// <summary>
    ///This is a test class for DependencyGraphTest and is intended
    ///to contain all DependencyGraphTest Unit Tests
    ///</summary>
    [TestClass()]
    public class DependencyGraphTest
    {
        /// <summary>
        ///Empty graph should contain nothing
        ///</summary>
        [TestMethod()]
        public void SimpleEmptyTest()
        {
            DependencyGraph t = new DependencyGraph();
            Assert.AreEqual(0, t.Size);
        }
        /// <summary>
        ///Empty graph should contain nothing
        ///</summary>
        [TestMethod()]
        public void SimpleEmptyRemoveTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("x", "y");
            Assert.AreEqual(1, t.Size);
            t.RemoveDependency("x", "y");
            Assert.AreEqual(0, t.Size);
        }
        /// <summary>
        ///Empty graph should contain nothing
        ///</summary>
        [TestMethod()]
        public void EmptyEnumeratorTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("x", "y");
            IEnumerator<string> e1 = t.GetDependees("y").GetEnumerator();
            Assert.IsTrue(e1.MoveNext());
            Assert.AreEqual("x", e1.Current);
            IEnumerator<string> e2 = t.GetDependents("x").GetEnumerator();
            Assert.IsTrue(e2.MoveNext());
            Assert.AreEqual("y", e2.Current);
            t.RemoveDependency("x", "y");
            Assert.IsFalse(t.GetDependees("y").GetEnumerator().MoveNext());
            Assert.IsFalse(t.GetDependents("x").GetEnumerator().MoveNext());
        }
        /// <summary>
        ///Replace on an empty DG shouldn't fail
        ///</summary>
        [TestMethod()]
        public void SimpleReplaceTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("x", "y");
            Assert.AreEqual(t.Size, 1);
            t.RemoveDependency("x", "y");
            t.ReplaceDependents("x", new HashSet<string>());
            t.ReplaceDependees("y", new HashSet<string>());
        }
        ///<summary>
        ///It should be possibe to have more than one DG at a time.
        ///</summary>
        [TestMethod()]
        public void StaticTest()
        {
            DependencyGraph t1 = new DependencyGraph();
            DependencyGraph t2 = new DependencyGraph();
            t1.AddDependency("x", "y");
            Assert.AreEqual(1, t1.Size);
            Assert.AreEqual(0, t2.Size);
        }
        /// <summary>
        ///Non-empty graph contains something
        ///</summary>
        [TestMethod()]
        public void SizeTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "b");
            t.AddDependency("a", "c");
            t.AddDependency("c", "b");
            t.AddDependency("b", "d");
            Assert.AreEqual(4, t.Size);
        }
        /// <summary>
        ///Non-empty graph contains something
        ///</summary>
        [TestMethod()]
        public void EnumeratorTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "b");
            t.AddDependency("a", "c");
            t.AddDependency("c", "b");
            t.AddDependency("b", "d");
            IEnumerator<string> e = t.GetDependees("a").GetEnumerator();
            Assert.IsFalse(e.MoveNext());
            e = t.GetDependees("b").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            String s1 = e.Current;
            Assert.IsTrue(e.MoveNext());
            String s2 = e.Current;
            Assert.IsFalse(e.MoveNext());
            Assert.IsTrue(((s1 == "a") && (s2 == "c")) || ((s1 == "c") && (s2 == "a")));
            e = t.GetDependees("c").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual("a", e.Current);
            Assert.IsFalse(e.MoveNext());
            e = t.GetDependees("d").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual("b", e.Current);
            Assert.IsFalse(e.MoveNext());
        }
        /// <summary>
        ///Non-empty graph contains something
        ///</summary>
        [TestMethod()]
        public void ReplaceThenEnumerate()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("x", "b");
            t.AddDependency("a", "z");
            t.ReplaceDependents("b", new HashSet<string>());
            t.AddDependency("y", "b");
            t.ReplaceDependents("a", new HashSet<string>() { "c" });
            t.AddDependency("w", "d");
            t.ReplaceDependees("b", new HashSet<string>() { "a", "c" });
            t.ReplaceDependees("d", new HashSet<string>() { "b" });
            IEnumerator<string> e = t.GetDependees("a").GetEnumerator();
            Assert.IsFalse(e.MoveNext());
            e = t.GetDependees("b").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            String s1 = e.Current;
            Assert.IsTrue(e.MoveNext());
            String s2 = e.Current;
            Assert.IsFalse(e.MoveNext());
            Assert.IsTrue(((s1 == "a") && (s2 == "c")) || ((s1 == "c") && (s2 == "a")));
            e = t.GetDependees("c").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual("a", e.Current);
            Assert.IsFalse(e.MoveNext());
            e = t.GetDependees("d").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual("b", e.Current);
            Assert.IsFalse(e.MoveNext());
        }
        /// <summary>
        ///Using lots of data
        ///</summary>
        [TestMethod()]
        public void StressTest()
        {
            // Dependency graph
            DependencyGraph t = new DependencyGraph();
            // A bunch of strings to use
            const int SIZE = 200;
            string[] letters = new string[SIZE];
            for (int i = 0; i < SIZE; i++)
            {
                letters[i] = ("" + (char)('a' + i));
            }
            // The correct answers
            HashSet<string>[] dents = new HashSet<string>[SIZE];
            HashSet<string>[] dees = new HashSet<string>[SIZE];
            for (int i = 0; i < SIZE; i++)
            {
                dents[i] = new HashSet<string>();
                dees[i] = new HashSet<string>();
            }
            // Add a bunch of dependencies
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = i + 1; j < SIZE; j++)
                {
                    t.AddDependency(letters[i], letters[j]);
                    dents[i].Add(letters[j]);
                    dees[j].Add(letters[i]);
                }
            }
            // Remove a bunch of dependencies
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = i + 4; j < SIZE; j += 4)
                {
                    t.RemoveDependency(letters[i], letters[j]);
                    dents[i].Remove(letters[j]);
                    dees[j].Remove(letters[i]);
                }
            }
            // Add some back
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = i + 1; j < SIZE; j += 2)
                {
                    t.AddDependency(letters[i], letters[j]);
                    dents[i].Add(letters[j]);
                    dees[j].Add(letters[i]);
                }
            }
            // Remove some more
            for (int i = 0; i < SIZE; i += 2)
            {
                for (int j = i + 3; j < SIZE; j += 3)
                {
                    t.RemoveDependency(letters[i], letters[j]);
                    dents[i].Remove(letters[j]);
                    dees[j].Remove(letters[i]);
                }
            }
            // Make sure everything is right
            for (int i = 0; i < SIZE; i++)
            {
                Assert.IsTrue(dents[i].SetEquals(new
                HashSet<string>(t.GetDependents(letters[i]))));
                Assert.IsTrue(dees[i].SetEquals(new
                HashSet<string>(t.GetDependees(letters[i]))));
            }
        }

        [TestMethod()]
        public void TestIndexerSizeEmpty()
        {
            DependencyGraph t = new DependencyGraph();
            Assert.AreEqual(0, t[""]);
        }

        [TestMethod()]
        public void TestIndexerSizeNonEmpty()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "z");
            Assert.AreEqual(0, t["a"]);
            Assert.AreEqual(1, t["z"]);
        }

        [TestMethod()]
        public void TestIndexerSizeNonEmptyComplex()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "z");
            t.AddDependency("b", "z");
            t.AddDependency("b", "a");
            Assert.AreEqual(1, t["a"]);
            Assert.AreEqual(2, t["z"]);
            Assert.AreEqual(0, t["b"]);
        }

        [TestMethod()]
        public void TestHasDependentsEmpty()
        {
            DependencyGraph t = new DependencyGraph();
            Assert.IsFalse(t.HasDependents(""));
        }

        [TestMethod()]
        public void TestHasDependentsFalse()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "z");
            Assert.IsFalse(t.HasDependents("z"));
        }

        [TestMethod()]
        public void TestHasDependentsTrue()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "z");
            Assert.IsTrue(t.HasDependents("a"));
        }

        [TestMethod()]
        public void TestHasDependeesEmpty()
        {
            DependencyGraph t = new DependencyGraph();
            Assert.IsFalse(t.HasDependees(""));
        }

        [TestMethod()]
        public void TestHasDependeesFalse()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "z");
            Assert.IsFalse(t.HasDependees("a"));
        }

        [TestMethod()]
        public void TestHasDependeesTrue()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "z");
            Assert.IsTrue(t.HasDependees("z"));
        }

        [TestMethod()]
        public void TestRemoveDependencyNotFoundSimple()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "z");
            t.RemoveDependency("z", "a");
            Assert.AreEqual(1, t.Size);
        }

        [TestMethod()]
        public void TestRemoveDependencyNotFoundComplex()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "z");
            t.AddDependency("a", "y");
            t.AddDependency("y", "z");
            t.AddDependency("z", "a");
            t.RemoveDependency("z", "a");
            t.RemoveDependency("z", "a");
            t.RemoveDependency("y", "a");
            Assert.AreEqual(3, t.Size);
        }

        [TestMethod()]
        public void TestGetDependentsNone()
        {
            DependencyGraph t = new DependencyGraph();
            List<string> expected = new List<string>();
            t.AddDependency("a", "z");
            t.AddDependency("a", "y");
            t.AddDependency("y", "z");
            t.RemoveDependency("a", "z");
            t.RemoveDependency("a", "y");
            t.RemoveDependency("y", "z");
            CollectionAssert.AreEqual(expected, new List<string>(t.GetDependents("a")));
        }

        [TestMethod()]
        public void TestGetDependentsValidNone()
        {
            DependencyGraph t = new DependencyGraph();
            List<string> expected = new List<string>();
            t.AddDependency("a", "z");
            t.AddDependency("a", "y");
            t.AddDependency("y", "z");
            CollectionAssert.AreEqual(expected, new List<string>(t.GetDependents("z")));
        }

        [TestMethod()]
        public void TestGetDependentsNormalCase()
        {
            DependencyGraph t = new DependencyGraph();
            List<string> expected = new List<string>();
            expected.Add("z");
            expected.Add("y");
            t.AddDependency("a", "z");
            t.AddDependency("a", "y");
            t.AddDependency("y", "z");
            CollectionAssert.AreEqual(expected, new List<string>(t.GetDependents("a")));
        }

        [TestMethod()]
        public void TestGetDependentsEdgeCase()
        {
            DependencyGraph t = new DependencyGraph();
            CollectionAssert.AreEqual(new List<string>(), new List<string>(t.GetDependents("")));
        }

        [TestMethod()]
        public void TestGetDependeesNone()
        {
            DependencyGraph t = new DependencyGraph();
            List<string> expected = new List<string>();
            t.AddDependency("a", "z");
            t.AddDependency("a", "y");
            t.AddDependency("y", "z");
            t.RemoveDependency("a", "z");
            t.RemoveDependency("a", "y");
            t.RemoveDependency("y", "z");
            CollectionAssert.AreEqual(expected, new List<string>(t.GetDependees("a")));
        }

        [TestMethod()]
        public void TestGetDependeesValidNone()
        {
            DependencyGraph t = new DependencyGraph();
            List<string> expected = new List<string>();
            t.AddDependency("a", "z");
            t.AddDependency("a", "y");
            t.AddDependency("y", "z");
            CollectionAssert.AreEqual(expected, new List<string>(t.GetDependees("a")));
        }

        [TestMethod()]
        public void TestGetDependeesNormalCase()
        {
            DependencyGraph t = new DependencyGraph();
            List<string> expected = new List<string>();
            expected.Add("a");
            expected.Add("y");
            t.AddDependency("a", "z");
            t.AddDependency("a", "y");
            t.AddDependency("y", "z");
            CollectionAssert.AreEqual(expected, new List<string>(t.GetDependees("z")));
        }

        [TestMethod()]
        public void TestGetDependeesEdgeCase()
        {
            DependencyGraph t = new DependencyGraph();
            CollectionAssert.AreEqual(new List<string>(), new List<string>(t.GetDependees("")));
        }

        [TestMethod()]
        public void TestAddDependencyEdgeCase()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "");
            Assert.AreEqual(1, t.Size);
            Assert.IsTrue(t.HasDependents("a"));
            Assert.IsFalse(t.HasDependees("a"));
        }

        [TestMethod()]
        public void TestReplaceDependentsEdgeCase()
        {
            DependencyGraph t = new DependencyGraph();
            t.ReplaceDependents("b", new HashSet<string>());
            Assert.AreEqual(0, t.Size);
            Assert.IsFalse(t.HasDependents(""));
            Assert.IsFalse(t.HasDependees(""));
        }

        [TestMethod()]
        public void TestReplaceDependentsEdgeCaseTwo()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "b");
            List<string> expected = new List<string>();
            expected.Add("b");
            t.ReplaceDependents("b", new HashSet<string>());
            Assert.AreEqual(1, t.Size);
            CollectionAssert.AreEqual(expected, new List<string>(t.GetDependents("a")));
        }

        [TestMethod()]
        public void TestReplaceDependeesEdgeCase()
        {
            DependencyGraph t = new DependencyGraph();
            t.ReplaceDependees("b", new HashSet<string>());
            Assert.AreEqual(0, t.Size);
            Assert.IsFalse(t.HasDependents(""));
            Assert.IsFalse(t.HasDependees(""));
        }

        [TestMethod()]
        public void TestReplaceDependeesEdgeCaseTwo()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "b");
            List<string> expected = new List<string>();
            expected.Add("a");
            t.ReplaceDependees("a", new HashSet<string>());
            Assert.AreEqual(1, t.Size);
            CollectionAssert.AreEqual(expected, new List<string>(t.GetDependees("b")));
        }
    }
}
