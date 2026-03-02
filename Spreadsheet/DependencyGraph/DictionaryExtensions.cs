// <authors> Josh Verhaaren u1050949 </authors>
// <date> 1/23/2026 </date>
namespace DependencyGraph; // This would be in a different namespace/project, but the autograder doesn't allow it

using System.Collections.Generic;
/// <summary>
/// Contains extension methods for C#'s default dictionary class.
/// </summary>
public static class DictionaryExtensions
{
    /// <summary>
    /// Gets the entry of the dictionary for the key, or adds a default value at the key if it doesn't exist.
    /// </summary>
    /// <param name="dictionary">Dictionary to interface with.</param>
    /// <param name="key">Key for the entry.</param>
    /// <param name="defaultValue">Default value if an entry doesn't exist.</param>
    /// <typeparam name="TKey">The type of the keys contained in the dictionary.</typeparam>
    /// <typeparam name="TValue">The type of the values contained in the dictionary.</typeparam>
    /// <returns>The value contained in the dictionary at the key, or the default value added.</returns>
    public static TValue GetOrAdd<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key,
        TValue defaultValue) where TKey : notnull
    {
        if (!dictionary.TryGetValue(key, out TValue? value))
        {
            value = defaultValue;
            dictionary.Add(key, value);
        }
        return value;
    }
}