using System.Collections;

namespace FunctionalEnumerableExtensions;

/// <summary>
/// Null-safe extension methods for <see cref="IEnumerable{T}"/>.
/// </summary>
public static class FunctionalEnumerableExtensions
{
    /// <summary>Extensions for a sequence that may be null.</summary>
    /// <typeparam name="TSource">The type of the elements of the sequence.</typeparam>
    /// <param name="enumerable">The source sequence. Null is treated as an empty sequence.</param>
    extension<TSource>(IEnumerable<TSource>? enumerable)
    {
        /// <summary>
        /// Returns the sequence as a <see cref="List{T}"/>, avoiding the copy made by <c>ToList()</c> when it already is one.
        /// In that case the same instance is returned, so changes to it are visible through the source.
        /// </summary>
        /// <returns>The source itself when it is a <see cref="List{T}"/>, a new list otherwise, or an empty list if the source is null.</returns>
        public List<TSource> EnsureList()
        {
            if (enumerable == null)
            {
                // ReSharper disable once UseCollectionExpression
                return new List<TSource>();
            }

            var list = enumerable as List<TSource> ?? enumerable.ToList();

            return list;
        }

        /// <summary>
        /// Replaces a null sequence with an empty one.
        /// </summary>
        /// <returns>An empty sequence if the source is null, otherwise the source itself.</returns>
        public IEnumerable<TSource> EnsureEnumerable()
        {
            // ReSharper disable once UseCollectionExpression
            return enumerable ?? Enumerable.Empty<TSource>();
        }

        /// <summary>
        /// Returns the sequence as an array, avoiding the copy made by <c>ToArray()</c> when it already is one.
        /// In that case the same instance is returned, so changes to it are visible through the source.
        /// </summary>
        /// <returns>The source itself when it is an array, a new array otherwise, or an empty array if the source is null.</returns>
        public TSource[] EnsureArray()
        {
            if (enumerable == null)
            {
                // ReSharper disable once UseCollectionExpression
                return Array.Empty<TSource>();
            }

            var array = enumerable as TSource[] ?? enumerable.ToArray();

            return array;
        }

        /// <summary>
        /// Returns the sequence as a <see cref="HashSet{T}"/>, creating a new set only when it is not one already.
        /// Duplicate elements are removed.
        /// </summary>
        /// <returns>The source itself when it is a <see cref="HashSet{T}"/>, a new set otherwise, or an empty set if the source is null.</returns>
        public HashSet<TSource> EnsureHashSet()
        {
            if (enumerable == null)
            {
                // ReSharper disable once UseCollectionExpression
                return new HashSet<TSource>();
            }

            // ReSharper disable once UseCollectionExpression
            return enumerable as HashSet<TSource> ?? new HashSet<TSource>(enumerable);
        }

        /// <summary>
        /// Returns a <see cref="Span{T}"/> over the elements of the sequence.
        /// An array is wrapped directly, so writes to the span change the array. Any other sequence is copied to a new array first.
        /// </summary>
        /// <returns>A span over the elements, or an empty span if the source is null.</returns>
        public Span<TSource> AsSpan()
        {
            if (enumerable == null)
            {
                return new Span<TSource>();
            }

            var list = enumerable.EnsureArray();
            return new Span<TSource>(list);
        }

        /// <summary>
        /// Removes the null elements from the sequence.
        /// </summary>
        /// <returns>The elements that are not null.</returns>
        public IEnumerable<TSource> CollectNonNulls()
        {
            if (enumerable == null)
            {
                // ReSharper disable once UseCollectionExpression
                return Enumerable.Empty<TSource>();
            }

            var result = enumerable.Where(o => o != null);

            return result;
        }

        /// <summary>
        /// Splits the sequence in two according to the predicate. The source is enumerated once, when this method is called.
        /// </summary>
        /// <param name="predicate">Condition to be applied</param>
        /// <returns>A Tuple with DesiredItems that matches the predicate and RemainingItems that doesn't match the predicate</returns>
        public (IEnumerable<TSource> DesiredItems, IEnumerable<TSource> RemainingItems) SplitBy(Func<TSource, bool> predicate)
        {
            if (enumerable == null)
            {
                // ReSharper disable twice UseCollectionExpression
                return (Enumerable.Empty<TSource>(), Enumerable.Empty<TSource>());
            }

            var groups = enumerable.GroupBy(predicate)
                .ToArray();

            var desiredItems = groups.Where(w => w.Key)
                .SelectMany(s => s);

            var remainingItems = groups.Where(w => !w.Key)
                .SelectMany(s => s);

            return (desiredItems, remainingItems);
        }

        /// <summary>
        /// Checks whether the sequence is null or has no elements.
        /// </summary>
        /// <returns><c>true</c> if null or empty, otherwise <c>false</c>.</returns>
        public bool IsNullOrEmpty()
        {
            return enumerable == null || !enumerable.Any();
        }

        /// <summary>
        /// Filters the sequence only when <paramref name="condition"/> is true, avoiding if statements while building a query.
        /// </summary>
        /// <param name="condition">Whether to apply <paramref name="predicate"/>.</param>
        /// <param name="predicate">The filter to apply.</param>
        /// <returns>The filtered sequence when <paramref name="condition"/> is true, otherwise the unfiltered sequence.</returns>
        public IEnumerable<TSource> WhereIf(bool condition,
            Func<TSource, bool> predicate)
        {
            if (enumerable == null)
            {
                // ReSharper disable once UseCollectionExpression
                return Enumerable.Empty<TSource>();
            }

            return condition
                ? enumerable.Where(predicate)
                : enumerable;
        }

