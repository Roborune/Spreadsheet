// Skeleton implementation written by Joe Zachary for CS 3500, September 2013
// Version 1.1 - Joe Zachary
//   (Fixed error in comment for RemoveDependency)
// Version 1.2 - Daniel Kopta Fall 2018
//   (Clarified meaning of dependent and dependee)
//   (Clarified names in solution/project structure)
// Version 1.3 - H. James de St. Germain Fall 2024
// Version 1.4 - Josh Verhaaren Spring 2026
// <authors> Josh Verhaaren u1050949 </authors>
// <date> 1/30/2026 </date>

namespace DependencyGraph;

using System.Collections.Generic;

/// <summary>
///   <para>
///     (s1,t1) is an ordered pair of strings, meaning t1 depends on s1.
///     (in other words: s1 must be evaluated before t1.)
///   </para>
///   <para>
///     A DependencyGraph can be modeled as a set of ordered pairs of strings.
///     Two ordered pairs (s1,t1) and (s2,t2) are considered equal if and only
///     if s1 equals s2 and t1 equals t2.
///   </para>
///   <remarks>
///     Recall that sets never contain duplicates.
///     If an attempt is made to add an element to a set, and the element is already
///     in the set, the set remains unchanged.
///   </remarks>
///   <para>
///     Given a DependencyGraph DG:
///   </para>
///   <list type="number">
///     <item>
///       If s is a string, the set of all strings t such that (s,t) is in DG is called dependents(s).
///       (The set of things that depend on s.)
///     </item>
///     <item>
///       If s is a string, the set of all strings t such that (t,s) is in DG is called dependees(s).
///       (The set of things that s depends on.)
///     </item>
///   </list>
///   <para>
///      For example, suppose DG = {("a", "b"), ("a", "c"), ("b", "d"), ("d", "d")}.
///   </para>
///   <code>
///     dependents("a") = {"b", "c"}
///     dependents("b") = {"d"}
///     dependents("c") = {}
///     dependents("d") = {"d"}
///     dependees("a")  = {}
///     dependees("b")  = {"a"}
///     dependees("c")  = {"a"}
///     dependees("d")  = {"b", "d"}
///   </code>
/// </summary>
public class DependencyGraph
{
    /// <summary>
    /// A dictionary containing each variable's dependees (what it depends on).
    /// </summary>
    private readonly Dictionary<string, HashSet<string>> _dependees;
    
    /// <summary>
    /// A dictionary containing each variable's dependants (what depends on it).
    /// </summary>
    private readonly Dictionary<string, HashSet<string>> _dependents;

    /// <summary>
    /// The number of pairs in the graph.
    /// </summary>
    private int _size;
    
    /// <summary>
    ///   Initializes a new instance of the <see cref="DependencyGraph"/> class.
    ///   The initial DependencyGraph is empty.
    /// </summary>
    public DependencyGraph()
    {
        _dependees = new Dictionary<string, HashSet<string>>();
        _dependents = new Dictionary<string, HashSet<string>>();
    }

    /// <summary>
    /// The number of ordered pairs in the DependencyGraph.
    /// </summary>
    public int Size => _size;

    /// <summary>
    ///   Reports whether the given node has dependents (i.e., other nodes depend on it).
    /// </summary>
    /// <param name="nodeName"> The name of the node.</param>
    /// <returns> true if the node has dependents. </returns>
    public bool HasDependents(string nodeName)
    {
        return _dependents.ContainsKey(nodeName);
    }

    /// <summary>
    ///   Reports whether the given node has dependees (i.e., depends on one or more other nodes).
    /// </summary>
    /// <returns> true if the node has dependees.</returns>
    /// <param name="nodeName">The name of the node.</param>
    public bool HasDependees(string nodeName)
    {
        return _dependees.ContainsKey(nodeName);
    }

    /// <summary>
    ///   <para>
    ///     Returns the dependents of the node with the given name.
    ///   </para>
    /// </summary>
    /// <param name="nodeName"> The node we are looking at.</param>
    /// <returns> The dependents of nodeName. </returns>
    public IEnumerable<string> GetDependents(string nodeName)
    {
        return _dependents.TryGetValue(nodeName, out HashSet<string>? nodes) ? nodes : [];
    }

