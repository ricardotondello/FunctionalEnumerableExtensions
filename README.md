# FunctionalEnumerableExtensions 🌟

[![Build](https://github.com/ricardotondello/FunctionalEnumerableExtensions/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/ricardotondello/FunctionalEnumerableExtensions/actions/workflows/dotnet.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_FunctionalEnumerableExtensions&metric=alert_status)](https://sonarcloud.io/dashboard?id=ricardotondello_FunctionalEnumerableExtensions)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_FunctionalEnumerableExtensions&metric=coverage)](https://sonarcloud.io/component_measures?id=ricardotondello_FunctionalEnumerableExtensions&metric=coverage)
[![NuGet latest version](https://badgen.net/nuget/v/FunctionalEnumerableExtensions/latest)](https://nuget.org/packages/FunctionalEnumerableExtensions)
[![NuGet downloads](https://img.shields.io/nuget/dt/FunctionalEnumerableExtensions)](https://www.nuget.org/packages/FunctionalEnumerableExtensions)

`FunctionalEnumerableExtensions` is a C# library with extension methods for `IEnumerable<T>`.
They avoid needless copies when you need a list, array, hash set or span, and make common operations shorter.

All methods accept a null sequence and treat it as an empty one, so you do not need to check for null first.

## Installation 🚀

```shell
dotnet add package FunctionalEnumerableExtensions
```

Then import the namespace:

```csharp
using FunctionalEnumerableExtensions;
```

## Available Extension Methods 🛠️

The `Stringify` and `OrderBy` examples use this type:

```csharp
public record Person(string Name, int Age);
```

### `EnsureList`

Returns the sequence as a `List<T>`. Unlike LINQ's `.ToList()`, it does not make a copy when the sequence already is a list: it returns the same instance.

**Usage:**
```csharp
List<int> myList = myEnumerable.EnsureList();
```

### `EnsureArray`

Returns the sequence as an array. Unlike LINQ's `.ToArray()`, it does not make a copy when the sequence already is an array: it returns the same instance.

**Usage:**
```csharp
int[] myArray = myEnumerable.EnsureArray();
```

### `AsSpan`

Returns a `Span<T>` over the elements.

**Warning:** only arrays are wrapped directly, so that writing to the span changes the array. Any other sequence, including a `List<T>`, is copied first, and writes to the span do not reach it.

**Usage:**
```csharp
Span<int> mySpan = myEnumerable.AsSpan();
```

### `EnsureHashSet`

Returns the sequence as a `HashSet<T>`, without duplicates. It returns the same instance when the sequence already is a hash set.

**Usage:**
```csharp
HashSet<int> myHashSet = myEnumerable.EnsureHashSet();
```

### `CollectNonNulls`

Removes the null elements from the sequence.

**Usage:**
```csharp
var myFilteredList = myEnumerable.CollectNonNulls();
```

### `EnsureEnumerable`

Returns an empty sequence when the source is null, otherwise the source itself.

**Usage:**
```csharp
var myNotNullEnumerable = myEnumerable.EnsureEnumerable();
```

### `SplitBy`

Splits the sequence in two: the elements that match the predicate and the ones that do not. The source is enumerated once.

**Usage:**
```csharp
var (desiredItems, remainingItems) = customers.SplitBy(customer => customer.LoyaltyTimeInYears > 20);
```

### `IsNullOrEmpty`

Checks whether the sequence is null or has no elements.

**Usage:**
```csharp
var result = myEnumerable.IsNullOrEmpty();
```

### `WhereIf`

Applies the filter only when the condition is true. Otherwise, it returns the sequence unfiltered.

**Usage:**
```csharp
var result = myEnumerable.WhereIf(onlyPositive, number => number > 0);
```

### `Each`

Executes an action for each element.

**Usage:**
```csharp
myEnumerable.Each(item => Console.WriteLine(item));
```

### `Stringify`

Converts the objects to text similar to JSON, with their public properties. Null elements are skipped.

Use it for logging and debugging. The output is not valid JSON in all cases: for example, text is not escaped.

**Usage:**
```csharp
var result = new[] { new Person("Ann", 30) }.Stringify(); // { "Name": "Ann", "Age": 30 }
```

### `EnumerateWithIndex`

Returns each element together with its zero-based index.

**Usage:**
```csharp
foreach (var (index, item) in myEnumerable.EnumerateWithIndex())
{
    Console.WriteLine($"{index}: {item}");
}
```

### `JoinString`

Joins the elements that are not null into one string. The default separator is a comma.

**Usage:**
```csharp
var result = people.Select(person => person.Name).JoinString(", ");
```

### `OrderBy` and `OrderByDescending` with a delegate comparer

Sorts the elements in ascending or descending order with a comparison function, so you do not need to write an `IComparer<T>`.

**Usage:**
```csharp
// Order by name, then by age. Use OrderByDescending for the reverse order.
var result = people.OrderBy(person => (person.Name, person.Age), (a, b) =>
{
    var nameComparison = string.Compare(a.Name, b.Name, StringComparison.Ordinal);
    return nameComparison != 0 ? nameComparison : a.Age.CompareTo(b.Age);
});
```

## Compatibility 🧩

The package targets .NET Standard 2.1, so it works with .NET Core 3.0 and later, including all current .NET versions. It has no runtime dependencies.

The extension methods are written with the C# 14 `extension` block syntax. The compiler still emits regular extension methods, so you can call them from projects that use an older C# version. Only building this repository requires the .NET 10 SDK or later.

## Contributing 👥

Contributions are welcome! If you find a bug or have a feature request, please open an issue on GitHub.
If you would like to contribute code, please fork the repository and submit a pull request.

## License 📄

This project is licensed under the MIT License.
See [LICENSE](https://github.com/ricardotondello/FunctionalEnumerableExtensions/blob/main/LICENSE) for more information.

## Support ☕

<a href="https://www.buymeacoffee.com/ricardotondello" target="_blank"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-yellow.png" alt="Buy Me A Coffee" style="height: 60px !important;width: 217px !important;" ></a>