        /// <summary>
        /// Executes an action for each element of the sequence. Does nothing if the sequence is null.
        /// </summary>
        /// <param name="action">Action to be executed for each item of the list</param>
        public void Each(Action<TSource> action)
        {
            if (enumerable == null)
            {
                return;
            }

            foreach (var item in enumerable)
            {
                action(item);
            }
        }

        /// <summary>
        /// Pairs each element of the sequence with its zero-based index.
        /// </summary>
        /// <returns>A sequence of index and element tuples.</returns>
        public IEnumerable<(int Index, TSource Item)> EnumerateWithIndex()
        {
            if (enumerable == null)
            {
                yield break;
            }

            var index = 0;
            foreach (var item in enumerable)
            {
                yield return (index++, item);
            }
        }

        /// <summary>
        /// Concatenates the elements that are not null, placing <paramref name="separator"/> between them.
        /// </summary>
        /// <param name="separator">The text to place between the elements. A comma by default.</param>
        /// <returns>The joined text, or an empty string if the source is null.</returns>
        public string JoinString(string separator = ",") =>
            enumerable == null
                ? string.Empty
                : string.Join(separator, enumerable.CollectNonNulls());

        /// <summary>
        /// Sorts the elements of a sequence in ascending order by using a specified <paramref name="comparer"/>.
        /// </summary>
        /// <param name="keySelector">A function to extract a key from an element</param>
        /// <param name="comparer">A function to compare keys</param>
        /// <typeparam name="TKey">The type of the key returned by keySelector</typeparam>
        /// <returns>An <see cref="IEnumerable{TElement}"/> whose elements are sorted according to a key</returns>
        public IEnumerable<TSource> OrderBy<TKey>(Func<TSource, TKey> keySelector, Func<TKey, TKey, int> comparer)
        {
            return enumerable?.OrderBy(keySelector, new DelegateComparer<TKey>(comparer)) ?? Enumerable.Empty<TSource>();
        }

        /// <summary>
        /// Sorts the elements of a sequence in descending order by using a specified <paramref name="comparer"/>.
        /// </summary>
        /// <param name="keySelector">A function to extract a key from an element</param>
        /// <param name="comparer">A function to compare keys</param>
        /// <typeparam name="TKey">The type of the key returned by keySelector</typeparam>
        /// <returns>An <see cref="IEnumerable{TElement}"/> whose elements are sorted according to a key</returns>
        public IEnumerable<TSource> OrderByDescending<TKey>(Func<TSource, TKey> keySelector, Func<TKey, TKey, int> comparer)
        {
            return enumerable?.OrderByDescending(keySelector, new DelegateComparer<TKey>(comparer)) ??
                   Enumerable.Empty<TSource>();
        }
    }

    /// <summary>Extensions for a sequence that may be null and whose elements are reference types.</summary>
    /// <typeparam name="TSource">The type of the elements of the sequence.</typeparam>
    /// <param name="enumerable">The source sequence. Null is treated as an empty sequence.</param>
    extension<TSource>(IEnumerable<TSource>? enumerable) where TSource : class
    {
        /// <summary>
        /// This method converts a collection of non-null objects to a string by concatenating their properties recursively, separated by commas.
        /// If the input collection is null, an empty string is returned.
        /// Strings are written between quotes, and simple values such as numbers and dates as plain text. Null elements are skipped.
        /// </summary>
        /// <returns>A string similar to JSON</returns>
        public string Stringify()
        {
            if (enumerable == null)
            {
                return string.Empty;
            }

            var items = enumerable.CollectNonNulls()
                .EnsureList()
                .Select(StringifyElement);

            return items.JoinString(", ");
        }
    }

    private static string StringifyElement(object element) =>
        element switch
        {
            string text => $"\"{text}\"",
            IEnumerable collection => StringifyCollection(collection),
            _ when IsSimpleValue(element) => element.ToString(),
            _ => StringifyObject(element)
        };

    private static string StringifyCollection(IEnumerable collection)
    {
        var elements = collection.Cast<object>()
            .CollectNonNulls()
            .Select(StringifyElement);

        return $"[{elements.JoinString(", ")}]";
    }

    private static bool IsSimpleValue(object value) =>
        value.GetType().IsPrimitive || value is Enum or decimal or DateTime or DateTimeOffset or TimeSpan or Guid;

    private static string StringifyObject(object obj)
    {
        var type = obj.GetType();
        var properties = type.GetProperties()
            .Where(property => property.GetIndexParameters().Length == 0);

        var propertyStrings = new List<string>();

        foreach (var property in properties)
        {
            var propertyName = property.Name;
            var propertyValue = property.GetValue(obj);
            var value = "null";

            if (propertyValue != null)
            {
                if (typeof(IEnumerable).IsAssignableFrom(property.PropertyType) &&
                    property.PropertyType != typeof(string))
                {
                    value = StringifyCollection((IEnumerable)propertyValue);
                }
                else
                {
                    value = propertyValue.ToString();
                }

                if (property.PropertyType == typeof(string))
                {
                    value = $"\"{value}\"";
                }
            }

            propertyStrings.Add($"\"{propertyName}\": {value}");
        }

        return $"{{ {propertyStrings.JoinString(", ")} }}";
    }

    private sealed class DelegateComparer<T>(Func<T, T, int> comparer) : IComparer<T>
    {
        public int Compare(T x, T y)
        {
            return comparer(x, y);
        }
    }
}