    /// <summary>
    ///   <para>
    ///     Returns the dependees of the node with the given name.
    ///   </para>
    /// </summary>
    /// <param name="nodeName"> The node we are looking at.</param>
    /// <returns> The dependees of nodeName. </returns>
    public IEnumerable<string> GetDependees(string nodeName)
    {
        return _dependees.TryGetValue(nodeName, out HashSet<string>? nodes) ? nodes : [];
    }

    /// <summary>
    /// <para>Adds the ordered pair (dependee, dependent), if it doesn't exist.</para>
    ///
    /// <para>
    ///   This can be thought of as: dependee must be evaluated before dependent
    /// </para>
    /// </summary>
    /// <param name="dependee"> the name of the node that must be evaluated first</param>
    /// <param name="dependent"> the name of the node that cannot be evaluated until after dependee</param>
    public void AddDependency(string dependee, string dependent)
    {
        // Add dependency and increase size if the dependency doesn't already exist
        _dependents.GetOrAdd(dependee,new HashSet<string>()).Add(dependent);
        if (_dependees.GetOrAdd(dependent,new HashSet<string>()).Add(dependee))
        {
            _size++; // Increase size if dependency successfully added
        }
    }

    /// <summary>
    ///   <para>
    ///     Removes the ordered pair (dependee, dependent), if it exists.
    ///   </para>
    /// </summary>
    /// <param name="dependee"> The name of the node that must be evaluated first</param>
    /// <param name="dependent"> The name of the node that cannot be evaluated until after dependee</param>
    public void RemoveDependency(string dependee, string dependent)
    {
        // Disconnect dependent from dependee. Delete remaining set if empty.
        if (_dependents.TryGetValue(dependee, out HashSet<string>? dependents) && dependents.Remove(dependent))
        {
            if (dependents.Count == 0)
            {
                _dependents.Remove(dependee);
            }
        }
        
        // Disconnect dependee from dependent. Delete remaining set if empty.
        if (_dependees.TryGetValue(dependent, out HashSet<string>? dependees) && dependees.Remove(dependee))
        {
            _size--; // Only decrease size once for the connection
            if (dependees.Count == 0)
            {
                _dependees.Remove(dependent);
            }
        }
    }

    /// <summary>
    ///   Removes all existing ordered pairs of the form (nodeName, *).  Then, for each
    ///   t in newDependents, adds the ordered pair (nodeName, t).
    /// </summary>
    /// <param name="nodeName"> The name of the node whose dependents are being replaced </param>
    /// <param name="newDependents"> The new dependents for nodeName</param>
    public void ReplaceDependents(string nodeName, IEnumerable<string> newDependents)
    {
        // Get dependents of the node
        HashSet<string> dependents = _dependents.GetOrAdd(nodeName, new HashSet<string>());

        // Replace all dependents of node with new dependents
        foreach (string dependent in dependents)
        {
            RemoveDependency(nodeName, dependent);
        }
        foreach (string dependent in newDependents)
        {
            AddDependency(nodeName, dependent);
        }
    }

    /// <summary>
    ///   <para>
    ///     Removes all existing ordered pairs of the form (*, nodeName).  Then, for each
    ///     t in newDependees, adds the ordered pair (t, nodeName).
    ///   </para>
    /// </summary>
    /// <param name="nodeName"> The name of the node who's dependees are being replaced</param>
    /// <param name="newDependees"> The new dependees for nodeName</param>
    public void ReplaceDependees(string nodeName, IEnumerable<string> newDependees)
    {
        // Get dependents of the node
        HashSet<string> dependees = _dependees.GetOrAdd(nodeName, new HashSet<string>());

        // Replace all dependents of node with new dependents
        foreach (string dependee in dependees)
        {
            RemoveDependency(dependee, nodeName);
        }
        foreach (string dependee in newDependees)
        {
            AddDependency(dependee, nodeName);
        }
    }
}