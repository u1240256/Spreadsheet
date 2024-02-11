// Skeleton implementation written by Joe Zachary for CS 3500, September 2013.
// Version 1.1 (Fixed error in comment for RemoveDependency.)
// Version 1.2 - Daniel Kopta
// (Clarified meaning of dependent and dependee.)
// (Clarified names in solution/project structure.)
/// <summary>
/// Author:    Ethan D Nguyen
/// Partner:   None
/// Date:      01/28/2024
/// Course:    CS 3500, University of Utah, School of Computing
/// Copyright: CS 3500 and Ethan Nguyen - This work may not 
///            be copied for use in Academic Coursework.
///
/// I, Ethan Nguyen, certify that I wrote this code from some basic starter code given and
/// did not copy it in part or whole from another source.  All 
/// references used in the completion of the assignments are cited 
/// in my README file.
///
/// File Contents
/// Contains code for dependency graph class.  
/// </summary>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace SpreadsheetUtilities
{
    /// <summary>
    /// (s1,t1) is an ordered pair of strings
    /// t1 depends on s1; s1 must be evaluated before t1
    ///
    /// A DependencyGraph can be modeled as a set of ordered pairs of strings. Two
    /// ordered pairs
    /// (s1,t1) and (s2,t2) are considered equal if and only if s1 equals s2 and t1
    ///equals t2.
    /// Recall that sets never contain duplicates. If an attempt is made to add an
    /// element to a
    /// set, and the element is already in the set, the set remains unchanged.
    ///
    /// Given a DependencyGraph DG:
    ///
    /// (1) If s is a string, the set of all strings t such that (s,t) is in DG is
    /// called dependents(s).
    /// (The set of things that depend on s)
    ///
    /// (2) If s is a string, the set of all strings t such that (t,s) is in DG is
    /// called dependees(s).
    /// (The set of things that s depends on)
    //
    // For example, suppose DG = {("a", "b"), ("a", "c"), ("b", "d"), ("d", "d")}
    // dependents("a") = {"b", "c"}
    // dependents("b") = {"d"}
    // dependents("c") = {}
    // dependents("d") = {"d"}
    // dependees("a") = {}
    // dependees("b") = {"a"}
    // dependees("c") = {"a"}
    // dependees("d") = {"b", "d"}
    /// </summary>
    public class DependencyGraph
    {
        private Dictionary<string, HashSet<string>> dependents;
        private Dictionary<string, HashSet<string>> dependees;
        /// <summary>
        /// Creates an empty DependencyGraph.
        /// </summary>
        public DependencyGraph()
        {
            dependents = new Dictionary<string, HashSet<string>>();
            dependees = new Dictionary<string, HashSet<string>>();
        }
        /// <summary>
        /// The number of ordered pairs in the DependencyGraph. An edge case to consider is when a key has multiple values.
        /// </summary>
        /// 
        /// <returns> The number of ordered pairs in the DependencyGraph </returns>
        public int Size
        {
            get
            {
                int size = 0;
                foreach (var orderedPairs in dependents)
                {
                    size += orderedPairs.Value.Count;
                }
                return size;
            }
        }

        /// <summary>
        /// The size of dependees(s).
        /// This property is an example of an indexer. If dg is a DependencyGraph, you would
        /// invoke it like this:
        /// dg["a"]
        /// It should return the size of dependees("a")
        /// </summary>
        /// 
        /// <param name="s"> A string representing the key to retrieve values/dependee(s) from the dependees dictionary. </param>
        ///  <returns> An integer representing how many dependee(s) a key has. </returns>
        public int this[string s]
        {
            get
            {
                if (dependees.ContainsKey(s))
                {
                    return dependees[s].Count;
                }
                return 0;
            }
        }

        /// <summary>
        /// Reports whether dependents(s) is non-empty. Edge cases to consider are when the key doesn't exist, dependents is empty, 
        /// and key has no values. 
        /// </summary>
        /// 
        /// <param name="s"> A string representing the key to check if it has any values/dependent(s) in the dependents dictionary.
        ///  <returns> True if the key has dependent(s); false otherwise. </returns>
        public bool HasDependents(string s)
        {
            return (dependents.ContainsKey(s) && dependents.Count > 0);
        }

        /// <summary>
        /// Reports whether dependees(s) is non-empty. Edge cases to consider are when the key doesn't exist, dependees is empty, 
        /// and key has no values. 
        /// </summary>
        /// 
        /// <param name="s"> A string representing the key to check if it has any values/dependee(s) in the dependees dictionary.
        ///  <returns> True if the key has dependee(s); false otherwise. </returns>
        public bool HasDependees(string s)
        {
            return (dependees.ContainsKey(s) && dependees.Count > 0);
        }

        /// <summary>
        /// Enumerates dependents(s). Edge cases to consider are key doesn't exist, dependents is empty, 
        /// and key has no values. 
        /// </summary>
        /// 
        ///  <param name="s"> A string representing the key to check for dependent(s) from the dependents dictionary.
        ///  <returns> An IEnumerable holding the dependent(s) at that key or an empty list of strings. </returns>
        public IEnumerable<string> GetDependents(string s)
        {
            if (dependents.ContainsKey(s) && dependents.Count > 0)
            {
                return dependents[s];
            }
            return new List<string>();
        }

        /// <summary>
        /// Enumerates dependees(s). Edge cases to consider are key doesn't exist, dependees is empty, 
        /// and key has no values. 
        /// </summary>
        /// 
        /// <param name="s"> A string representing the key to check for dependee(s) from the dependees dictionary.
        ///  <returns> An IEnumerable holding the dependent(s) at that key or an empty list of strings. </returns>
        public IEnumerable<string> GetDependees(string s)
        {
            if (dependees.ContainsKey(s) && dependents.Count > 0)
            {
                return dependees[s];
            }
            return new List<string>();
        }

        /// <summary>
        /// <para>Adds the ordered pair (s,t), if it doesn't exist</para>
        ///
        /// <para>This should be thought of as:</para>
        ///
        /// t depends on s. Edge cases to consider are passing in an empty string for one of the parameters or 
        /// the same parameter twice.
        ///
        /// </summary>
        /// <param name="s"> s must be evaluated first. T depends on S</param>
        /// <param name="t"> t cannot be evaluated until s is</param> ///
        public void AddDependency(string s, string t)
        {
            if (!dependents.ContainsKey(s))
            {
                dependents.Add(s, new HashSet<string>());
            }
            dependents[s].Add(t);

            if (!dependees.ContainsKey(t))
            {
                dependees.Add(t, new HashSet<string>());
            }
            dependees[t].Add(s);
        }

        /// <summary>
        /// Removes the ordered pair (s,t), if it exists. Edge cases to consider are passing in an empty string for one of the parameters or 
        /// the same parameter twice, empty dictionaries, and keys having no values.
        /// </summary>
        /// 
        /// <param name="s"> A string representing the key to remove from the dependents and value to remove from the dependee dictionary. </param>
        /// <param name="t"> A string representing the key to remove from the dependee and value to remove from the dependents dictionary.</param>
        public void RemoveDependency(string s, string t)
        {
            if (dependents.ContainsKey(s) && dependees.ContainsKey(t))
            {
                dependents[s].Remove(t);
                dependees[t].Remove(s);

                if (dependents[s].Count == 0)
                {
                    dependents.Remove(s);
                }

                if (dependees[t].Count == 0)
                {
                    dependees.Remove(t);
                }
            }
        }

        /// <summary>
        /// Removes all existing ordered pairs of the form (s,r). Then, for each
        /// t in newDependents, adds the ordered pair (s,t). Edge cases to consider are the key isn't found, the dictionary is empty, and the second
        /// parameter passed trough is empty.
        /// </summary>
        /// 
        ///  <param name="s"> A string representing the key to replace all of its values with new ones. </param>
        ///  <param name="newDependents"> An IEnumerable of type string holding the new values for the key s. </param>
        public void ReplaceDependents(string s, IEnumerable<string> newDependents)
        {
            if (HasDependents(s))
            {
                HashSet<string> oldDependents = dependents[s];
                foreach(string t in  oldDependents)
                {
                    RemoveDependency(s, t);
                }
            }
                foreach (string t in newDependents)
                {
                    AddDependency(s, t);
                }
        }

        /// <summary>
        /// Removes all existing ordered pairs of the form (r,s). Then, for each
        /// t in newDependees, adds the ordered pair (t,s). Edge cases to consider are the key isn't found, the dictionary is empty, and the second
        /// parameter passed trough is empty.
        /// </summary>
        /// 
        /// <param name="s"> A string representing the key to replace all of its values with new ones. </param>
        /// <param name="newDependees"> An IEnumerable of type string holding the new values for the key s. </param>
        public void ReplaceDependees(string s, IEnumerable<string> newDependees)
        {
            if (HasDependees(s))
            {
                HashSet<string> oldDependees = dependees[s];
                foreach (string t in oldDependees)
                {
                    RemoveDependency(t, s);
                }
            }
                foreach (string t in newDependees)
                {
                    AddDependency(t, s);
                }
        }
    }
}