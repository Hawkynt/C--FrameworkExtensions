# FrameworkExtensions.Backports

> Polyfills that let one codebase use modern C# and BCL features while still targeting old frameworks, from .NET 2.0 upwards.

[![CI](https://github.com/Hawkynt/C--FrameworkExtensions/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Hawkynt/C--FrameworkExtensions/actions/workflows/ci.yml)

[![Last Commit](https://img.shields.io/github/last-commit/Hawkynt/C--FrameworkExtensions?branch=main)](https://github.com/Hawkynt/C--FrameworkExtensions/commits/main/Backports)
[![NuGet Version](https://img.shields.io/nuget/v/FrameworkExtensions.Backports)](https://www.nuget.org/packages/FrameworkExtensions.Backports/)
[![License](https://img.shields.io/badge/License-LGPL_3.0-blue)](https://licenses.nuget.org/LGPL-3.0-or-later)

## 📦 Installation

```bash
dotnet add package FrameworkExtensions.Backports
```

## ✨ Features
> __FrameworkExtensions.Backports__ is a NuGet package that provides a collection of extensions (Polyfills) to ensure that newer compiler features work in older versions of the .NET Framework/Standard/Core. This package allows developers to use modern C# language features and .NET APIs even when working on projects targeting earlier versions down to Net2.0.

> [!NOTE]
> Performance is not a primary concern here. This focuses mainly on functionality and ready-to-be-built without making adjustments to code.

## How It Works

The package uses conditional compilation (`#if` directives) and MSBuild target framework detection to decide, per feature, whether to:

1. **Use the native implementation** -- when the target framework already provides the API (e.g., `Span<T>` on .NET Core 2.1+).
2. **Reference an official Microsoft NuGet package** -- when Microsoft ships a standalone backport (e.g., `System.Memory` for .NET Framework 4.5+).
3. **Provide a custom polyfill** -- when neither of the above is available (e.g., `Span<T>` on .NET Framework 2.0/3.5).

All polyfills live under the **original namespace** of the type they replace, so consuming code requires no extra `using` directives and compiles identically across all targets.

### Libraries built for another target framework

An application gets the Backports asset of its own target framework, while a library it references may have been built against an older one — a `netstandard2.0` library in a `net10.0` application, or a `net45` library in a `net48` one. Every asset therefore stays a binary superset of each older asset it can stand in for:

- a polyfilled type the newer framework (or an official package) provides is **type-forwarded** to it, so `System.Index` from the library and `System.Index` from the application are the same type;
- a polyfill member that moved into the framework stays in its polyfill class as a hidden static method, so calls compiled against the older asset still bind — code compiled against the newer asset binds to the framework member, as before;
- a polyfill of a type that gets forwarded on a newer framework has the very signatures of the real type (a `FrozenDictionary` indexer returns `ref readonly TValue`, `Span<T>.GetEnumerator()` a `Span<T>.Enumerator`), so a call compiled against the polyfill binds to the real type too;
- an official package an older asset hands to such a library stays a dependency of the newer assets — as a facade forwarding to the framework where the framework has the type — and .NET Core before 9 gets the same `System.Text.Json` and `System.Collections.Immutable` as the .NET Standard assets, whose versions the library references.

A source generator (`Backports.SourceGenerators`) produces the forwards and hidden members while building; after the build, `Backports.CompatibilityCheck` fails if any asset lacks a public member an older compatible asset has, or if a forwarded type's real counterpart has a polyfill member with another signature. The few that cannot exist are listed with their reason in [`BinaryCompatibility.Exceptions.txt`](https://github.com/Hawkynt/C--FrameworkExtensions/blob/main/Backports/BinaryCompatibility.Exceptions.txt).

A member the framework's own type lacks altogether — say `HashSet<T>(int capacity)`, polyfilled on .NET Framework 2.0, missing from the .NET Framework 3.5 `HashSet<T>` — cannot be added to it. Such members are listed in [`BinaryCompatibility.Legacy.txt`](https://github.com/Hawkynt/C--FrameworkExtensions/blob/main/Backports/BinaryCompatibility.Legacy.txt) and left out of the reference surface the package ships as `ref/<framework>`, which is what a library compiles against: the runtime assembly keeps them, so libraries built against an earlier release still run as before, but code compiled now cannot bind to one. Instead it binds to the member's reachable twin, a C# 14 extension member of the same name and shape in `<Type>Polyfills` (methods, static members, properties, indexers, operators, and a property in place of a field), which every newer asset keeps — hidden and calling the framework's own member where the framework has it. Source stays the same: `Vector128.Abs(v)`, `a + b` on `Vector128<T>` or `ImmutableStack<T>.Empty` compile on every target and run on every newer one. A member with no twin — a constructor, a conversion operator, or one a newer framework neither has nor gets a polyfill for — is a compile error rather than a failure at run time. Static members, operators, properties and indexers of a twin need C# 14; methods also work as classic extension methods. The build lists the members it leaves out in `obj/<Configuration>/BinaryCompatibility.Unreachable.txt`.

`Tests/Backports.MixAndMatch` checks all of this end to end: it compiles libraries against the assets of older frameworks, runs them in applications on newer ones — on every .NET Framework from 3.5 and every .NET (Core) runtime from 3.1, each on its own runtime — hands `Index`, `Range`, `ValueTuple`, `ReadOnlySpan<T>`, `ValueTask<T>`, `ImmutableArray<T>`, `IAsyncEnumerable<T>` (from an async iterator, even one compiled for .NET Framework 2.0) and `HashCode` from one library to another, checks every side sees the same runtime type, and fails on any build that warns a dependency does not support its framework. The whole test suite runs on each target framework too, on that framework's own runtime.

## Supported Target Frameworks

| Target Framework     | TFM              | Notes                                                              |
| -------------------- | ---------------- | ------------------------------------------------------------------ |
| .NET Framework 2.0   | `net20`          | Oldest supported; custom polyfills for most APIs                   |
| .NET Framework 3.5   | `net35`          | Adds LINQ expressions, DLR                                         |
| .NET Framework 4.0   | `net40`          | Task/async support via Microsoft.Bcl.Async                         |
| .NET Framework 4.5   | `net45`          | Official System.Memory, System.Buffers packages used               |
| .NET Framework 4.6   | `net46`          |                                                                    |
| .NET Framework 4.6.1 | `net461`         | Official System.Collections.Immutable, Microsoft.Bcl.HashCode used |
| .NET Framework 4.6.2 | `net462`         |                                                                    |
| .NET Framework 4.7   | `net47`          |                                                                    |
| .NET Framework 4.7.1 | `net471`         |                                                                    |
| .NET Framework 4.7.2 | `net472`         |                                                                    |
| .NET Framework 4.8   | `net48`          |                                                                    |
| .NET Standard 2.0    | `netstandard2.0` | Broad compatibility surface                                        |
| .NET Standard 2.1    | `netstandard2.1` | Adds Span-native APIs                                              |
| .NET Core 3.1        | `netcoreapp3.1`  |                                                                    |
| .NET 5.0             | `net5.0`         |                                                                    |
| .NET 6.0             | `net6.0`         |                                                                    |
| .NET 7.0             | `net7.0`         |                                                                    |
| .NET 8.0             | `net8.0`         |                                                                    |
| .NET 9.0             | `net9.0`         |                                                                    |

## Architecture

### Official Package Integration

To avoid conflicts with official Microsoft BCL backport packages and ensure optimal compatibility, __FrameworkExtensions.Backports__ uses a hybrid approach:

- __When official packages exist__: For target frameworks where Microsoft provides official backport packages (such as System.Memory, System.Buffers, System.ValueTuple, etc.), this package automatically references and uses those official implementations.

- __When official packages don't exist__: For older target frameworks (like .NET Framework 2.0, 3.5) or for features not covered by official packages, this package provides custom backport implementations.

This approach means:

- ✅ __Users only need to reference `FrameworkExtensions.Backports`__ - all necessary dependencies are included automatically
- ✅ __No package conflicts__ - official implementations are used when available, avoiding type conflicts
- ✅ __Better performance and compatibility__ - official Microsoft implementations are optimized and thoroughly tested
- ✅ __Seamless experience__ - the same API surface works across all target frameworks

### Official Packages Included

The following official Microsoft packages are conditionally referenced based on your target framework:

__Active Packages:__

- __System.Memory__ - Provides `Span<T>`, `ReadOnlySpan<T>`, `Memory<T>`, and `MemoryMarshal` (.NET Framework 4.5+, .NET Standard 2.0)
- __System.Buffers__ - Provides `ArrayPool<T>` (.NET Framework 4.5+, .NET Standard 2.0)
- __System.ValueTuple__ - Provides `ValueTuple` types (.NET Framework 4.0+)
- __System.Runtime.CompilerServices.Unsafe__ - Provides the `Unsafe` class (.NET Framework 4.5+, .NET Standard 1.0+, and .NET Core 3.1 and .NET 5, whose own copy is older)
- __System.Numerics.Vectors__ - Provides `Vector` types (.NET Framework 4.5+, .NET Standard 2.0)
- __System.Numerics.Tensors__ - Provides `Tensor<T>`, `TensorSpan<T>`, `TensorPrimitives` and related tensor types (.NET 9.0+; polyfill for earlier versions)
- __System.Threading.Tasks.Extensions__ - Provides `ValueTask` (.NET Framework 4.5+, .NET Standard 2.0)
- __Microsoft.Bcl.HashCode__ - Provides `HashCode` (.NET Framework 4.6.1+, .NET Standard 2.0; a facade forwarding to the framework on .NET Standard 2.1 and .NET Core, for libraries built against .NET Standard 2.0)
- __Microsoft.Bcl.AsyncInterfaces__ - Provides `IAsyncEnumerable<T>`, `IAsyncDisposable` and related async interfaces (.NET Framework 4.6.1+, .NET Standard 2.0; a facade forwarding to the framework on .NET Core, for libraries built against .NET Standard)
- __System.Runtime.InteropServices.RuntimeInformation__ - Provides `RuntimeInformation`, `OSPlatform`, `Architecture` (.NET Framework 4.5+)
- __System.Collections.Immutable__ - Provides `ImmutableArray<T>`, `ImmutableDictionary<TKey,TValue>`, and other immutable collections (.NET Framework 4.6.1+, .NET Standard 2.0, and .NET Core 3.1 to .NET 8, whose own copy is older; `FrozenDictionary`/`FrozenSet` come from it there too)
- __System.Text.Json__ - Provides `JsonSerializer`, `JsonDocument`, `Utf8JsonReader/Writer` and related JSON types (.NET Framework 4.6.2+, .NET Standard 2.0, and .NET Core 3.1 to .NET 8, whose own copy is older)
- __System.IO.Hashing__ - Provides `Crc32`, `Crc64`, `XxHash32`, `XxHash64`, `XxHash128` (.NET 8+; on .NET 8 and 9, where the package has no build of its own, Backports adds `XxHash128.HashToUInt128` and `GetCurrentHashAsUInt128`)

These versions are floors: a library built against an earlier Backports release references them, so they never go down. Where Microsoft no longer tests such a version on a target framework Backports supports — `System.Collections.Immutable` and `Microsoft.Bcl.AsyncInterfaces` 9.0 on .NET Framework 4.6.1 and .NET Core 3.1 to 7, `System.Text.Json` 9.0 and the `System.IO.Pipelines` and `System.Text.Encodings.Web` it brings on .NET Core 3.1 to 7, `System.IO.Hashing` 11.0 on .NET 8 and 9 — Backports replaces that package's "doesn't support" build warning, and runs its whole test suite on each of those frameworks instead. Referencing a newer version of such a package yourself keeps its warning.

__Deprecated Packages (still included for compatibility):__

- __Microsoft.Bcl__ - Provides `CallerMemberNameAttribute` and related attributes (.NET Framework 4.0 only)
- __Microsoft.Bcl.Async__ - Provides `TaskAwaiter` and async/await support (.NET Framework 4.0 only)

> [!IMPORTANT]
> Microsoft.Bcl and Microsoft.Bcl.Async are officially deprecated but are still included for .NET Framework 4.0 to avoid conflicts with existing projects that may reference these packages.

For target frameworks where these packages are not available (e.g., .NET Framework 2.0/3.5), custom implementations are provided.

## Project Structure

```
Backports/
  Backports.csproj          # Multi-targeting project file (net20 through net9.0)
  Features/                 # Feature directories, each containing one polyfill
    ActionFunc/             # Action/Func delegate types
    AggregateException/     # AggregateException for pre-.NET 4.0
    AsyncEnumerable/        # IAsyncEnumerable/IAsyncEnumerator
    BigInteger/             # System.Numerics.BigInteger polyfill
    CollectionsMarshal/     # CollectionsMarshal.AsSpan, GetValueRefOrNullRef, SetCount
    ExceptionDispatchInfo/  # Exception capture/rethrow preserving stack trace
    FormattableString/      # C# 6 string interpolation support
    RuntimeInformation/     # OSPlatform, Architecture, RuntimeInformation
    SystemTextJson/         # JSON serialization polyfill
    ...                     # (one directory per feature)
  System/                   # Shared type definitions and helpers
  Utilities/                # Internal utilities (method impl options, guards, etc.)
  build/                    # MSBuild .props/.targets for conditional compilation flags
```

Each feature directory follows the pattern `Features/<FeatureName>/System/<Namespace>/<TypeName>.cs` and is guarded by a `#if !SUPPORTS_<FEATURE>` conditional compilation directive that is set in the `build/` directory's `.props` files.

## Features

### Interfaces

- System
  - [IGrouping](https://learn.microsoft.com/dotnet/api/system.linq.igrouping-2)&lt;out TKey, TElement&gt;
  - [ILookup](https://learn.microsoft.com/dotnet/api/system.linq.ilookup-2)&lt;TKey, TElement&gt;
  - [IOrderedEnumerable](https://learn.microsoft.com/dotnet/api/system.linq.iorderedenumerable-1)&lt;TElement&gt;
  - [IParsable](https://learn.microsoft.com/dotnet/api/system.iparsable-1)
  - [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable)
  - [ISpanParsable](https://learn.microsoft.com/dotnet/api/system.ispanparsable-1)

- System.Collections
  - [IStructuralComparable](https://learn.microsoft.com/dotnet/api/system.collections.istructuralcomparable)
  - [IStructuralEquatable](https://learn.microsoft.com/dotnet/api/system.collections.istructuralequatable)

- System
  - [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable)

- System.Collections.Generic
  - [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1)&lt;T&gt;
  - [IAsyncEnumerator](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerator-1)&lt;T&gt;
  - [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1)&lt;T&gt;
  - [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)&lt;TKey, TValue&gt;
  - [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)&lt;T&gt;
  - [IReadOnlySet](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlyset-1)&lt;T&gt;
  - `ReadOnlyCollectionBuilder` (lets collection expressions create `IReadOnlyList<T>` and `IReadOnlyCollection<T>` before .NET 4.5)
  - [ISet](https://learn.microsoft.com/dotnet/api/system.collections.generic.iset-1)&lt;T&gt;

- System.Runtime.CompilerServices
  - [IAsyncStateMachine](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.iasyncstatemachine)
  - [ICriticalNotifyCompletion](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.icriticalnotifycompletion)
  - [INotifyCompletion](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.inotifycompletion)
  - [ITuple](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.ituple)

- System.Threading
  - [ITimer](https://learn.microsoft.com/dotnet/api/system.threading.itimer)

- System.Threading.Tasks.Sources
  - [IValueTaskSource](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.ivaluetasksource)
  - [IValueTaskSource](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.ivaluetasksource-1)&lt;TResult&gt;

- System.Windows.Input
  - [ICommand](https://learn.microsoft.com/dotnet/api/system.windows.input.icommand)

- System.ComponentModel
  - [INotifyDataErrorInfo](https://learn.microsoft.com/dotnet/api/system.componentmodel.inotifydataerrorinfo) (with [DataErrorsChangedEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.dataerrorschangedeventargs))

### Types

- System
  - [AggregateException](https://learn.microsoft.com/dotnet/api/system.aggregateexception)
  - [DateOnly](https://learn.microsoft.com/dotnet/api/system.dateonly)
  - [FormattableString](https://learn.microsoft.com/dotnet/api/system.formattablestring)
  - [Half](https://learn.microsoft.com/dotnet/api/system.half)
  - [HashCode](https://learn.microsoft.com/dotnet/api/system.hashcode) (polyfill for frameworks without Microsoft.Bcl.HashCode)
  - [Index](https://learn.microsoft.com/dotnet/api/system.index)
  - [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;T&gt; and [Progress](https://learn.microsoft.com/dotnet/api/system.progress-1)&lt;T&gt; (without the `ProgressChanged` event)
  - [Int128](https://learn.microsoft.com/dotnet/api/system.int128)
  - [Lazy](https://learn.microsoft.com/dotnet/api/system.lazy-1)&lt;T&gt;
  - [MathF](https://learn.microsoft.com/dotnet/api/system.mathf)
  - [OperatingSystem](https://learn.microsoft.com/dotnet/api/system.operatingsystem) (platform detection methods)
  - [Range](https://learn.microsoft.com/dotnet/api/system.range)
  - [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)&lt;T&gt;
  - [Span](https://learn.microsoft.com/dotnet/api/system.span-1)&lt;T&gt;
  - [TimeOnly](https://learn.microsoft.com/dotnet/api/system.timeonly)
  - [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)
  - [TimeZoneInfo](https://learn.microsoft.com/dotnet/api/system.timezoneinfo) (minimal stub for frameworks without native support)
  - [Tuple](https://learn.microsoft.com/dotnet/api/system.tuple)&lt;T&gt; (up to 8 types)
  - [UInt128](https://learn.microsoft.com/dotnet/api/system.uint128)
  - [ValueTuple](https://learn.microsoft.com/dotnet/api/system.valuetuple)&lt;T&gt; (up to 8 types)
  - [WeakReference](https://learn.microsoft.com/dotnet/api/system.weakreference-1)&lt;T&gt;

- System
  - [Memory](https://learn.microsoft.com/dotnet/api/system.memory-1)&lt;T&gt;
  - [ReadOnlyMemory](https://learn.microsoft.com/dotnet/api/system.readonlymemory-1)&lt;T&gt;
  - [MemoryHandle](https://learn.microsoft.com/dotnet/api/system.buffers.memoryhandle)
  - [SequencePosition](https://learn.microsoft.com/dotnet/api/system.sequenceposition)

- System.Buffers
  - [ArrayPool](https://learn.microsoft.com/dotnet/api/system.buffers.arraypool-1)&lt;T&gt;
  - [IMemoryOwner](https://learn.microsoft.com/dotnet/api/system.buffers.imemoryowner-1)&lt;T&gt;
  - [MemoryManager](https://learn.microsoft.com/dotnet/api/system.buffers.memorymanager-1)&lt;T&gt;
  - [MemoryPool](https://learn.microsoft.com/dotnet/api/system.buffers.memorypool-1)&lt;T&gt;
  - [NIndex](https://learn.microsoft.com/dotnet/api/system.buffers.nindex) (native integer index for tensors)
  - [NRange](https://learn.microsoft.com/dotnet/api/system.buffers.nrange) (native integer range for tensors)
  - [ReadOnlySequence](https://learn.microsoft.com/dotnet/api/system.buffers.readonlysequence-1)&lt;T&gt;
  - [ReadOnlySequenceSegment](https://learn.microsoft.com/dotnet/api/system.buffers.readonlysequencesegment-1)&lt;T&gt;
  - [SequenceReader](https://learn.microsoft.com/dotnet/api/system.buffers.sequencereader-1)&lt;T&gt;
  - [SearchValues](https://learn.microsoft.com/dotnet/api/system.buffers.searchvalues-1)&lt;T&gt;

- System.Buffers.Binary
  - [BinaryPrimitives](https://learn.microsoft.com/dotnet/api/system.buffers.binary.binaryprimitives)

- System.Collections.Concurrent
  - [ConcurrentBag](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentbag-1)&lt;T&gt;
  - [ConcurrentDictionary](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentdictionary-2)&lt;TKey, TValue&gt;
  - [ConcurrentQueue](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentqueue-1)&lt;T&gt;
  - [ConcurrentStack](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentstack-1)&lt;T&gt;
  - [EnumerablePartitionerOptions](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.enumerablepartitioneroptions)
  - [OrderablePartitioner](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.orderablepartitioner-1)&lt;TSource&gt;
  - [Partitioner](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.partitioner)
  - [Partitioner](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.partitioner-1)&lt;TSource&gt;

- System.Collections.Frozen
  - [FrozenDictionary](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozendictionary-2)&lt;TKey, TValue&gt;
  - [FrozenSet](https://learn.microsoft.com/dotnet/api/system.collections.frozen.frozenset-1)&lt;T&gt;

- System.Collections.Immutable (uses official package for net461+/netstandard2.0+/netcoreapp2.0+, polyfill for others)
  - [ImmutableArray](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutablearray-1)&lt;T&gt;
  - [ImmutableDictionary](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutabledictionary-2)&lt;TKey, TValue&gt;
  - [ImmutableHashSet](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutablehashset-1)&lt;T&gt;
  - [ImmutableList](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutablelist-1)&lt;T&gt;
  - [ImmutableQueue](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutablequeue-1)&lt;T&gt;
  - [ImmutableSortedDictionary](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutablesorteddictionary-2)&lt;TKey, TValue&gt;
  - [ImmutableSortedSet](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutablesortedset-1)&lt;T&gt;
  - [ImmutableStack](https://learn.microsoft.com/dotnet/api/system.collections.immutable.immutablestack-1)&lt;T&gt;

- System.Collections.Generic
  - [HashSet](https://learn.microsoft.com/dotnet/api/system.collections.generic.hashset-1)&lt;T&gt; (.NET Framework 2.0; a port of the one of .NET 10 with the members .NET Framework 3.5 has, so no `ISet<T>`)
  - [OrderedDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ordereddictionary-2)&lt;TKey, TValue&gt;
  - [SortedSet](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedset-1)&lt;T&gt; (.NET Framework 2.0 and 3.5; a port of the one of .NET 10 with the members .NET Framework 4.0 has, so `ISet<T>` but no `IReadOnlyCollection<T>`)
  - [PriorityQueue](https://learn.microsoft.com/dotnet/api/system.collections.generic.priorityqueue-2)&lt;TElement, TPriority&gt;
  - [ReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.readonlydictionary-2)&lt;TKey, TValue&gt;

- System.Collections.ObjectModel (.NET Framework 3.5 has these in `WindowsBase`: a project for it that names them references that assembly itself)
  - [ObservableCollection](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.observablecollection-1)&lt;T&gt;
  - [ReadOnlyObservableCollection](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.readonlyobservablecollection-1)&lt;T&gt;

- System.Collections.Specialized (.NET Framework 3.5 has these in `WindowsBase`: a project for it that names them references that assembly itself)
  - [INotifyCollectionChanged](https://learn.microsoft.com/dotnet/api/system.collections.specialized.inotifycollectionchanged)
  - [NotifyCollectionChangedAction](https://learn.microsoft.com/dotnet/api/system.collections.specialized.notifycollectionchangedaction)
  - [NotifyCollectionChangedEventArgs](https://learn.microsoft.com/dotnet/api/system.collections.specialized.notifycollectionchangedeventargs)
  - [NotifyCollectionChangedEventHandler](https://learn.microsoft.com/dotnet/api/system.collections.specialized.notifycollectionchangedeventhandler)

- System.Globalization
  - [CultureNotFoundException](https://learn.microsoft.com/dotnet/api/system.globalization.culturenotfoundexception) (.NET Framework 2.0 and 3.5 still throw its base `ArgumentException` for an unknown culture themselves: catch that to cover both)

- System.IO.Compression
  - [CompressionLevel](https://learn.microsoft.com/dotnet/api/system.io.compression.compressionlevel)
  - [ZLibStream](https://learn.microsoft.com/dotnet/api/system.io.compression.zlibstream) (.NET Framework before 4.5 compresses the same way at every level but `NoCompression`; on every .NET Framework `Flush` cannot force out what its `DeflateStream` still holds back)
  - [ZipArchive](https://learn.microsoft.com/dotnet/api/system.io.compression.ziparchive)
  - [ZipArchiveEntry](https://learn.microsoft.com/dotnet/api/system.io.compression.ziparchiveentry)
  - [ZipArchiveMode](https://learn.microsoft.com/dotnet/api/system.io.compression.ziparchivemode)
  - [ZipFile](https://learn.microsoft.com/dotnet/api/system.io.compression.zipfile)
  - [ZipFileExtensions](https://learn.microsoft.com/dotnet/api/system.io.compression.zipfileextensions)

- System.Linq
  - [Lookup](https://learn.microsoft.com/dotnet/api/system.linq.lookup-2)&lt;TKey, TElement&gt;

- System.Numerics
  - [BigInteger](https://learn.microsoft.com/dotnet/api/system.numerics.biginteger)
  - [BitOperations](https://learn.microsoft.com/dotnet/api/system.numerics.bitoperations)
  - [Complex](https://learn.microsoft.com/dotnet/api/system.numerics.complex)
  - [IAdditionOperators](https://learn.microsoft.com/dotnet/api/system.numerics.iadditionoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [IAdditiveIdentity](https://learn.microsoft.com/dotnet/api/system.numerics.iadditiveidentity-2)&lt;TSelf, TResult&gt; (marker interface)
  - [IBinaryInteger](https://learn.microsoft.com/dotnet/api/system.numerics.ibinaryinteger-1)&lt;TSelf&gt; (marker interface)
  - [IBinaryNumber](https://learn.microsoft.com/dotnet/api/system.numerics.ibinarynumber-1)&lt;TSelf&gt; (marker interface)
  - [IBitwiseOperators](https://learn.microsoft.com/dotnet/api/system.numerics.ibitwiseoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [IComparisonOperators](https://learn.microsoft.com/dotnet/api/system.numerics.icomparisonoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [IDecrementOperators](https://learn.microsoft.com/dotnet/api/system.numerics.idecrementoperators-1)&lt;TSelf&gt; (marker interface)
  - [IDivisionOperators](https://learn.microsoft.com/dotnet/api/system.numerics.idivisionoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [IEqualityOperators](https://learn.microsoft.com/dotnet/api/system.numerics.iequalityoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [IExponentialFunctions](https://learn.microsoft.com/dotnet/api/system.numerics.iexponentialfunctions-1)&lt;TSelf&gt; (marker interface)
  - [IFloatingPoint](https://learn.microsoft.com/dotnet/api/system.numerics.ifloatingpoint-1)&lt;TSelf&gt; (marker interface)
  - [IFloatingPointConstants](https://learn.microsoft.com/dotnet/api/system.numerics.ifloatingpointconstants-1)&lt;TSelf&gt; (marker interface)
  - [IFloatingPointIeee754](https://learn.microsoft.com/dotnet/api/system.numerics.ifloatingpointieee754-1)&lt;TSelf&gt; (marker interface)
  - [IHyperbolicFunctions](https://learn.microsoft.com/dotnet/api/system.numerics.ihyperbolicfunctions-1)&lt;TSelf&gt; (marker interface)
  - [IIncrementOperators](https://learn.microsoft.com/dotnet/api/system.numerics.iincrementoperators-1)&lt;TSelf&gt; (marker interface)
  - [ILogarithmicFunctions](https://learn.microsoft.com/dotnet/api/system.numerics.ilogarithmicfunctions-1)&lt;TSelf&gt; (marker interface)
  - [IMinMaxValue](https://learn.microsoft.com/dotnet/api/system.numerics.iminmaxvalue-1)&lt;TSelf&gt; (marker interface)
  - [IModulusOperators](https://learn.microsoft.com/dotnet/api/system.numerics.imodulusoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [IMultiplicativeIdentity](https://learn.microsoft.com/dotnet/api/system.numerics.imultiplicativeidentity-2)&lt;TSelf, TResult&gt; (marker interface)
  - [IMultiplyOperators](https://learn.microsoft.com/dotnet/api/system.numerics.imultiplyoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [INumber](https://learn.microsoft.com/dotnet/api/system.numerics.inumber-1)&lt;TSelf&gt; (marker interface)
  - [INumberBase](https://learn.microsoft.com/dotnet/api/system.numerics.inumberbase-1)&lt;TSelf&gt; (marker interface)
  - [IPowerFunctions](https://learn.microsoft.com/dotnet/api/system.numerics.ipowerfunctions-1)&lt;TSelf&gt; (marker interface)
  - [IRootFunctions](https://learn.microsoft.com/dotnet/api/system.numerics.irootfunctions-1)&lt;TSelf&gt; (marker interface)
  - [IShiftOperators](https://learn.microsoft.com/dotnet/api/system.numerics.ishiftoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [ISignedNumber](https://learn.microsoft.com/dotnet/api/system.numerics.isignednumber-1)&lt;TSelf&gt; (marker interface)
  - [ISubtractionOperators](https://learn.microsoft.com/dotnet/api/system.numerics.isubtractionoperators-3)&lt;TSelf, TOther, TResult&gt; (marker interface)
  - [ITrigonometricFunctions](https://learn.microsoft.com/dotnet/api/system.numerics.itrigonometricfunctions-1)&lt;TSelf&gt; (marker interface)
  - [IUnaryNegationOperators](https://learn.microsoft.com/dotnet/api/system.numerics.iunarynegationoperators-2)&lt;TSelf, TResult&gt; (marker interface)
  - [IUnaryPlusOperators](https://learn.microsoft.com/dotnet/api/system.numerics.iunaryplusoperators-2)&lt;TSelf, TResult&gt; (marker interface)
  - [IUnsignedNumber](https://learn.microsoft.com/dotnet/api/system.numerics.iunsignednumber-1)&lt;TSelf&gt; (marker interface)
  - [Matrix3x2](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2)
  - [Matrix4x4](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4)
  - [Plane](https://learn.microsoft.com/dotnet/api/system.numerics.plane)
  - [Quaternion](https://learn.microsoft.com/dotnet/api/system.numerics.quaternion)
  - [Vector](https://learn.microsoft.com/dotnet/api/system.numerics.vector) (.NET Framework 2.0 to 4.0; the members of .NET Core 3.1, the results of .NET 10)
  - [Vector](https://learn.microsoft.com/dotnet/api/system.numerics.vector-1)&lt;T&gt; (.NET Framework 2.0 to 4.0; 128 bits, without the constructors taking a `Span<T>` or `ReadOnlySpan<byte>`, which the official package lacks, too)
  - [Vector2](https://learn.microsoft.com/dotnet/api/system.numerics.vector2)
  - [Vector3](https://learn.microsoft.com/dotnet/api/system.numerics.vector3)
  - [Vector4](https://learn.microsoft.com/dotnet/api/system.numerics.vector4)

- System.Numerics.Tensors
  - [ReadOnlyTensorSpan](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.readonlytensorspan-1)&lt;T&gt;
  - [ReadOnlyTensorDimensionSpan](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.readonlytensordimensionspan-1)&lt;T&gt;
  - [Tensor](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.tensor) (static factory and operations)
  - [Tensor](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.tensor-1)&lt;T&gt;
  - [TensorDimensionSpan](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.tensordimensionspan-1)&lt;T&gt;
  - [TensorPrimitives](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.tensorprimitives)
  - [TensorSpan](https://learn.microsoft.com/dotnet/api/system.numerics.tensors.tensorspan-1)&lt;T&gt;

- System.Runtime.CompilerServices
  - [AsyncIteratorMethodBuilder](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.asynciteratormethodbuilder)
  - [AsyncTaskMethodBuilder](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.asynctaskmethodbuilder)&lt;T&gt;
  - [AsyncValueTaskMethodBuilder](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.asyncvaluetaskmethodbuilder)
  - [AsyncValueTaskMethodBuilder](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.asyncvaluetaskmethodbuilder-1)&lt;TResult&gt;
  - [ConditionalWeakTable](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.conditionalweaktable-2)&lt;TKey,TValue&gt;
  - [ConfiguredCancelableAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.configuredcancelableasyncenumerable-1)&lt;T&gt;
  - [ConfiguredTaskAwaitable](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.configuredtaskawaitable)&lt;T&gt;
  - [ConfiguredValueTaskAwaitable](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.configuredvaluetaskawaitable)
  - [ConfiguredValueTaskAwaitable](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.configuredvaluetaskawaitable-1)&lt;TResult&gt;
  - [IsExternalInit](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.isexternalinit)
  - [TaskAwaiter](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.taskawaiter)&lt;T&gt;
  - [Unsafe](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.unsafe)
  - [ValueTaskAwaiter](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.valuetaskawaiter)
  - [ValueTaskAwaiter](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.valuetaskawaiter-1)&lt;TResult&gt;

- System.Reflection
  - [NullabilityInfo](https://learn.microsoft.com/dotnet/api/system.reflection.nullabilityinfo)
  - [NullabilityInfoContext](https://learn.microsoft.com/dotnet/api/system.reflection.nullabilityinfocontext)
  - [NullabilityState](https://learn.microsoft.com/dotnet/api/system.reflection.nullabilitystate)
  - [TypeInfo](https://learn.microsoft.com/dotnet/api/system.reflection.typeinfo)

- System.Runtime.InteropServices
  - [Architecture](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.architecture)
  - [CollectionsMarshal](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.collectionsmarshal)
  - [MemoryMarshal](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.memorymarshal)
  - [NativeMemory](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.nativememory)
  - [OSPlatform](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.osplatform)
  - [RuntimeInformation](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.runtimeinformation)
  - [NativeLibrary](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.nativelibrary)
  - [DllImportSearchPath](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.dllimportsearchpath)

- System.Runtime.ExceptionServices
  - [ExceptionDispatchInfo](https://learn.microsoft.com/dotnet/api/system.runtime.exceptionservices.exceptiondispatchinfo)

- System.Runtime.Intrinsics
  - [Vector64](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector64)
  - [Vector64](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector64-1)&lt;T&gt;
  - [Vector128](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128)
  - [Vector128](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128-1)&lt;T&gt;
  - [Vector256](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector256)
  - [Vector256](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector256-1)&lt;T&gt;
  - [Vector512](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector512)
  - [Vector512](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector512-1)&lt;T&gt;

- System.Runtime.Intrinsics.Arm
  - [AdvSimd](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.arm.advsimd)
  - [ArmBase](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.arm.armbase)

- System.Runtime.Intrinsics.X86
  - [Aes](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.aes)
  - [Avx](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.avx)
  - [Avx2](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.avx2)
  - [Avx512F](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.avx512f)
  - [Bmi1](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.bmi1)
  - [Bmi2](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.bmi2)
  - [Lzcnt](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.lzcnt)
  - [Pclmulqdq](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.pclmulqdq)
  - [Popcnt](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.popcnt)
  - [Sse](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.sse)
  - [Sse2](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.sse2)
  - [Sse3](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.sse3)
  - [Sse41](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.sse41)
  - [Sse42](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.sse42)
  - [Ssse3](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.ssse3)
  - [X86Base](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86.x86base)

- System.Threading
  - [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken)
  - [CancellationTokenSource](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtokensource)
  - [CountdownEvent](https://learn.microsoft.com/dotnet/api/system.threading.countdownevent)
  - [Lock](https://learn.microsoft.com/dotnet/api/system.threading.lock)
  - [LockRecursionException](https://learn.microsoft.com/dotnet/api/system.threading.lockrecursionexception)
  - [LockRecursionPolicy](https://learn.microsoft.com/dotnet/api/system.threading.lockrecursionpolicy)
  - [ManualResetEventSlim](https://learn.microsoft.com/dotnet/api/system.threading.manualreseteventslim)
  - [PeriodicTimer](https://learn.microsoft.com/dotnet/api/system.threading.periodictimer)
  - [ReaderWriterLockSlim](https://learn.microsoft.com/dotnet/api/system.threading.readerwriterlockslim)
  - [SemaphoreSlim](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim)
  - [SpinLock](https://learn.microsoft.com/dotnet/api/system.threading.spinlock)
  - [SpinWait](https://learn.microsoft.com/dotnet/api/system.threading.spinwait)
  - [ThreadLocal](https://learn.microsoft.com/dotnet/api/system.threading.threadlocal-1)&lt;T&gt;
  - [Volatile](https://learn.microsoft.com/dotnet/api/system.threading.volatile)

- System.Threading.Tasks
  - [Parallel](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel)
  - [ParallelLoopResult](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallelloopresult)
  - [ParallelLoopState](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallelloopstate)
  - [ParallelOptions](https://learn.microsoft.com/dotnet/api/system.threading.tasks.paralleloptions)
  - [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task)
  - [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)&lt;TResult&gt;
  - [TaskCompletionSource](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcompletionsource-1)&lt;TResult&gt;
  - [TaskContinuationOptions](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcontinuationoptions)
  - [TaskCreationOptions](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcreationoptions)
  - [TaskFactory](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskfactory)
  - [TaskScheduler](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskscheduler)
  - [TaskStatus](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskstatus)
  - [UnobservedTaskExceptionEventArgs](https://learn.microsoft.com/dotnet/api/system.threading.tasks.unobservedtaskexceptioneventargs)
  - [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask)
  - [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask-1)&lt;TResult&gt;

- System.Threading.Tasks.Sources
  - [ManualResetValueTaskSourceCore](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.manualresetvaluetasksourcecore-1)&lt;TResult&gt;
  - [ValueTaskSourceOnCompletedFlags](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.valuetasksourceoncompletedflags)
  - [ValueTaskSourceStatus](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.valuetasksourcestatus)

- System.Collections.Generic
  - [ReferenceEqualityComparer](https://learn.microsoft.com/dotnet/api/system.collections.generic.referenceequalitycomparer)

- System.IO
  - [EnumerationOptions](https://learn.microsoft.com/dotnet/api/system.io.enumerationoptions)

- System.IO.Enumeration
  - [FileSystemName](https://learn.microsoft.com/dotnet/api/system.io.enumeration.filesystemname)

- System.Text
  - [CompositeFormat](https://learn.microsoft.com/dotnet/api/system.text.compositeformat)

- System.Text.RegularExpressions
  - [RegexMatchTimeoutException](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regexmatchtimeoutexception)

- System.Text.Json (uses official package for net462+/netstandard2.0+/netcoreapp3.0+, polyfill for others)
  - [JsonDocument](https://learn.microsoft.com/dotnet/api/system.text.json.jsondocument)
  - [JsonElement](https://learn.microsoft.com/dotnet/api/system.text.json.jsonelement)
  - [JsonException](https://learn.microsoft.com/dotnet/api/system.text.json.jsonexception)
  - [JsonNamingPolicy](https://learn.microsoft.com/dotnet/api/system.text.json.jsonnamingpolicy)
  - [JsonProperty](https://learn.microsoft.com/dotnet/api/system.text.json.jsonproperty)
  - [JsonSerializer](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializer)
  - [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions)
  - [JsonTokenType](https://learn.microsoft.com/dotnet/api/system.text.json.jsontokentype)
  - [JsonValueKind](https://learn.microsoft.com/dotnet/api/system.text.json.jsonvaluekind)
  - [Utf8JsonReader](https://learn.microsoft.com/dotnet/api/system.text.json.utf8jsonreader)
  - [Utf8JsonWriter](https://learn.microsoft.com/dotnet/api/system.text.json.utf8jsonwriter)

- System.Text.Json.Serialization
  - [JsonConverter](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverter)
  - [JsonConverterAttribute](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonconverterattribute)
  - [JsonIgnoreAttribute](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonignoreattribute)
  - [JsonIgnoreCondition](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonignorecondition)
  - [JsonIncludeAttribute](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonincludeattribute)
  - [JsonPropertyNameAttribute](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonpropertynameattribute)
  - [JsonRequiredAttribute](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.jsonrequiredattribute)

- System.Net.Http
  - [HttpContent](https://learn.microsoft.com/dotnet/api/system.net.http.httpcontent) (ReadAsStream polyfill)

- System.Web
  - [HttpContext](https://learn.microsoft.com/dotnet/api/system.web.httpcontext) (minimal polyfill for .NET Core)
  - [HttpCookie](https://learn.microsoft.com/dotnet/api/system.web.httpcookie) (minimal polyfill for .NET Core)
  - [HttpCookieCollection](https://learn.microsoft.com/dotnet/api/system.web.httpcookiecollection) (minimal polyfill for .NET Core)
  - [HttpRequest](https://learn.microsoft.com/dotnet/api/system.web.httprequest) (minimal polyfill for .NET Core)
  - [HttpResponse](https://learn.microsoft.com/dotnet/api/system.web.httpresponse) (minimal polyfill for .NET Core)

- System.IO.Hashing
  - [Crc32](https://learn.microsoft.com/dotnet/api/system.io.hashing.crc32)
  - [Crc64](https://learn.microsoft.com/dotnet/api/system.io.hashing.crc64)
  - [XxHash32](https://learn.microsoft.com/dotnet/api/system.io.hashing.xxhash32)
  - [XxHash64](https://learn.microsoft.com/dotnet/api/system.io.hashing.xxhash64)
  - [XxHash128](https://learn.microsoft.com/dotnet/api/system.io.hashing.xxhash128)

- System.Linq.Expressions
  - [BinaryExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.binaryexpression)
  - [BlockExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.blockexpression)
  - [CatchBlock](https://learn.microsoft.com/dotnet/api/system.linq.expressions.catchblock)
  - [ConditionalExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.conditionalexpression)
  - [ConstantExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.constantexpression)
  - [DefaultExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.defaultexpression)
  - [DynamicExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.dynamicexpression)
  - [ElementInit](https://learn.microsoft.com/dotnet/api/system.linq.expressions.elementinit)
  - [Expression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.expression)
  - [Expression&lt;TDelegate&gt;](https://learn.microsoft.com/dotnet/api/system.linq.expressions.expression-1)
  - [ExpressionType](https://learn.microsoft.com/dotnet/api/system.linq.expressions.expressiontype)
  - [ExpressionVisitor](https://learn.microsoft.com/dotnet/api/system.linq.expressions.expressionvisitor)
  - [GotoExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.gotoexpression)
  - [GotoExpressionKind](https://learn.microsoft.com/dotnet/api/system.linq.expressions.gotoexpressionkind)
  - [IndexExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.indexexpression)
  - [InvocationExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.invocationexpression)
  - [LabelExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.labelexpression)
  - [LabelTarget](https://learn.microsoft.com/dotnet/api/system.linq.expressions.labeltarget)
  - [LambdaExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.lambdaexpression)
  - [ListInitExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.listinitexpression)
  - [LoopExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.loopexpression)
  - [MemberAssignment](https://learn.microsoft.com/dotnet/api/system.linq.expressions.memberassignment)
  - [MemberBinding](https://learn.microsoft.com/dotnet/api/system.linq.expressions.memberbinding)
  - [MemberBindingType](https://learn.microsoft.com/dotnet/api/system.linq.expressions.memberbindingtype)
  - [MemberExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.memberexpression)
  - [MemberInitExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.memberinitexpression)
  - [MemberListBinding](https://learn.microsoft.com/dotnet/api/system.linq.expressions.memberlistbinding)
  - [MemberMemberBinding](https://learn.microsoft.com/dotnet/api/system.linq.expressions.membermemberbinding)
  - [MethodCallExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.methodcallexpression)
  - [NewArrayExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.newarrayexpression)
  - [NewExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.newexpression)
  - [ParameterExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.parameterexpression)
  - [SwitchCase](https://learn.microsoft.com/dotnet/api/system.linq.expressions.switchcase)
  - [SwitchExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.switchexpression)
  - [TryExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.tryexpression)
  - [TypeBinaryExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.typebinaryexpression)
  - [UnaryExpression](https://learn.microsoft.com/dotnet/api/system.linq.expressions.unaryexpression)

- System.Dynamic
  - [BinaryOperationBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.binaryoperationbinder)
  - [BindingRestrictions](https://learn.microsoft.com/dotnet/api/system.dynamic.bindingrestrictions)
  - [CallInfo](https://learn.microsoft.com/dotnet/api/system.dynamic.callinfo)
  - [ConvertBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.convertbinder)
  - [CreateInstanceBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.createinstancebinder)
  - [DeleteIndexBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.deleteindexbinder)
  - [DeleteMemberBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.deletememberbinder)
  - [DynamicMetaObject](https://learn.microsoft.com/dotnet/api/system.dynamic.dynamicmetaobject)
  - [DynamicMetaObjectBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.dynamicmetaobjectbinder)
  - [DynamicObject](https://learn.microsoft.com/dotnet/api/system.dynamic.dynamicobject)
  - [ExpandoObject](https://learn.microsoft.com/dotnet/api/system.dynamic.expandoobject)
  - [GetIndexBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.getindexbinder)
  - [GetMemberBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.getmemberbinder)
  - [IDynamicMetaObjectProvider](https://learn.microsoft.com/dotnet/api/system.dynamic.idynamicmetaobjectprovider)
  - [InvokeBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.invokebinder)
  - [InvokeMemberBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.invokememberbinder)
  - [SetIndexBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.setindexbinder)
  - [SetMemberBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.setmemberbinder)
  - [UnaryOperationBinder](https://learn.microsoft.com/dotnet/api/system.dynamic.unaryoperationbinder)

- System.Runtime.CompilerServices (Dynamic Support)
  - [CallSite](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.callsite)
  - [CallSite&lt;T&gt;](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.callsite-1)
  - [CallSiteBinder](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.callsitebinder)

- System.Diagnostics
  - [UnreachableException](https://learn.microsoft.com/dotnet/api/system.diagnostics.unreachableexception)

### Attributes

- System.Diagnostics
  - [StackTraceHidden](https://learn.microsoft.com/dotnet/api/system.diagnostics.stacktracehiddenattribute)

- System.Diagnostics.CodeAnalysis
  - [AllowNull](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.allownullattribute)
  - [ConstantExpected](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.constantexpectedattribute)
  - [DisallowNull](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.disallownullattribute)
  - [DoesNotReturn](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.doesnotreturnattribute)
  - [DoesNotReturnIf](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.doesnotreturnifattribute)
  - [DynamicallyAccessedMembers](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.dynamicallyaccessedmembersattribute)
  - [Experimental](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.experimentalattribute)
  - [MaybeNull](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.maybenullattribute)
  - [MaybeNullWhen](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.maybenullwhenattribute)
  - [MemberNotNull](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.membernotnullattribute)
  - [MemberNotNullWhen](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.membernotnullwhenattribute)
  - [NotNull](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.notnullattribute)
  - [NotNullWhen](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.notnullwhenattribute)
  - [RequiresDynamicCode](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.requiresdynamiccodeattribute)
  - [RequiresUnreferencedCode](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.requiresunreferencedcodeattribute)
  - [SetsRequiredMembers](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.setsrequiredmembersattribute)
  - [StringSyntax](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.stringsyntaxattribute)
  - [UnscopedRef](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis.unscopedrefattribute)

- System.Runtime.CompilerServices
  - [AsyncIteratorStateMachine](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.asynciteratorstatemachineattribute)
  - [AsyncMethodBuilder](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.asyncmethodbuilderattribute)
  - [CallerArgumentExpression](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.callerargumentexpressionattribute)
  - [CallerFilePath](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.callerfilepathattribute)
  - [CallerLineNumber](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.callerlinenumberattribute)
  - [CallerMemberName](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.callermembernameattribute)
  - [CollectionBuilder](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.collectionbuilderattribute)
  - [CompilerFeatureRequired](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.compilerfeaturerequiredattribute)
  - [EnumeratorCancellation](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.enumeratorcancellationattribute)
  - [Extension](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.extensionattribute)
  - [InlineArray](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.inlinearrayattribute)
  - [InterpolatedStringHandler](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.interpolatedstringhandlerattribute)
  - [InterpolatedStringHandlerArgument](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.interpolatedstringhandlerargumentattribute)
  - [ModuleInitializer](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.moduleinitializerattribute)
  - [OverloadResolutionPriority](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.overloadresolutionpriorityattribute)
  - [RefSafetyRules](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.refsafetyrulesattribute)
  - [RequiredMember](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.requiredmemberattribute)
  - [RequiresLocation](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.requireslocationattribute)
  - [SkipLocalsInit](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.skiplocalsinitattribute)
  - [TupleElementNames](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.tupleelementnamesattribute)

- System.Runtime.InteropServices
  - [UnmanagedCallersOnly](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.unmanagedcallersonlyattribute)

### Delegates

- System
  - [Func](https://learn.microsoft.com/dotnet/api/system.func-1)&lt;T&gt; (up to 16 types)
  - [Action](https://learn.microsoft.com/dotnet/api/system.action)&lt;T&gt; (up to 16 types)

### Static Methods

- System.Array
  - T[] [Empty](https://learn.microsoft.com/dotnet/api/system.array.empty)&lt;T&gt;()
  - void [Fill](https://learn.microsoft.com/dotnet/api/system.array.fill#system-array-fill-1%28-0%28%29--0%29)&lt;T&gt;(T[] array, T value)
  - void [Fill](https://learn.microsoft.com/dotnet/api/system.array.fill#system-array-fill-1%28-0%28%29--0-system-int32-system-int32%29)&lt;T&gt;(T[] array, T value, int startIndex, int count)
  - int [MaxLength](https://learn.microsoft.com/dotnet/api/system.array.maxlength) (static property)

- System.BitConverter
  - bool [TryWriteBytes](https://learn.microsoft.com/dotnet/api/system.bitconverter.trywritebytes)(Span&lt;byte&gt; destination, int value)
  - bool [TryWriteBytes](https://learn.microsoft.com/dotnet/api/system.bitconverter.trywritebytes)(Span&lt;byte&gt; destination, long value)
  - bool [TryWriteBytes](https://learn.microsoft.com/dotnet/api/system.bitconverter.trywritebytes)(Span&lt;byte&gt; destination, short value)
  - bool [TryWriteBytes](https://learn.microsoft.com/dotnet/api/system.bitconverter.trywritebytes)(Span&lt;byte&gt; destination, float value)
  - bool [TryWriteBytes](https://learn.microsoft.com/dotnet/api/system.bitconverter.trywritebytes)(Span&lt;byte&gt; destination, double value)

- System.Char
  - bool [IsAscii](https://learn.microsoft.com/dotnet/api/system.char.isascii)(char c)
  - bool [IsAsciiDigit](https://learn.microsoft.com/dotnet/api/system.char.isasciidigit)(char c)
  - bool [IsAsciiLetter](https://learn.microsoft.com/dotnet/api/system.char.isasciiletter)(char c)
  - bool [IsAsciiLetterLower](https://learn.microsoft.com/dotnet/api/system.char.isasciiletterlower)(char c)
  - bool [IsAsciiLetterUpper](https://learn.microsoft.com/dotnet/api/system.char.isasciiletterupper)(char c)
  - bool [IsAsciiHexDigit](https://learn.microsoft.com/dotnet/api/system.char.isasciihexdigit)(char c)
  - bool [IsAsciiHexDigitLower](https://learn.microsoft.com/dotnet/api/system.char.isasciihexdigitlower)(char c)
  - bool [IsAsciiHexDigitUpper](https://learn.microsoft.com/dotnet/api/system.char.isasciihexdigitupper)(char c)

- System.Buffers.Text.Base64
  - bool [IsValid](https://learn.microsoft.com/dotnet/api/system.buffers.text.base64.isvalid#system-buffers-text-base64-isvalid%28system-readonlyspan%28%28system-char%29%29%29)(ReadOnlySpan&lt;char&gt; base64Text)
  - bool [IsValid](https://learn.microsoft.com/dotnet/api/system.buffers.text.base64.isvalid#system-buffers-text-base64-isvalid%28system-readonlyspan%28%28system-char%29%29-system-int32%40%29)(ReadOnlySpan&lt;char&gt; base64Text, out int decodedLength)
  - bool [IsValid](https://learn.microsoft.com/dotnet/api/system.buffers.text.base64.isvalid#system-buffers-text-base64-isvalid%28system-readonlyspan%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; base64TextUtf8)
  - bool [IsValid](https://learn.microsoft.com/dotnet/api/system.buffers.text.base64.isvalid#system-buffers-text-base64-isvalid%28system-readonlyspan%28%28system-byte%29%29-system-int32%40%29)(ReadOnlySpan&lt;byte&gt; base64TextUtf8, out int decodedLength)

- System.Collections.ObjectModel.ReadOnlyCollection&lt;T&gt;
  - ReadOnlyCollection&lt;T&gt; [Empty](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.readonlycollection-1.empty) (static property)

- System.Collections.ObjectModel.ReadOnlyDictionary&lt;TKey,TValue&gt;
  - ReadOnlyDictionary&lt;TKey,TValue&gt; [Empty](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.readonlydictionary-2.empty) (static property)

- System.Collections.ObjectModel.ReadOnlyObservableCollection&lt;T&gt;
  - ReadOnlyObservableCollection&lt;T&gt; [Empty](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel.readonlyobservablecollection-1.empty) (static property, from .NET Framework 4.0 on)

- System.Convert
  - string [ToHexString](https://learn.microsoft.com/dotnet/api/system.convert.tohexstring)(byte[] inArray)
  - string [ToHexString](https://learn.microsoft.com/dotnet/api/system.convert.tohexstring)(byte[] inArray, int offset, int length)
  - string [ToHexString](https://learn.microsoft.com/dotnet/api/system.convert.tohexstring)(ReadOnlySpan&lt;byte&gt; bytes)
  - byte[] [FromHexString](https://learn.microsoft.com/dotnet/api/system.convert.fromhexstring)(string s)
  - byte[] [FromHexString](https://learn.microsoft.com/dotnet/api/system.convert.fromhexstring)(ReadOnlySpan&lt;char&gt; chars)
  - string [ToBase64String](https://learn.microsoft.com/dotnet/api/system.convert.tobase64string#system-convert-tobase64string%28system-readonlyspan%28%28system-byte%29%29-system-base64formattingoptions%29)(ReadOnlySpan&lt;byte&gt; bytes, Base64FormattingOptions options = Base64FormattingOptions.None)

- System.Guid
  - Guid [CreateVersion7](https://learn.microsoft.com/dotnet/api/system.guid.createversion7#system-guid-createversion7)()
  - Guid [CreateVersion7](https://learn.microsoft.com/dotnet/api/system.guid.createversion7#system-guid-createversion7%28system-datetimeoffset%29)(DateTimeOffset timestamp)
  - bool [TryParse](https://learn.microsoft.com/dotnet/api/system.guid.tryparse#system-guid-tryparse%28system-readonlyspan%28%28system-char%29%29-system-guid%40%29)(ReadOnlySpan&lt;char&gt; input, out Guid result)
  - Guid [Parse](https://learn.microsoft.com/dotnet/api/system.guid.parse#system-guid-parse%28system-readonlyspan%28%28system-char%29%29%29)(ReadOnlySpan&lt;char&gt; input)

- System.IO.File
  - IEnumerable&lt;string&gt; [ReadLines](https://learn.microsoft.com/dotnet/api/system.io.file.readlines#system-io-file-readlines%28system-string%29)(string path)
  - IEnumerable&lt;string&gt; [ReadLines](https://learn.microsoft.com/dotnet/api/system.io.file.readlines#system-io-file-readlines%28system-string-system-text-encoding%29)(string path, Encoding encoding)
  - Task&lt;byte[]&gt; [ReadAllBytesAsync](https://learn.microsoft.com/dotnet/api/system.io.file.readallbytesasync)(string path, CancellationToken cancellationToken = default)
  - Task&lt;string&gt; [ReadAllTextAsync](https://learn.microsoft.com/dotnet/api/system.io.file.readalltextasync)(string path, CancellationToken cancellationToken = default)
  - Task&lt;string&gt; [ReadAllTextAsync](https://learn.microsoft.com/dotnet/api/system.io.file.readalltextasync)(string path, Encoding encoding, CancellationToken cancellationToken = default)
  - Task&lt;string[]&gt; [ReadAllLinesAsync](https://learn.microsoft.com/dotnet/api/system.io.file.readalllinesasync)(string path, CancellationToken cancellationToken = default)
  - Task&lt;string[]&gt; [ReadAllLinesAsync](https://learn.microsoft.com/dotnet/api/system.io.file.readalllinesasync)(string path, Encoding encoding, CancellationToken cancellationToken = default)
  - Task [WriteAllBytesAsync](https://learn.microsoft.com/dotnet/api/system.io.file.writeallbytesasync)(string path, byte[] bytes, CancellationToken cancellationToken = default)
  - Task [WriteAllTextAsync](https://learn.microsoft.com/dotnet/api/system.io.file.writealltextasync)(string path, string? contents, CancellationToken cancellationToken = default)
  - Task [WriteAllTextAsync](https://learn.microsoft.com/dotnet/api/system.io.file.writealltextasync)(string path, string? contents, Encoding encoding, CancellationToken cancellationToken = default)
  - Task [WriteAllLinesAsync](https://learn.microsoft.com/dotnet/api/system.io.file.writealllinesasync)(string path, IEnumerable&lt;string&gt; contents, CancellationToken cancellationToken = default)
  - Task [WriteAllLinesAsync](https://learn.microsoft.com/dotnet/api/system.io.file.writealllinesasync)(string path, IEnumerable&lt;string&gt; contents, Encoding encoding, CancellationToken cancellationToken = default)
  - void [Move](https://learn.microsoft.com/dotnet/api/system.io.file.move#system-io-file-move%28system-string-system-string-system-boolean%29)(string sourceFileName, string destFileName, bool overwrite)

- System.IO.Path
  - string [Join](https://learn.microsoft.com/dotnet/api/system.io.path.join#system-io-path-join%28system-string-system-string%29)(string path1, string path2)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.io.path.join#system-io-path-join%28system-string-system-string-system-string%29)(string path1, string path2, string path3)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.io.path.join#system-io-path-join%28system-string-system-string-system-string-system-string%29)(string path1, string path2, string path3, string path4)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.io.path.join#system-io-path-join%28system-string%28%29%29)(params string[] paths)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.io.path.join)(ReadOnlySpan&lt;char&gt; path1, ReadOnlySpan&lt;char&gt; path2)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.io.path.join)(ReadOnlySpan&lt;char&gt; path1, ReadOnlySpan&lt;char&gt; path2, ReadOnlySpan&lt;char&gt; path3)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.io.path.join)(ReadOnlySpan&lt;char&gt; path1, ReadOnlySpan&lt;char&gt; path2, ReadOnlySpan&lt;char&gt; path3, ReadOnlySpan&lt;char&gt; path4)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.io.path.join)(params ReadOnlySpan&lt;string?&gt; paths)
  - bool [TryJoin](https://learn.microsoft.com/dotnet/api/system.io.path.tryjoin)(ReadOnlySpan&lt;char&gt; path1, ReadOnlySpan&lt;char&gt; path2, Span&lt;char&gt; destination, out int charsWritten)
  - bool [TryJoin](https://learn.microsoft.com/dotnet/api/system.io.path.tryjoin)(ReadOnlySpan&lt;char&gt; path1, ReadOnlySpan&lt;char&gt; path2, ReadOnlySpan&lt;char&gt; path3, Span&lt;char&gt; destination, out int charsWritten)
  - string [Combine](https://learn.microsoft.com/dotnet/api/system.io.path.combine#system-io-path-combine%28system-string-system-string-system-string%29)(string path1, string path2, string path3)
  - string [Combine](https://learn.microsoft.com/dotnet/api/system.io.path.combine#system-io-path-combine%28system-string-system-string-system-string-system-string%29)(string path1, string path2, string path3, string path4)
  - string [Combine](https://learn.microsoft.com/dotnet/api/system.io.path.combine#system-io-path-combine%28system-string%28%29%29)(params string[] paths)
  - string [Combine](https://learn.microsoft.com/dotnet/api/system.io.path.combine)(params ReadOnlySpan&lt;string&gt; paths)
  - string [GetFullPath](https://learn.microsoft.com/dotnet/api/system.io.path.getfullpath)(string path, string basePath)
  - ReadOnlySpan&lt;char&gt; [GetDirectoryName](https://learn.microsoft.com/dotnet/api/system.io.path.getdirectoryname)(ReadOnlySpan&lt;char&gt; path)
  - ReadOnlySpan&lt;char&gt; [GetFileName](https://learn.microsoft.com/dotnet/api/system.io.path.getfilename)(ReadOnlySpan&lt;char&gt; path)
  - ReadOnlySpan&lt;char&gt; [GetFileNameWithoutExtension](https://learn.microsoft.com/dotnet/api/system.io.path.getfilenamewithoutextension)(ReadOnlySpan&lt;char&gt; path)
  - ReadOnlySpan&lt;char&gt; [GetExtension](https://learn.microsoft.com/dotnet/api/system.io.path.getextension)(ReadOnlySpan&lt;char&gt; path)
  - ReadOnlySpan&lt;char&gt; [GetPathRoot](https://learn.microsoft.com/dotnet/api/system.io.path.getpathroot)(ReadOnlySpan&lt;char&gt; path)
  - bool [HasExtension](https://learn.microsoft.com/dotnet/api/system.io.path.hasextension)(ReadOnlySpan&lt;char&gt; path)
  - bool [IsPathRooted](https://learn.microsoft.com/dotnet/api/system.io.path.ispathrooted)(ReadOnlySpan&lt;char&gt; path)
  - string [GetRelativePath](https://learn.microsoft.com/dotnet/api/system.io.path.getrelativepath)(string relativeTo, string path)
  - bool [IsPathFullyQualified](https://learn.microsoft.com/dotnet/api/system.io.path.ispathfullyqualified)(string path)
  - bool [IsPathFullyQualified](https://learn.microsoft.com/dotnet/api/system.io.path.ispathfullyqualified)(ReadOnlySpan&lt;char&gt; path)
  - bool [Exists](https://learn.microsoft.com/dotnet/api/system.io.path.exists)(string? path)
  - bool [EndsInDirectorySeparator](https://learn.microsoft.com/dotnet/api/system.io.path.endsindirectoryseparator)(string? path)
  - bool [EndsInDirectorySeparator](https://learn.microsoft.com/dotnet/api/system.io.path.endsindirectoryseparator)(ReadOnlySpan&lt;char&gt; path)
  - string [TrimEndingDirectorySeparator](https://learn.microsoft.com/dotnet/api/system.io.path.trimendingdirectoryseparator)(string? path)
  - ReadOnlySpan&lt;char&gt; [TrimEndingDirectorySeparator](https://learn.microsoft.com/dotnet/api/system.io.path.trimendingdirectoryseparator)(ReadOnlySpan&lt;char&gt; path)

- System.Math
  - T [Clamp](https://learn.microsoft.com/dotnet/api/system.math.clamp)(T value, T min, T max) - for byte, sbyte, short, ushort, int, uint, long, ulong, float, double, decimal
  - double [BitDecrement](https://learn.microsoft.com/dotnet/api/system.math.bitdecrement)(double x)
  - double [BitIncrement](https://learn.microsoft.com/dotnet/api/system.math.bitincrement)(double x)
  - double [CopySign](https://learn.microsoft.com/dotnet/api/system.math.copysign)(double x, double y)
  - double [FusedMultiplyAdd](https://learn.microsoft.com/dotnet/api/system.math.fusedmultiplyadd)(double x, double y, double z)
  - double [ScaleB](https://learn.microsoft.com/dotnet/api/system.math.scaleb)(double x, int n)
  - int [ILogB](https://learn.microsoft.com/dotnet/api/system.math.ilogb)(double x)
  - double [ReciprocalEstimate](https://learn.microsoft.com/dotnet/api/system.math.reciprocalestimate)(double x)
  - double [ReciprocalSqrtEstimate](https://learn.microsoft.com/dotnet/api/system.math.reciprocalsqrtestimate)(double x)
  - double [Asinh](https://learn.microsoft.com/dotnet/api/system.math.asinh)(double x)
  - double [Acosh](https://learn.microsoft.com/dotnet/api/system.math.acosh)(double x)
  - double [Atanh](https://learn.microsoft.com/dotnet/api/system.math.atanh)(double x)
  - double [Cbrt](https://learn.microsoft.com/dotnet/api/system.math.cbrt)(double x)
  - double [Log2](https://learn.microsoft.com/dotnet/api/system.math.log2)(double x)
  - Int128 [BigMul](https://learn.microsoft.com/dotnet/api/system.math.bigmul#system-math-bigmul%28system-int64-system-int64%29)(long a, long b)
  - UInt128 [BigMul](https://learn.microsoft.com/dotnet/api/system.math.bigmul#system-math-bigmul%28system-uint64-system-uint64%29)(ulong a, ulong b)

- System.MathF
  - float [BitDecrement](https://learn.microsoft.com/dotnet/api/system.mathf.bitdecrement)(float x)
  - float [BitIncrement](https://learn.microsoft.com/dotnet/api/system.mathf.bitincrement)(float x)
  - float [CopySign](https://learn.microsoft.com/dotnet/api/system.mathf.copysign)(float x, float y)
  - float [FusedMultiplyAdd](https://learn.microsoft.com/dotnet/api/system.mathf.fusedmultiplyadd)(float x, float y, float z)
  - int [ILogB](https://learn.microsoft.com/dotnet/api/system.mathf.ilogb)(float x)
  - float [MaxMagnitude](https://learn.microsoft.com/dotnet/api/system.mathf.maxmagnitude)(float x, float y)
  - float [MinMagnitude](https://learn.microsoft.com/dotnet/api/system.mathf.minmagnitude)(float x, float y)
  - float [ReciprocalEstimate](https://learn.microsoft.com/dotnet/api/system.mathf.reciprocalestimate)(float x)
  - float [ReciprocalSqrtEstimate](https://learn.microsoft.com/dotnet/api/system.mathf.reciprocalsqrtestimate)(float x)
  - float [ScaleB](https://learn.microsoft.com/dotnet/api/system.mathf.scaleb)(float x, int n)
  - float [Asinh](https://learn.microsoft.com/dotnet/api/system.mathf.asinh)(float x)
  - float [Acosh](https://learn.microsoft.com/dotnet/api/system.mathf.acosh)(float x)
  - float [Atanh](https://learn.microsoft.com/dotnet/api/system.mathf.atanh)(float x)
  - float [Cbrt](https://learn.microsoft.com/dotnet/api/system.mathf.cbrt)(float x)
  - float [Log2](https://learn.microsoft.com/dotnet/api/system.mathf.log2)(float x)

- System.DateTime
  - DateTime [UnixEpoch](https://learn.microsoft.com/dotnet/api/system.datetime.unixepoch)
  - DateTime [Parse](https://learn.microsoft.com/dotnet/api/system.datetime.parse#system-datetime-parse%28system-readonlyspan%28%28system-char%29%29-system-iformatprovider-system-globalization-datetimestyles%29)
  - DateTime [ParseExact](https://learn.microsoft.com/dotnet/api/system.datetime.parseexact)
  - bool [TryParse](https://learn.microsoft.com/dotnet/api/system.datetime.tryparse)
  - bool [TryParseExact](https://learn.microsoft.com/dotnet/api/system.datetime.tryparseexact)
  - DateTime [FromDateAndTime](https://learn.microsoft.com/dotnet/api/system.datetime.-ctor#system-datetime-ctor%28system-dateonly-system-timeonly%29)

- System.Single (float)
  - bool [IsFinite](https://learn.microsoft.com/dotnet/api/system.single.isfinite)
  - bool [IsNegative](https://learn.microsoft.com/dotnet/api/system.single.isnegative)
  - bool [IsNormal](https://learn.microsoft.com/dotnet/api/system.single.isnormal)
  - bool [IsSubnormal](https://learn.microsoft.com/dotnet/api/system.single.issubnormal)
  - float [Lerp](https://learn.microsoft.com/dotnet/api/system.single.lerp)
  - float [DegreesToRadians](https://learn.microsoft.com/dotnet/api/system.single.degreestoradians)
  - float [RadiansToDegrees](https://learn.microsoft.com/dotnet/api/system.single.radianstodegrees)

- System.Double (double)
  - bool [IsFinite](https://learn.microsoft.com/dotnet/api/system.double.isfinite)
  - bool [IsNegative](https://learn.microsoft.com/dotnet/api/system.double.isnegative)
  - bool [IsNormal](https://learn.microsoft.com/dotnet/api/system.double.isnormal)
  - bool [IsSubnormal](https://learn.microsoft.com/dotnet/api/system.double.issubnormal)

- System.Random
  - Random [Shared](https://learn.microsoft.com/dotnet/api/system.random.shared) (static property)

- System.Security.Cryptography.RandomNumberGenerator
  - int [GetInt32](https://learn.microsoft.com/dotnet/api/system.security.cryptography.randomnumbergenerator.getint32#system-security-cryptography-randomnumbergenerator-getint32%28system-int32%29)(int toExclusive)
  - int [GetInt32](https://learn.microsoft.com/dotnet/api/system.security.cryptography.randomnumbergenerator.getint32#system-security-cryptography-randomnumbergenerator-getint32%28system-int32-system-int32%29)(int fromInclusive, int toExclusive)
  - void [GetBytes](https://learn.microsoft.com/dotnet/api/system.security.cryptography.randomnumbergenerator.getbytes#system-security-cryptography-randomnumbergenerator-getbytes%28system-byte%5B%5D%29)(byte[] data)
  - void [GetBytes](https://learn.microsoft.com/dotnet/api/system.security.cryptography.randomnumbergenerator.getbytes#system-security-cryptography-randomnumbergenerator-getbytes%28system-byte%5B%5D-system-int32-system-int32%29)(byte[] data, int offset, int count)
  - byte[] [GetBytes](https://learn.microsoft.com/dotnet/api/system.security.cryptography.randomnumbergenerator.getbytes#system-security-cryptography-randomnumbergenerator-getbytes%28system-int32%29)(int count)

- System.Runtime.InteropServices.Marshal
  - string? [PtrToStringUTF8](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.marshal.ptrtostringutf8)(IntPtr ptr)
  - string [PtrToStringUTF8](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.marshal.ptrtostringutf8)(IntPtr ptr, int byteLen)
  - IntPtr [StringToCoTaskMemUTF8](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.marshal.stringtocotaskmemutf8)(string? s)
  - int [SizeOf](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.marshal.sizeof)&lt;T&gt;() and SizeOf&lt;T&gt;(T structure)

- System.Runtime.InteropServices.NativeMemory
  - void* [Alloc](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.nativememory.alloc#system-runtime-interopservices-nativememory-alloc%28system-uintptr-system-uintptr%29)(nuint elementCount, nuint elementSize) and AllocZeroed(nuint elementCount, nuint elementSize)

- System.Text.Encoding
  - Encoding [Latin1](https://learn.microsoft.com/dotnet/api/system.text.encoding.latin1)

- System.Threading.Tasks.ValueTask
  - ValueTask [FromException](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask.fromexception)(Exception exception), FromException&lt;TResult&gt;, FromCanceled, FromResult&lt;TResult&gt; and CompletedTask

- System.Globalization.CultureInfo
  - CultureInfo? [DefaultThreadCurrentCulture](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo.defaultthreadcurrentculture) (static property)
  - CultureInfo? [DefaultThreadCurrentUICulture](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo.defaultthreadcurrentuiculture) (static property)
  - before .NET Framework 4.5 both replace the user default the framework keeps in a private field, so `ClearCachedData()` removes them there and they have to be set again; .NET Framework 2.0 and 3.5 cannot format with a neutral culture, `DefaultThreadCurrentCulture` rejects one with a `NotSupportedException` like `Thread.CurrentCulture` does

- System.Globalization.StringInfo
  - int [GetNextTextElementLength](https://learn.microsoft.com/dotnet/api/system.globalization.stringinfo.getnexttextelementlength)(string str, int index = 0)

- System.Security.Cryptography.SHA256
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha256.hashdata#system-security-cryptography-sha256-hashdata%28system-byte%5B%5D%29)(byte[] source)
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha256.hashdata#system-security-cryptography-sha256-hashdata%28system-readonlyspan%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source)
  - int [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha256.hashdata#system-security-cryptography-sha256-hashdata%28system-readonlyspan%28%28system-byte%29%29-system-span%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination)
  - bool [TryHashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha256.tryhashdata)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination, out int bytesWritten)

- System.Security.Cryptography.SHA512
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha512.hashdata#system-security-cryptography-sha512-hashdata%28system-byte%5B%5D%29)(byte[] source)
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha512.hashdata#system-security-cryptography-sha512-hashdata%28system-readonlyspan%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source)
  - int [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha512.hashdata#system-security-cryptography-sha512-hashdata%28system-readonlyspan%28%28system-byte%29%29-system-span%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination)
  - bool [TryHashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha512.tryhashdata)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination, out int bytesWritten)

- System.Security.Cryptography.SHA384
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha384.hashdata#system-security-cryptography-sha384-hashdata%28system-byte%5B%5D%29)(byte[] source)
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha384.hashdata#system-security-cryptography-sha384-hashdata%28system-readonlyspan%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source)
  - int [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha384.hashdata#system-security-cryptography-sha384-hashdata%28system-readonlyspan%28%28system-byte%29%29-system-span%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination)
  - bool [TryHashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha384.tryhashdata)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination, out int bytesWritten)

- System.Security.Cryptography.SHA1
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha1.hashdata#system-security-cryptography-sha1-hashdata%28system-byte%5B%5D%29)(byte[] source)
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha1.hashdata#system-security-cryptography-sha1-hashdata%28system-readonlyspan%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source)
  - int [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha1.hashdata#system-security-cryptography-sha1-hashdata%28system-readonlyspan%28%28system-byte%29%29-system-span%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination)
  - bool [TryHashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.sha1.tryhashdata)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination, out int bytesWritten)

- System.Security.Cryptography.MD5
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.md5.hashdata#system-security-cryptography-md5-hashdata%28system-byte%5B%5D%29)(byte[] source)
  - byte[] [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.md5.hashdata#system-security-cryptography-md5-hashdata%28system-readonlyspan%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source)
  - int [HashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.md5.hashdata#system-security-cryptography-md5-hashdata%28system-readonlyspan%28%28system-byte%29%29-system-span%28%28system-byte%29%29%29)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination)
  - bool [TryHashData](https://learn.microsoft.com/dotnet/api/system.security.cryptography.md5.tryhashdata)(ReadOnlySpan&lt;byte&gt; source, Span&lt;byte&gt; destination, out int bytesWritten)

- System.TimeSpan
  - bool [TryParse](https://learn.microsoft.com/dotnet/api/system.timespan.tryparse#system-timespan-tryparse%28system-readonlyspan%28%28system-char%29%29-system-timespan%40%29)(ReadOnlySpan&lt;char&gt; input, out TimeSpan result)
  - TimeSpan [Parse](https://learn.microsoft.com/dotnet/api/system.timespan.parse#system-timespan-parse%28system-readonlyspan%28%28system-char%29%29%29)(ReadOnlySpan&lt;char&gt; input)
  - string [ToString](https://learn.microsoft.com/dotnet/api/system.timespan.tostring#system-timespan-tostring%28system-string-system-iformatprovider%29)(this TimeSpan @this, string? format, IFormatProvider? formatProvider)
  - bool [TryFormat](https://learn.microsoft.com/dotnet/api/system.timespan.tryformat)(this TimeSpan @this, Span&lt;char&gt; destination, out int charsWritten, ...)

- System.Version
  - bool [TryParse](https://learn.microsoft.com/dotnet/api/system.version.tryparse#system-version-tryparse%28system-readonlyspan%28%28system-char%29%29-system-version%40%29)(ReadOnlySpan&lt;char&gt; input, out Version? result)
  - Version [Parse](https://learn.microsoft.com/dotnet/api/system.version.parse#system-version-parse%28system-readonlyspan%28%28system-char%29%29%29)(ReadOnlySpan&lt;char&gt; input)

- System.Int32, System.Int64, System.Double, System.Decimal
  - bool [TryParse](https://learn.microsoft.com/dotnet/api/system.int32.tryparse#system-int32-tryparse%28system-readonlyspan%28%28system-char%29%29-system-int32%40%29)(ReadOnlySpan&lt;char&gt; s, out T result)
  - T [Parse](https://learn.microsoft.com/dotnet/api/system.int32.parse#system-int32-parse%28system-readonlyspan%28%28system-char%29%29%29)(ReadOnlySpan&lt;char&gt; s)

- System.Int32 (int)
  - int [Abs](https://learn.microsoft.com/dotnet/api/system.int32.abs)(int value)
  - (int Quotient, int Remainder) [DivRem](https://learn.microsoft.com/dotnet/api/system.int32.divrem)(int left, int right)
  - bool [IsEvenInteger](https://learn.microsoft.com/dotnet/api/system.int32.iseveninteger)(int value)
  - bool [IsNegative](https://learn.microsoft.com/dotnet/api/system.int32.isnegative)(int value)
  - bool [IsOddInteger](https://learn.microsoft.com/dotnet/api/system.int32.isoddinteger)(int value)
  - bool [IsPositive](https://learn.microsoft.com/dotnet/api/system.int32.ispositive)(int value)
  - int [LeadingZeroCount](https://learn.microsoft.com/dotnet/api/system.int32.leadingzerocount)(int value)
  - int [Log2](https://learn.microsoft.com/dotnet/api/system.int32.log2)(int value)
  - int [Max](https://learn.microsoft.com/dotnet/api/system.int32.max)(int x, int y)
  - int [MaxMagnitude](https://learn.microsoft.com/dotnet/api/system.int32.maxmagnitude)(int x, int y)
  - int [Min](https://learn.microsoft.com/dotnet/api/system.int32.min)(int x, int y)
  - int [MinMagnitude](https://learn.microsoft.com/dotnet/api/system.int32.minmagnitude)(int x, int y)
  - int [PopCount](https://learn.microsoft.com/dotnet/api/system.int32.popcount)(int value)
  - int [RotateLeft](https://learn.microsoft.com/dotnet/api/system.int32.rotateleft)(int value, int rotateAmount)
  - int [RotateRight](https://learn.microsoft.com/dotnet/api/system.int32.rotateright)(int value, int rotateAmount)
  - int [Sign](https://learn.microsoft.com/dotnet/api/system.int32.sign)(int value)
  - int [TrailingZeroCount](https://learn.microsoft.com/dotnet/api/system.int32.trailingzerocount)(int value)
  - int [Clamp](https://learn.microsoft.com/dotnet/api/system.int32.clamp)(int value, int min, int max)
  - int [CopySign](https://learn.microsoft.com/dotnet/api/system.int32.copysign)(int value, int sign)

- System.Int64 (long)
  - long [Abs](https://learn.microsoft.com/dotnet/api/system.int64.abs)(long value)
  - (long Quotient, long Remainder) [DivRem](https://learn.microsoft.com/dotnet/api/system.int64.divrem)(long left, long right)
  - bool [IsEvenInteger](https://learn.microsoft.com/dotnet/api/system.int64.iseveninteger)(long value)
  - bool [IsNegative](https://learn.microsoft.com/dotnet/api/system.int64.isnegative)(long value)
  - bool [IsOddInteger](https://learn.microsoft.com/dotnet/api/system.int64.isoddinteger)(long value)
  - bool [IsPositive](https://learn.microsoft.com/dotnet/api/system.int64.ispositive)(long value)
  - int [LeadingZeroCount](https://learn.microsoft.com/dotnet/api/system.int64.leadingzerocount)(long value)
  - int [Log2](https://learn.microsoft.com/dotnet/api/system.int64.log2)(long value)
  - long [Max](https://learn.microsoft.com/dotnet/api/system.int64.max)(long x, long y)
  - long [MaxMagnitude](https://learn.microsoft.com/dotnet/api/system.int64.maxmagnitude)(long x, long y)
  - long [Min](https://learn.microsoft.com/dotnet/api/system.int64.min)(long x, long y)
  - long [MinMagnitude](https://learn.microsoft.com/dotnet/api/system.int64.minmagnitude)(long x, long y)
  - int [PopCount](https://learn.microsoft.com/dotnet/api/system.int64.popcount)(long value)
  - long [RotateLeft](https://learn.microsoft.com/dotnet/api/system.int64.rotateleft)(long value, int rotateAmount)
  - long [RotateRight](https://learn.microsoft.com/dotnet/api/system.int64.rotateright)(long value, int rotateAmount)
  - int [Sign](https://learn.microsoft.com/dotnet/api/system.int64.sign)(long value)
  - int [TrailingZeroCount](https://learn.microsoft.com/dotnet/api/system.int64.trailingzerocount)(long value)
  - long [Clamp](https://learn.microsoft.com/dotnet/api/system.int64.clamp)(long value, long min, long max)
  - long [CopySign](https://learn.microsoft.com/dotnet/api/system.int64.copysign)(long value, long sign)

- System.String
  - bool [IsNullOrWhiteSpace](https://learn.microsoft.com/dotnet/api/system.string.isnullorwhitespace)(string? value)
  - string [Create](https://learn.microsoft.com/dotnet/api/system.string.create)&lt;TState&gt;(int length, TState state, SpanAction&lt;char, TState&gt; action)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.string.join#system-string-join%28system-char-system-string%28%29%29)(char separator, params string[] values)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.string.join#system-string-join-1%28system-char-system-collections-generic-ienumerable%28%28-0%29%29%29)&lt;T&gt;(char separator, IEnumerable&lt;T&gt; values)
  - string [Join](https://learn.microsoft.com/dotnet/api/system.string.join#system-string-join%28system-char-system-object%28%29%29)(char separator, params object[] values)
  - string [Concat](https://learn.microsoft.com/dotnet/api/system.string.concat#system-string-concat%28system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29%29)(ReadOnlySpan&lt;char&gt; str0, ReadOnlySpan&lt;char&gt; str1)
  - string [Concat](https://learn.microsoft.com/dotnet/api/system.string.concat#system-string-concat%28system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29%29)(ReadOnlySpan&lt;char&gt; str0, ReadOnlySpan&lt;char&gt; str1, ReadOnlySpan&lt;char&gt; str2)
  - string [Concat](https://learn.microsoft.com/dotnet/api/system.string.concat#system-string-concat%28system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29%29)(ReadOnlySpan&lt;char&gt; str0, ReadOnlySpan&lt;char&gt; str1, ReadOnlySpan&lt;char&gt; str2, ReadOnlySpan&lt;char&gt; str3)

- System.ArgumentNullException
  - void [ThrowIfNull](https://learn.microsoft.com/dotnet/api/system.argumentnullexception.throwifnull)(object? argument, string? paramName = null)
  - void [ThrowIfNull](https://learn.microsoft.com/dotnet/api/system.argumentnullexception.throwifnull)(void* argument, string? paramName = null)

- System.ArgumentException
  - void [ThrowIfNullOrEmpty](https://learn.microsoft.com/dotnet/api/system.argumentexception.throwifnullorempty)(string? argument, string? paramName = null)
  - void [ThrowIfNullOrWhiteSpace](https://learn.microsoft.com/dotnet/api/system.argumentexception.throwifnullorwhitespace)(string? argument, string? paramName = null)

- System.ArgumentOutOfRangeException
  - void [ThrowIfZero](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwifzero)&lt;T&gt;(T value, string? paramName = null)
  - void [ThrowIfNegative](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwifnegative)&lt;T&gt;(T value, string? paramName = null)
  - void [ThrowIfNegativeOrZero](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwifnegativeorzero)&lt;T&gt;(T value, string? paramName = null)
  - void [ThrowIfGreaterThan](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwifgreaterthan)&lt;T&gt;(T value, T other, string? paramName = null)
  - void [ThrowIfGreaterThanOrEqual](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwifgreaterthanorequal)&lt;T&gt;(T value, T other, string? paramName = null)
  - void [ThrowIfLessThan](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwiflessthan)&lt;T&gt;(T value, T other, string? paramName = null)
  - void [ThrowIfLessThanOrEqual](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwiflessthanorequal)&lt;T&gt;(T value, T other, string? paramName = null)
  - void [ThrowIfEqual](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwifequal)&lt;T&gt;(T value, T other, string? paramName = null)
  - void [ThrowIfNotEqual](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception.throwifnotequal)&lt;T&gt;(T value, T other, string? paramName = null)

- System.ObjectDisposedException
  - void [ThrowIf](https://learn.microsoft.com/dotnet/api/system.objectdisposedexception.throwif)(bool condition, object instance)
  - void [ThrowIf](https://learn.microsoft.com/dotnet/api/system.objectdisposedexception.throwif)(bool condition, Type type)

- System.OperationCanceledException
  - CancellationToken [CancellationToken](https://learn.microsoft.com/dotnet/api/system.operationcanceledexception.cancellationtoken) (instance property)
  - .NET Framework 2.0 and 3.5 have no constructor that takes a token and C# cannot add one: throw with `token.ThrowIfCancellationRequested()`, which attaches it; the exceptions of canceled tasks and waits carry theirs too

- System.Threading.Tasks.ParallelAsync
  - Task [ForAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.forasync#system-threading-tasks-parallel-forasync%28system-int32-system-int32-system-func%28%28system-int32-system-threading-cancellationtoken-system-threading-tasks-valuetask%29%29%29)(int fromInclusive, int toExclusive, Func&lt;int, CancellationToken, ValueTask&gt; body)
  - Task [ForAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.forasync#system-threading-tasks-parallel-forasync%28system-int32-system-int32-system-threading-tasks-paralleloptions-system-func%28%28system-int32-system-threading-cancellationtoken-system-threading-tasks-valuetask%29%29%29)(int fromInclusive, int toExclusive, ParallelOptions parallelOptions, Func&lt;int, CancellationToken, ValueTask&gt; body)
  - Task [ForAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.forasync#system-threading-tasks-parallel-forasync%28system-int64-system-int64-system-func%28%28system-int64-system-threading-cancellationtoken-system-threading-tasks-valuetask%29%29%29)(long fromInclusive, long toExclusive, Func&lt;long, CancellationToken, ValueTask&gt; body)
  - Task [ForAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.forasync#system-threading-tasks-parallel-forasync%28system-int64-system-int64-system-threading-tasks-paralleloptions-system-func%28%28system-int64-system-threading-cancellationtoken-system-threading-tasks-valuetask%29%29%29)(long fromInclusive, long toExclusive, ParallelOptions parallelOptions, Func&lt;long, CancellationToken, ValueTask&gt; body)
  - Task [ForEachAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync#system-threading-tasks-parallel-foreachasync-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-threading-cancellationtoken-system-threading-tasks-valuetask%29%29%29)&lt;TSource&gt;(IEnumerable&lt;TSource&gt; source, Func&lt;TSource, CancellationToken, ValueTask&gt; body)
  - Task [ForEachAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync#system-threading-tasks-parallel-foreachasync-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-threading-tasks-paralleloptions-system-func%28%28-0-system-threading-cancellationtoken-system-threading-tasks-valuetask%29%29%29)&lt;TSource&gt;(IEnumerable&lt;TSource&gt; source, ParallelOptions parallelOptions, Func&lt;TSource, CancellationToken, ValueTask&gt; body)
  - Task [ForEachAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync#system-threading-tasks-parallel-foreachasync-1%28system-collections-generic-iasyncenumerable%28%28-0%29%29-system-func%28%28-0-system-threading-cancellationtoken-system-threading-tasks-valuetask%29%29%29)&lt;TSource&gt;(IAsyncEnumerable&lt;TSource&gt; source, Func&lt;TSource, CancellationToken, ValueTask&gt; body)
  - Task [ForEachAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync#system-threading-tasks-parallel-foreachasync-1%28system-collections-generic-iasyncenumerable%28%28-0%29%29-system-threading-tasks-paralleloptions-system-func%28%28-0-system-threading-cancellationtoken-system-threading-tasks-valuetask%29%29%29)&lt;TSource&gt;(IAsyncEnumerable&lt;TSource&gt; source, ParallelOptions parallelOptions, Func&lt;TSource, CancellationToken, ValueTask&gt; body)

- System.Threading.Interlocked
  - int [And](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.and#system-threading-interlocked-and%28system-int32%40-system-int32%29)(ref int location1, int value)
  - long [And](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.and#system-threading-interlocked-and%28system-int64%40-system-int64%29)(ref long location1, long value)
  - uint [And](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.and#system-threading-interlocked-and%28system-uint32%40-system-uint32%29)(ref uint location1, uint value)
  - ulong [And](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.and#system-threading-interlocked-and%28system-uint64%40-system-uint64%29)(ref ulong location1, ulong value)
  - int [Or](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.or#system-threading-interlocked-or%28system-int32%40-system-int32%29)(ref int location1, int value)
  - long [Or](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.or#system-threading-interlocked-or%28system-int64%40-system-int64%29)(ref long location1, long value)
  - uint [Or](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.or#system-threading-interlocked-or%28system-uint32%40-system-uint32%29)(ref uint location1, uint value)
  - ulong [Or](https://learn.microsoft.com/dotnet/api/system.threading.interlocked.or#system-threading-interlocked-or%28system-uint64%40-system-uint64%29)(ref ulong location1, ulong value)

- System.OperatingSystem
  - bool [IsAndroid](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isandroid)()
  - bool [IsAndroidVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isandroidversionatleast)(int major, int minor = 0, int build = 0, int revision = 0)
  - bool [IsBrowser](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isbrowser)()
  - bool [IsFreeBSD](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isfreebsd)()
  - bool [IsFreeBSDVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isfreebsdversionatleast)(int major, int minor = 0, int build = 0, int revision = 0)
  - bool [IsIOS](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isios)()
  - bool [IsIOSVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isiosversionatleast)(int major, int minor = 0, int build = 0)
  - bool [IsLinux](https://learn.microsoft.com/dotnet/api/system.operatingsystem.islinux)()
  - bool [IsMacCatalyst](https://learn.microsoft.com/dotnet/api/system.operatingsystem.ismaccatalyst)()
  - bool [IsMacCatalystVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.ismaccatalystversionatleast)(int major, int minor = 0, int build = 0)
  - bool [IsMacOS](https://learn.microsoft.com/dotnet/api/system.operatingsystem.ismacos)()
  - bool [IsMacOSVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.ismacosversionatleast)(int major, int minor = 0, int build = 0)
  - bool [IsOSPlatform](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isosplatform)(string platform)
  - bool [IsOSPlatformVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.isosplatformversionatleast)(string platform, int major, int minor = 0, int build = 0, int revision = 0)
  - bool [IsTvOS](https://learn.microsoft.com/dotnet/api/system.operatingsystem.istvos)()
  - bool [IsTvOSVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.istvosversionatleast)(int major, int minor = 0, int build = 0)
  - bool [IsWasi](https://learn.microsoft.com/dotnet/api/system.operatingsystem.iswasi)()
  - bool [IsWatchOS](https://learn.microsoft.com/dotnet/api/system.operatingsystem.iswatchos)()
  - bool [IsWatchOSVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.iswatchosversionatleast)(int major, int minor = 0, int build = 0)
  - bool [IsWindows](https://learn.microsoft.com/dotnet/api/system.operatingsystem.iswindows)()
  - bool [IsWindowsVersionAtLeast](https://learn.microsoft.com/dotnet/api/system.operatingsystem.iswindowsversionatleast)(int major, int minor = 0, int build = 0, int revision = 0)

- System.Threading.Tasks.Task
  - Task [CompletedTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.completedtask) (static property)
  - Task [Delay](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.delay)(int millisecondsDelay)
  - Task [Delay](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.delay)(TimeSpan delay)
  - Task [Delay](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.delay)(int millisecondsDelay, CancellationToken cancellationToken)
  - Task [Delay](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.delay)(TimeSpan delay, CancellationToken cancellationToken)
  - Task [FromCanceled](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.fromcanceled#system-threading-tasks-task-fromcanceled%28system-threading-cancellationtoken%29)(CancellationToken cancellationToken)
  - Task&lt;TResult&gt; [FromCanceled](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.fromcanceled#system-threading-tasks-task-fromcanceled-1%28system-threading-cancellationtoken%29)&lt;TResult&gt;(CancellationToken cancellationToken)
  - Task [FromException](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.fromexception#system-threading-tasks-task-fromexception%28system-exception%29)(Exception exception)
  - Task&lt;TResult&gt; [FromException](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.fromexception#system-threading-tasks-task-fromexception-1%28system-exception%29)&lt;TResult&gt;(Exception exception)
  - IAsyncEnumerable&lt;Task&lt;TResult&gt;&gt; [WhenEach](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.wheneach)&lt;TResult&gt;(params Task&lt;TResult&gt;[] tasks)
  - YieldAwaitable [Yield](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.yield)()

### Methods

- System.Array
  - Span&lt;T&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan-1%28-0%28%29%29)&lt;T&gt;(this T[] @this)
  - Span&lt;T&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan-1%28-0%28%29-system-int32%29)&lt;T&gt;(this T[] @this, int start)
  - Span&lt;T&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan-1%28-0%28%29-system-int32-system-int32%29)&lt;T&gt;(this T[] @this, int start, int length)
  - Span&lt;T&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan-1%28-0%28%29-system-index%29)&lt;T&gt;(this T[] @this, Index startIndex)
  - Span&lt;T&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan-1%28-0%28%29-system-range%29)&lt;T&gt;(this T[] @this, Range range)
  - Memory&lt;T&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory-1%28-0%28%29%29)&lt;T&gt;(this T[] @this)
  - Memory&lt;T&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory-1%28-0%28%29-system-int32%29)&lt;T&gt;(this T[] @this, int start)
  - Memory&lt;T&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory-1%28-0%28%29-system-int32-system-int32%29)&lt;T&gt;(this T[] @this, int start, int length)
  - Memory&lt;T&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory-1%28-0%28%29-system-index%29)&lt;T&gt;(this T[] @this, Index startIndex)
  - Memory&lt;T&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory-1%28-0%28%29-system-range%29)&lt;T&gt;(this T[] @this, Range range)

- System.ReadOnlySpan
  - bool [SequenceEqual](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sequenceequal#system-memoryextensions-sequenceequal-1%28system-span%28%28-0%29%29-system-readonlyspan%28%28-0%29%29%29)&lt;T&gt;(this Span&lt;T&gt; span, ReadOnlySpan&lt;T&gt; other)
  - bool [SequenceEqual](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sequenceequal#system-memoryextensions-sequenceequal-1%28system-readonlyspan%28%28-0%29%29-system-readonlyspan%28%28-0%29%29%29)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, ReadOnlySpan&lt;T&gt; other)
  - bool [SequenceEqual](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sequenceequal#system-memoryextensions-sequenceequal-1%28system-readonlyspan%28%28-0%29%29-system-readonlyspan%28%28-0%29%29-system-collections-generic-iequalitycomparer%28%28-0%29%29%29)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, ReadOnlySpan&lt;T&gt; other, IEqualityComparer&lt;T&gt; comparer)
  - int [IndexOf](https://learn.microsoft.com/dotnet/api/system.memoryextensions.indexof#system-memoryextensions-indexof-1%28system-readonlyspan%28%28-0%29%29-0%29)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, T value)
  - int [IndexOf](https://learn.microsoft.com/dotnet/api/system.memoryextensions.indexof#system-memoryextensions-indexof-1%28system-readonlyspan%28%28-0%29%29-system-readonlyspan%28%28-0%29%29%29)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, ReadOnlySpan&lt;T&gt; value)
  - int [IndexOf](https://learn.microsoft.com/dotnet/api/system.memoryextensions.indexof#system-memoryextensions-indexof%28system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29-system-stringcomparison%29)(this ReadOnlySpan&lt;char&gt; span, ReadOnlySpan&lt;char&gt; value, StringComparison comparisonType)
  - int [LastIndexOf](https://learn.microsoft.com/dotnet/api/system.memoryextensions.lastindexof#system-memoryextensions-lastindexof-1%28system-readonlyspan%28%28-0%29%29-0%29)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, T value)
  - int [LastIndexOf](https://learn.microsoft.com/dotnet/api/system.memoryextensions.lastindexof#system-memoryextensions-lastindexof-1%28system-readonlyspan%28%28-0%29%29-system-readonlyspan%28%28-0%29%29%29)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, ReadOnlySpan&lt;T&gt; value)
  - int [LastIndexOf](https://learn.microsoft.com/dotnet/api/system.memoryextensions.lastindexof#system-memoryextensions-lastindexof%28system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29-system-stringcomparison%29)(this ReadOnlySpan&lt;char&gt; span, ReadOnlySpan&lt;char&gt; value, StringComparison comparisonType)
  - bool [StartsWith](https://learn.microsoft.com/dotnet/api/system.memoryextensions.startswith#system-memoryextensions-startswith%28system-readonlyspan%28%28system-char%29%29-system-readonlyspan%28%28system-char%29%29-system-stringcomparison%29)(this ReadOnlySpan&lt;char&gt; span, ReadOnlySpan&lt;char&gt; value, StringComparison comparisonType)
  - bool [StartsWith](https://learn.microsoft.com/dotnet/api/system.memoryextensions.startswith#system-memoryextensions-startswith-1%28system-readonlyspan%28%28-0%29%29-system-readonlyspan%28%28-0%29%29%29)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, ReadOnlySpan&lt;T&gt; value)
  - bool [StartsWith](https://learn.microsoft.com/dotnet/api/system.memoryextensions.startswith#system-memoryextensions-startswith-1%28system-span%28%28-0%29%29-system-readonlyspan%28%28-0%29%29%29)&lt;T&gt;(this Span&lt;T&gt; span, ReadOnlySpan&lt;T&gt; value)
  - int [Count](https://learn.microsoft.com/dotnet/api/system.memoryextensions.count)&lt;T&gt;(this Span&lt;T&gt; span, T value)
  - int [Count](https://learn.microsoft.com/dotnet/api/system.memoryextensions.count)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, T value)
  - void [Sort](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sort)&lt;T&gt;(Span&lt;T&gt; span)
  - void [Sort](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sort)&lt;T&gt;(Span&lt;T&gt; span, Comparison&lt;T&gt; comparison)
  - void [Sort](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sort)&lt;T, TComparer&gt;(Span&lt;T&gt; span, TComparer comparer)
  - void [Sort](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sort)&lt;TKey, TValue&gt;(Span&lt;TKey&gt; keys, Span&lt;TValue&gt; items)
  - void [Sort](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sort)&lt;TKey, TValue&gt;(Span&lt;TKey&gt; keys, Span&lt;TValue&gt; items, Comparison&lt;TKey&gt; comparison)
  - void [Sort](https://learn.microsoft.com/dotnet/api/system.memoryextensions.sort)&lt;TKey, TValue, TComparer&gt;(Span&lt;TKey&gt; keys, Span&lt;TValue&gt; items, TComparer comparer)
  - void [Reverse](https://learn.microsoft.com/dotnet/api/system.memoryextensions.reverse)&lt;T&gt;(Span&lt;T&gt; span)
  - int [CommonPrefixLength](https://learn.microsoft.com/dotnet/api/system.memoryextensions.commonprefixlength)&lt;T&gt;(this Span&lt;T&gt; span, ReadOnlySpan&lt;T&gt; other)
  - int [CommonPrefixLength](https://learn.microsoft.com/dotnet/api/system.memoryextensions.commonprefixlength)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, ReadOnlySpan&lt;T&gt; other)
  - int [CommonPrefixLength](https://learn.microsoft.com/dotnet/api/system.memoryextensions.commonprefixlength)&lt;T&gt;(this ReadOnlySpan&lt;T&gt; span, ReadOnlySpan&lt;T&gt; other, IEqualityComparer&lt;T&gt; comparer)

- System.Collections.Concurrent.ConcurrentBag
  - void [Clear](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentbag-1.clear)&lt;T&gt;(this ConcurrentBag&lt;T&gt;)

- System.Collections.Concurrent.ConcurrentDictionary
  - TValue [AddOrUpdate](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentdictionary-2.addorupdate#system-collections-concurrent-concurrentdictionary-2-addorupdate-1%28-0-system-func%28%28-0-0-1%29%29-system-func%28%28-0-1-0-1%29%29-0%29)&lt;TKey, TValue, TArg&gt;(this ConcurrentDictionary&lt;TKey, TValue&gt; @this, TKey key, Func&lt;TKey, TArg, TValue&gt; addValueFactory, Func&lt;TKey, TValue, TArg, TValue&gt; updateValueFactory, TArg factoryArgument)

- System.Collections.Concurrent.ConcurrentQueue
  - void [Clear](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentqueue-1.clear)&lt;T&gt;(this ConcurrentQueue&lt;T&gt;)

- System.Collections.Concurrent.ConcurrentStack
  - void [Clear](https://learn.microsoft.com/dotnet/api/system.collections.concurrent.concurrentstack-1.clear)&lt;T&gt;(this ConcurrentStack&lt;T&gt;)

- System.Collections.Generic.IEnumerable
  - HashSet&lt;TItem&gt; [ToHashSet](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tohashset#system-linq-enumerable-tohashset-1%28system-collections-generic-ienumerable%28%28-0%29%29%29)&lt;TItem&gt;(this IEnumerable&lt;TItem&gt; @this)
  - HashSet&lt;TItem&gt; [ToHashSet](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tohashset#system-linq-enumerable-tohashset-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-collections-generic-iequalitycomparer%28%28-0%29%29%29)&lt;TItem&gt;(this IEnumerable&lt;TItem&gt; @this, IEqualityComparer&lt;TItem&gt; comparer)

- System.Collections.Generic.KeyValuePair
  - KeyValuePair&lt;TKey, TValue&gt; [Create](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair.create)&lt;TKey, TValue&gt;(TKey key, TValue value)
  - void [Deconstruct](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2.deconstruct)&lt;TKey, TValue&gt;(this KeyValuePair&lt;TKey, TValue&gt; @this, out TKey key, out TValue value)

- System.Collections.Generic.Stack
  - bool [TryPop](https://learn.microsoft.com/dotnet/api/system.collections.generic.stack-1.trypop)&lt;TItem&gt;(this Stack&lt;TItem&gt; @this, out TItem result)
  - bool [TryPeek](https://learn.microsoft.com/dotnet/api/system.collections.generic.stack-1.trypeek)&lt;TItem&gt;(this Stack&lt;TItem&gt; @this, out TItem result)
  - int [EnsureCapacity](https://learn.microsoft.com/dotnet/api/system.collections.generic.stack-1.ensurecapacity)&lt;T&gt;(this Stack&lt;T&gt; @this, int capacity)

- System.Collections.Generic.Queue
  - bool [TryDequeue](https://learn.microsoft.com/dotnet/api/system.collections.generic.queue-1.trydequeue)&lt;TItem&gt;(this Queue&lt;TItem&gt; @this, out TItem result)
  - int [EnsureCapacity](https://learn.microsoft.com/dotnet/api/system.collections.generic.queue-1.ensurecapacity)&lt;T&gt;(this Queue&lt;T&gt; @this, int capacity)
  - bool [TryPeek](https://learn.microsoft.com/dotnet/api/system.collections.generic.queue-1.trypeek)&lt;TItem&gt;(this Queue&lt;TItem&gt; @this, out TItem result)

- System.Collections.Generic.Dictionary
  - int [EnsureCapacity](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2.ensurecapacity)&lt;TKey, TValue&gt;(this Dictionary&lt;TKey, TValue&gt; @this, int capacity)
  - TValue? [GetValueOrDefault](https://learn.microsoft.com/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault)&lt;TKey, TValue&gt;(this IReadOnlyDictionary&lt;TKey, TValue&gt; @this, TKey key)
  - TValue [GetValueOrDefault](https://learn.microsoft.com/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault)&lt;TKey, TValue&gt;(this IReadOnlyDictionary&lt;TKey, TValue&gt; @this, TKey key, TValue defaultValue)
  - bool [TryAdd](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2.tryadd)&lt;TKey, TValue&gt;(this Dictionary&lt;TKey, TValue&gt; @this, TKey key, TValue value)
  - bool [Remove](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2.remove#system-collections-generic-dictionary-2-remove%28-0-1@%29)&lt;TKey, TValue&gt;(this Dictionary&lt;TKey, TValue&gt; @this, TKey key, out TValue value)

- System.Collections.Generic.HashSet
  - int [EnsureCapacity](https://learn.microsoft.com/dotnet/api/system.collections.generic.hashset-1.ensurecapacity)&lt;T&gt;(this HashSet&lt;T&gt; @this, int capacity)
  - bool [TryGetValue](https://learn.microsoft.com/dotnet/api/system.collections.generic.hashset-1.trygetvalue)&lt;T&gt;(this HashSet&lt;T&gt; @this, T equalValue, out T actualValue)

- System.Collections.Generic.SortedSet
  - bool [TryGetValue](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedset-1.trygetvalue)&lt;T&gt;(this SortedSet&lt;T&gt; @this, T equalValue, out T actualValue)

- System.Collections.Generic.List
  - List&lt;T&gt; [Slice](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1.slice)&lt;T&gt;(this List&lt;T&gt; @this, int start, int length)
  - int [EnsureCapacity](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1.ensurecapacity)&lt;T&gt;(this List&lt;T&gt; @this, int capacity)

- System.Collections.Generic.IList (arrays, `List<T>`, `Collection<T>` and any other; every target)
  - IReadOnlyList&lt;T&gt; `AsReadOnlyList`&lt;T&gt;(this IList&lt;T&gt; @this) (the list itself where it implements the interface, from .NET 4.5 on for the framework's own; before, a wrapper without a copy. .NET 2.0/3.5: the interface is not covariant, a list of strings gives no `IReadOnlyList<object>`)

- System.Collections.Generic.ICollection (sets, dictionaries, their keys and values and any other; every target)
  - IReadOnlyCollection&lt;T&gt; `AsReadOnlyCollection`&lt;T&gt;(this ICollection&lt;T&gt; @this) (likewise)

- System.Collections.Generic.CollectionExtensions
  - ReadOnlyCollection&lt;T&gt; [AsReadOnly](https://learn.microsoft.com/dotnet/api/system.collections.generic.collectionextensions.asreadonly#system-collections-generic-collectionextensions-asreadonly-1%28system-collections-generic-ilist%28%28-0%29%29%29)&lt;T&gt;(this IList&lt;T&gt; list)
  - ReadOnlyDictionary&lt;TKey, TValue&gt; [AsReadOnly](https://learn.microsoft.com/dotnet/api/system.collections.generic.collectionextensions.asreadonly#system-collections-generic-collectionextensions-asreadonly-2%28system-collections-generic-idictionary%28%28-0-1%29%29%29)&lt;TKey, TValue&gt;(this IDictionary&lt;TKey, TValue&gt; dictionary)

- System.DateTime
  - int [Microsecond](https://learn.microsoft.com/dotnet/api/system.datetime.microsecond)(this DateTime @this)
  - int [Nanosecond](https://learn.microsoft.com/dotnet/api/system.datetime.nanosecond)(this DateTime @this)
  - DateTime [AddMicroseconds](https://learn.microsoft.com/dotnet/api/system.datetime.addmicroseconds)(this DateTime @this, double value)
  - bool [TryFormat](https://learn.microsoft.com/dotnet/api/system.datetime.tryformat)(this DateTime @this, Span&lt;char&gt; destination, out int charsWritten, ...)
  - void [Deconstruct](https://learn.microsoft.com/dotnet/api/system.datetime.deconstruct)(this DateTime @this, out DateOnly date, out TimeOnly time)
  - void [Deconstruct](https://learn.microsoft.com/dotnet/api/system.datetime.deconstruct)(this DateTime @this, out int year, out int month, out int day)

- System.DateTimeOffset
  - long [ToUnixTimeMilliseconds](https://learn.microsoft.com/dotnet/api/system.datetimeoffset.tounixtimemilliseconds)(this DateTimeOffset @this)
  - long [ToUnixTimeSeconds](https://learn.microsoft.com/dotnet/api/system.datetimeoffset.tounixtimeseconds)(this DateTimeOffset @this)

- System.Diagnostics.Stopwatch
  - void [Restart](https://learn.microsoft.com/dotnet/api/system.diagnostics.stopwatch.restart)(this Stopwatch @this)
  - TimeSpan [GetElapsedTime](https://learn.microsoft.com/dotnet/api/system.diagnostics.stopwatch.getelapsedtime#system-diagnostics-stopwatch-getelapsedtime%28system-int64%29)(long startingTimestamp)
  - TimeSpan [GetElapsedTime](https://learn.microsoft.com/dotnet/api/system.diagnostics.stopwatch.getelapsedtime#system-diagnostics-stopwatch-getelapsedtime%28system-int64-system-int64%29)(long startingTimestamp, long endingTimestamp)
  - string [ToString](https://learn.microsoft.com/dotnet/api/system.diagnostics.stopwatch.tostring)(this Stopwatch @this)

- System.Environment
  - long [TickCount64](https://learn.microsoft.com/dotnet/api/system.environment.tickcount64)
  - int [ProcessId](https://learn.microsoft.com/dotnet/api/system.environment.processid)
  - string? [ProcessPath](https://learn.microsoft.com/dotnet/api/system.environment.processpath)
  - int [CurrentManagedThreadId](https://learn.microsoft.com/dotnet/api/system.environment.currentmanagedthreadid)
  - bool [IsPrivilegedProcess](https://learn.microsoft.com/dotnet/api/system.environment.isprivilegedprocess)
  - string [GetFolderPath](https://learn.microsoft.com/dotnet/api/system.environment.getfolderpath#system-environment-getfolderpath%28system-environment-specialfolder-system-environment-specialfolderoption%29)(Environment.SpecialFolder folder, Environment.SpecialFolderOption option)
  - [Environment.SpecialFolderOption](https://learn.microsoft.com/dotnet/api/system.environment.specialfolderoption): `None`, `DoNotVerify`, `Create` (as values; before .NET Framework 4.0 the type itself cannot be named)

- System.Environment.SpecialFolder
  - the [members](https://learn.microsoft.com/dotnet/api/system.environment.specialfolder) .NET Framework 4.0 added: `MyVideos`, `NetworkShortcuts`, `Fonts`, `CommonStartMenu`, `CommonPrograms`, `CommonStartup`, `CommonDesktopDirectory`, `PrinterShortcuts`, `Windows`, `UserProfile`, `SystemX86`, `ProgramFilesX86`, `CommonProgramFilesX86`, `CommonTemplates`, `CommonDocuments`, `CommonAdminTools`, `AdminTools`, `CommonMusic`, `CommonPictures`, `CommonVideos`, `Resources`, `LocalizedResources`, `CommonOemLinks`, `CDBurning` (static properties). On .NET Framework 2.0 and 3.5 they are no constants and need a cast to be stored as an `Environment.SpecialFolder`; pass such a variable to `GetFolderPath` together with an option, because the framework's own overload rejects the newer values

- System.IO.Compression.CompressionLevel
  - CompressionLevel [SmallestSize](https://learn.microsoft.com/dotnet/api/system.io.compression.compressionlevel) (static property; the value of `Optimal` from .NET Framework 4.5 on, because the streams and archives before .NET 6 reject the newer value)

- System.GC
  - T[] [AllocateArray](https://learn.microsoft.com/dotnet/api/system.gc.allocatearray)&lt;T&gt;(int length, bool pinned = false)
  - T[] [AllocateUninitializedArray](https://learn.microsoft.com/dotnet/api/system.gc.allocateuninitializedarray)&lt;T&gt;(int length, bool pinned = false)

- System.Globalization.CompareInfo
  - int [GetHashCode](https://learn.microsoft.com/dotnet/api/system.globalization.compareinfo.gethashcode#system-globalization-compareinfo-gethashcode%28system-string-system-globalization-compareoptions%29)(this CompareInfo @this, string source, CompareOptions options)

- System.Guid
  - bool [TryWriteBytes](https://learn.microsoft.com/dotnet/api/system.guid.trywritebytes)(this Guid @this, Span&lt;byte&gt; destination)

- System.Enum
  - bool [HasFlag](https://learn.microsoft.com/dotnet/api/system.enum.hasflag)&lt;T&gt;(this T @this, T flag)
  - T[] [GetValues](https://learn.microsoft.com/dotnet/api/system.enum.getvalues)&lt;T&gt;()
  - string[] [GetNames](https://learn.microsoft.com/dotnet/api/system.enum.getnames)&lt;T&gt;()
  - string? [GetName](https://learn.microsoft.com/dotnet/api/system.enum.getname)&lt;T&gt;(T value)
  - bool [IsDefined](https://learn.microsoft.com/dotnet/api/system.enum.isdefined)&lt;T&gt;(T value)
  - TEnum [Parse](https://learn.microsoft.com/dotnet/api/system.enum.parse#system-enum-parse-1%28system-string%29)&lt;TEnum&gt;(string value)
  - TEnum [Parse](https://learn.microsoft.com/dotnet/api/system.enum.parse#system-enum-parse-1%28system-string-system-boolean%29)&lt;TEnum&gt;(string value, bool ignoreCase)
  - bool [TryParse](https://learn.microsoft.com/dotnet/api/system.enum.tryparse)&lt;TEnum&gt;(string? value, out TEnum result)
  - bool [TryParse](https://learn.microsoft.com/dotnet/api/system.enum.tryparse)&lt;TEnum&gt;(string? value, bool ignoreCase, out TEnum result)

- System.IO.DirectoryInfo
  - IEnumerable&lt;FileSystemInfo&gt; [EnumerateFileSystemInfos](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratefilesysteminfos#system-io-directoryinfo-enumeratefilesysteminfos)(this DirectoryInfo @this)
  - IEnumerable&lt;FileSystemInfo&gt; [EnumerateFileSystemInfos](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratefilesysteminfos#system-io-directoryinfo-enumeratefilesysteminfos%28system-string%29)(this DirectoryInfo @this, string searchPattern)
  - IEnumerable&lt;FileSystemInfo&gt; [EnumerateFileSystemInfos](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratefilesysteminfos#system-io-directoryinfo-enumeratefilesysteminfos%28system-string-system-io-searchoption%29)(this DirectoryInfo @this, string searchPattern, SearchOption searchOption)
  - IEnumerable&lt;FileInfo&gt; [EnumerateFiles](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratefiles#system-io-directoryinfo-enumeratefiles)(this DirectoryInfo @this)
  - IEnumerable&lt;FileInfo&gt; [EnumerateFiles](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratefiles#system-io-directoryinfo-enumeratefiles%28system-string%29)(this DirectoryInfo @this, string searchPattern)
  - IEnumerable&lt;FileInfo&gt; [EnumerateFiles](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratefiles#system-io-directoryinfo-enumeratefiles%28system-string-system-io-searchoption%29)(this DirectoryInfo @this, string searchPattern, SearchOption searchOption)
  - IEnumerable&lt;DirectoryInfo&gt; [EnumerateDirectories](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratedirectories#system-io-directoryinfo-enumeratedirectories)(this DirectoryInfo @this)
  - IEnumerable&lt;DirectoryInfo&gt; [EnumerateDirectories](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratedirectories#system-io-directoryinfo-enumeratedirectories%28system-string%29)(this DirectoryInfo @this, string searchPattern)
  - IEnumerable&lt;DirectoryInfo&gt; [EnumerateDirectories](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratedirectories#system-io-directoryinfo-enumeratedirectories%28system-string-system-io-searchoption%29)(this DirectoryInfo @this, string searchPattern, SearchOption searchOption)
  - FileSystemInfo[] [GetFileSystemInfos](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.getfilesysteminfos#system-io-directoryinfo-getfilesysteminfos%28system-string-system-io-searchoption%29)(this DirectoryInfo @this, string searchPattern, SearchOption searchOption)
  - FileInfo[] [GetFiles](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.getfiles#system-io-directoryinfo-getfiles%28system-string-system-io-enumerationoptions%29)(this DirectoryInfo @this, string searchPattern, EnumerationOptions enumerationOptions)
  - DirectoryInfo[] [GetDirectories](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.getdirectories#system-io-directoryinfo-getdirectories%28system-string-system-io-enumerationoptions%29)(this DirectoryInfo @this, string searchPattern, EnumerationOptions enumerationOptions)
  - FileSystemInfo[] [GetFileSystemInfos](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.getfilesysteminfos#system-io-directoryinfo-getfilesysteminfos%28system-string-system-io-enumerationoptions%29)(this DirectoryInfo @this, string searchPattern, EnumerationOptions enumerationOptions)
  - IEnumerable&lt;FileInfo&gt; [EnumerateFiles](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratefiles#system-io-directoryinfo-enumeratefiles%28system-string-system-io-enumerationoptions%29)(this DirectoryInfo @this, string searchPattern, EnumerationOptions enumerationOptions)
  - IEnumerable&lt;DirectoryInfo&gt; [EnumerateDirectories](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratedirectories#system-io-directoryinfo-enumeratedirectories%28system-string-system-io-enumerationoptions%29)(this DirectoryInfo @this, string searchPattern, EnumerationOptions enumerationOptions)
  - IEnumerable&lt;FileSystemInfo&gt; [EnumerateFileSystemInfos](https://learn.microsoft.com/dotnet/api/system.io.directoryinfo.enumeratefilesysteminfos#system-io-directoryinfo-enumeratefilesysteminfos%28system-string-system-io-enumerationoptions%29)(this DirectoryInfo @this, string searchPattern, EnumerationOptions enumerationOptions)

- System.IO.FileInfo
  - void [MoveTo](https://learn.microsoft.com/dotnet/api/system.io.fileinfo.moveto#system-io-fileinfo-moveto%28system-string-system-boolean%29)(this FileInfo @this, string destFileName, bool overwrite)

- System.IO.BinaryReader
  - byte[] [ReadExactly](https://learn.microsoft.com/dotnet/api/system.io.binaryreader.readexactly#system-io-binaryreader-readexactly%28system-int32%29)(this BinaryReader @this, int count)
  - void [ReadExactly](https://learn.microsoft.com/dotnet/api/system.io.binaryreader.readexactly#system-io-binaryreader-readexactly%28system-span%28%28system-byte%29%29%29)(this BinaryReader @this, Span&lt;byte&gt; buffer)

- System.IO.Stream
  - void [CopyTo](https://learn.microsoft.com/dotnet/api/system.io.stream.copyto#system-io-stream-copyto%28system-io-stream%29)(this Stream @this, Stream target)
  - void [Flush](https://learn.microsoft.com/dotnet/api/system.io.filestream.flush#system-io-filestream-flush%28system-boolean%29)(this Stream @this, bool flushToDisk)
  - Task&lt;int&gt; [ReadAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.readasync#system-io-stream-readasync%28system-byte%28%29-system-int32-system-int32%29)(this Stream @this, byte[] buffer, int offset, int count)
  - Task&lt;int&gt; [ReadAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.readasync#system-io-stream-readasync%28system-byte%28%29-system-int32-system-int32-system-threading-cancellationtoken%29)(this Stream @this, byte[] buffer, int offset, int count, CancellationToken cancellationToken)
  - Task [WriteAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.writeasync#system-io-stream-writeasync%28system-byte%28%29-system-int32-system-int32%29)(this Stream @this, byte[] buffer, int offset, int count)
  - Task [WriteAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.writeasync#system-io-stream-writeasync%28system-byte%28%29-system-int32-system-int32-system-threading-cancellationtoken%29)(this Stream @this, byte[] buffer, int offset, int count, CancellationToken cancellationToken)
  - Task [CopyToAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.copytoasync#system-io-stream-copytoasync%28system-io-stream-system-int32-system-threading-cancellationtoken%29)(this Stream @this, Stream destination, int bufferSize, CancellationToken cancellationToken)
  - int [Read](https://learn.microsoft.com/dotnet/api/system.io.stream.read#system-io-stream-read%28system-span%28%28system-byte%29%29%29)(this Stream @this, Span&lt;byte&gt; buffer)
  - void [Write](https://learn.microsoft.com/dotnet/api/system.io.stream.write#system-io-stream-write%28system-readonlyspan%28%28system-byte%29%29%29)(this Stream @this, ReadOnlySpan&lt;byte&gt; buffer)
  - void [ReadExactly](https://learn.microsoft.com/dotnet/api/system.io.stream.readexactly)(this Stream @this, byte[] buffer, int offset, int count)
  - void [ReadExactly](https://learn.microsoft.com/dotnet/api/system.io.stream.readexactly)(this Stream @this, Span&lt;byte&gt; buffer)
  - int [ReadAtLeast](https://learn.microsoft.com/dotnet/api/system.io.stream.readatleast)(this Stream @this, Span&lt;byte&gt; buffer, int minimumBytes, bool throwOnEndOfStream = true)
  - ValueTask&lt;int&gt; [ReadAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.readasync#system-io-stream-readasync%28system-memory%28%28system-byte%29%29-system-threading-cancellationtoken%29)(this Stream @this, Memory&lt;byte&gt; buffer, CancellationToken cancellationToken = default)
  - ValueTask [WriteAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.writeasync#system-io-stream-writeasync%28system-readonlymemory%28%28system-byte%29%29-system-threading-cancellationtoken%29)(this Stream @this, ReadOnlyMemory&lt;byte&gt; buffer, CancellationToken cancellationToken = default)
  - ValueTask [ReadExactlyAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.readexactlyasync)(this Stream @this, byte[] buffer, int offset, int count, CancellationToken cancellationToken = default)
  - ValueTask [ReadExactlyAsync](https://learn.microsoft.com/dotnet/api/system.io.stream.readexactlyasync)(this Stream @this, Memory&lt;byte&gt; buffer, CancellationToken cancellationToken = default)

- System.IO.TextWriter
  - void [Write](https://learn.microsoft.com/dotnet/api/system.io.textwriter.write#system-io-textwriter-write%28system-readonlyspan%28%28system-char%29%29%29)(this TextWriter @this, ReadOnlySpan&lt;char&gt; buffer)
  - void [WriteLine](https://learn.microsoft.com/dotnet/api/system.io.textwriter.writeline#system-io-textwriter-writeline%28system-readonlyspan%28%28system-char%29%29%29)(this TextWriter @this, ReadOnlySpan&lt;char&gt; buffer)
  - Task [WriteAsync](https://learn.microsoft.com/dotnet/api/system.io.textwriter.writeasync#system-io-textwriter-writeasync%28system-string%29)(this TextWriter @this, string? value)
  - Task [WriteAsync](https://learn.microsoft.com/dotnet/api/system.io.textwriter.writeasync#system-io-textwriter-writeasync%28system-char%29)(this TextWriter @this, char value)
  - Task [WriteAsync](https://learn.microsoft.com/dotnet/api/system.io.textwriter.writeasync#system-io-textwriter-writeasync%28system-char%28%29-system-int32-system-int32%29)(this TextWriter @this, char[] buffer, int index, int count)
  - Task [WriteLineAsync](https://learn.microsoft.com/dotnet/api/system.io.textwriter.writelineasync#system-io-textwriter-writelineasync)(this TextWriter @this)
  - Task [WriteLineAsync](https://learn.microsoft.com/dotnet/api/system.io.textwriter.writelineasync#system-io-textwriter-writelineasync%28system-string%29)(this TextWriter @this, string? value)
  - Task [WriteLineAsync](https://learn.microsoft.com/dotnet/api/system.io.textwriter.writelineasync#system-io-textwriter-writelineasync%28system-char%29)(this TextWriter @this, char value)
  - Task [WriteLineAsync](https://learn.microsoft.com/dotnet/api/system.io.textwriter.writelineasync#system-io-textwriter-writelineasync%28system-char%28%29-system-int32-system-int32%29)(this TextWriter @this, char[] buffer, int index, int count)
  - Task [FlushAsync](https://learn.microsoft.com/dotnet/api/system.io.textwriter.flushasync)(this TextWriter @this)

- System.IO.TextReader
  - int [Read](https://learn.microsoft.com/dotnet/api/system.io.textreader.read#system-io-textreader-read%28system-span%28%28system-char%29%29%29)(this TextReader @this, Span&lt;char&gt; buffer)
  - Task&lt;string?&gt; [ReadLineAsync](https://learn.microsoft.com/dotnet/api/system.io.textreader.readlineasync#system-io-textreader-readlineasync)(this TextReader @this)
  - Task&lt;string&gt; [ReadToEndAsync](https://learn.microsoft.com/dotnet/api/system.io.textreader.readtoendasync#system-io-textreader-readtoendasync)(this TextReader @this)
  - Task&lt;int&gt; [ReadAsync](https://learn.microsoft.com/dotnet/api/system.io.textreader.readasync#system-io-textreader-readasync%28system-char%28%29-system-int32-system-int32%29)(this TextReader @this, char[] buffer, int index, int count)
  - Task&lt;int&gt; [ReadBlockAsync](https://learn.microsoft.com/dotnet/api/system.io.textreader.readblockasync#system-io-textreader-readblockasync%28system-char%28%29-system-int32-system-int32%29)(this TextReader @this, char[] buffer, int index, int count)

- System.IO.Directory
  - DirectoryInfo [CreateTempSubdirectory](https://learn.microsoft.com/dotnet/api/system.io.directory.createtempsubdirectory)(string? prefix = null)
  - IEnumerable&lt;string&gt; [EnumerateFiles](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratefiles#system-io-directory-enumeratefiles%28system-string%29)(string path)
  - IEnumerable&lt;string&gt; [EnumerateFiles](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratefiles#system-io-directory-enumeratefiles%28system-string-system-string%29)(string path, string searchPattern)
  - IEnumerable&lt;string&gt; [EnumerateFiles](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratefiles#system-io-directory-enumeratefiles%28system-string-system-string-system-io-searchoption%29)(string path, string searchPattern, SearchOption searchOption)
  - IEnumerable&lt;string&gt; [EnumerateDirectories](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratedirectories#system-io-directory-enumeratedirectories%28system-string%29)(string path)
  - IEnumerable&lt;string&gt; [EnumerateDirectories](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratedirectories#system-io-directory-enumeratedirectories%28system-string-system-string%29)(string path, string searchPattern)
  - IEnumerable&lt;string&gt; [EnumerateDirectories](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratedirectories#system-io-directory-enumeratedirectories%28system-string-system-string-system-io-searchoption%29)(string path, string searchPattern, SearchOption searchOption)
  - IEnumerable&lt;string&gt; [EnumerateFileSystemEntries](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratefilesystementries#system-io-directory-enumeratefilesystementries%28system-string%29)(string path)
  - IEnumerable&lt;string&gt; [EnumerateFileSystemEntries](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratefilesystementries#system-io-directory-enumeratefilesystementries%28system-string-system-string%29)(string path, string searchPattern)
  - IEnumerable&lt;string&gt; [EnumerateFileSystemEntries](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratefilesystementries#system-io-directory-enumeratefilesystementries%28system-string-system-string-system-io-searchoption%29)(string path, string searchPattern, SearchOption searchOption)
  - string[] [GetFileSystemEntries](https://learn.microsoft.com/dotnet/api/system.io.directory.getfilesystementries#system-io-directory-getfilesystementries%28system-string-system-string-system-io-searchoption%29)(string path, string searchPattern, SearchOption searchOption)
  - string[] [GetFiles](https://learn.microsoft.com/dotnet/api/system.io.directory.getfiles#system-io-directory-getfiles%28system-string-system-string-system-io-enumerationoptions%29)(string path, string searchPattern, EnumerationOptions enumerationOptions)
  - string[] [GetDirectories](https://learn.microsoft.com/dotnet/api/system.io.directory.getdirectories#system-io-directory-getdirectories%28system-string-system-string-system-io-enumerationoptions%29)(string path, string searchPattern, EnumerationOptions enumerationOptions)
  - string[] [GetFileSystemEntries](https://learn.microsoft.com/dotnet/api/system.io.directory.getfilesystementries#system-io-directory-getfilesystementries%28system-string-system-string-system-io-enumerationoptions%29)(string path, string searchPattern, EnumerationOptions enumerationOptions)
  - IEnumerable&lt;string&gt; [EnumerateFiles](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratefiles#system-io-directory-enumeratefiles%28system-string-system-string-system-io-enumerationoptions%29)(string path, string searchPattern, EnumerationOptions enumerationOptions)
  - IEnumerable&lt;string&gt; [EnumerateDirectories](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratedirectories#system-io-directory-enumeratedirectories%28system-string-system-string-system-io-enumerationoptions%29)(string path, string searchPattern, EnumerationOptions enumerationOptions)
  - IEnumerable&lt;string&gt; [EnumerateFileSystemEntries](https://learn.microsoft.com/dotnet/api/system.io.directory.enumeratefilesystementries#system-io-directory-enumeratefilesystementries%28system-string-system-string-system-io-enumerationoptions%29)(string path, string searchPattern, EnumerationOptions enumerationOptions)

- System.Type
  - Type[] [GenericTypeArguments](https://learn.microsoft.com/dotnet/api/system.type.generictypearguments) { get; }
  - bool [IsAssignableTo](https://learn.microsoft.com/dotnet/api/system.type.isassignableto)(this Type @this, Type? targetType)

- System.Text.Encoding
  - bool [TryGetBytes](https://learn.microsoft.com/dotnet/api/system.text.encoding.trygetbytes)(this Encoding @this, ReadOnlySpan&lt;char&gt; chars, Span&lt;byte&gt; bytes, out int bytesWritten)
  - bool [TryGetChars](https://learn.microsoft.com/dotnet/api/system.text.encoding.trygetchars)(this Encoding @this, ReadOnlySpan&lt;byte&gt; bytes, Span&lt;char&gt; chars, out int charsWritten)

- System.Text.StringBuilder
  - StringBuilder [Append](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder.append#system-text-stringbuilder-append%28system-readonlyspan%28%28system-char%29%29%29)(this StringBuilder @this, ReadOnlySpan&lt;char&gt; value)
  - StringBuilder [AppendJoin](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder.appendjoin)(this StringBuilder @this, string separator, params object[] values)
  - StringBuilder [AppendJoin](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder.appendjoin)(this StringBuilder @this, string separator, params string[] values)
  - StringBuilder [AppendJoin](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder.appendjoin)(this StringBuilder @this, char separator, params object[] values)
  - StringBuilder [AppendJoin](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder.appendjoin)(this StringBuilder @this, char separator, params string[] values)
  - ChunkEnumerator [GetChunks](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder.getchunks)(this StringBuilder @this)
  - StringBuilder [Insert](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder.insert#system-text-stringbuilder-insert%28system-int32-system-readonlyspan%28%28system-char%29%29%29)(this StringBuilder @this, int index, ReadOnlySpan&lt;char&gt; value)

- System.Linq
  - TResult[] [ToArray](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.toarray)&lt;TResult&gt;(this IEnumerable&lt;TResult&gt; source)
  - List&lt;TResult&gt; [ToList](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tolist)&lt;TResult&gt;(this IEnumerable&lt;TResult&gt; source)
  - ILookup&lt;TKey, TSource&gt; [ToLookup](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tolookup)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - ILookup&lt;TKey, TElement&gt; [ToLookup](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tolookup)&lt;TSource, TKey, TElement&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TSource, TElement&gt; elementSelector)
  - IEnumerable&lt;TResult&gt; [Cast](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.cast)&lt;TResult&gt;(this IEnumerable source)
  - IEnumerable&lt;TResult&gt; [OfType](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.oftype)&lt;TResult&gt;(this IEnumerable source)
  - IEnumerable&lt;TSource&gt; [Where](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.where#system-linq-enumerable-where-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-boolean%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - IEnumerable&lt;TSource&gt; [Where](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.where#system-linq-enumerable-where-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-int32-system-boolean%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, int, bool&gt; predicate)
  - IEnumerable&lt;TResult&gt; [Select](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.select#system-linq-enumerable-select-2%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-1%29%29%29)&lt;TSource, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TResult&gt; selector)
  - IEnumerable&lt;TResult&gt; [Select](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.select#system-linq-enumerable-select-2%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-int32-1%29%29%29)&lt;TSource, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, int, TResult&gt; selector)
  - IOrderedEnumerable&lt;TSource&gt; [OrderBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.orderby#system-linq-enumerable-orderby-2%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-1%29%29%29)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - IOrderedEnumerable&lt;TSource&gt; [OrderBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.orderby#system-linq-enumerable-orderby-2%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-1%29%29-system-collections-generic-icomparer%28%28-1%29%29%29)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, IComparer&lt;TKey&gt; comparer)
  - IOrderedEnumerable&lt;TSource&gt; [OrderByDescending](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.orderbydescending)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - IOrderedEnumerable&lt;TSource&gt; [OrderByDescending](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.orderbydescending)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, IComparer&lt;TKey&gt; comparer)
  - IOrderedEnumerable&lt;TSource&gt; [ThenBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.thenby#system-linq-enumerable-thenby-2%28system-linq-iorderedenumerable%28%28-0%29%29-system-func%28%28-0-1%29%29%29)&lt;TSource, TKey&gt;(this IOrderedEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - IOrderedEnumerable&lt;TSource&gt; [ThenBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.thenby#system-linq-enumerable-thenby-2%28system-linq-iorderedenumerable%28%28-0%29%29-system-func%28%28-0-1%29%29-system-collections-generic-icomparer%28%28-1%29%29%29)&lt;TSource, TKey&gt;(this IOrderedEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, IComparer&lt;TKey&gt; comparer)
  - IOrderedEnumerable&lt;TSource&gt; [ThenByDescending](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.thenbydescending)&lt;TSource, TKey&gt;(this IOrderedEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - IOrderedEnumerable&lt;TSource&gt; [ThenByDescending](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.thenbydescending)&lt;TSource, TKey&gt;(this IOrderedEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, IComparer&lt;TKey&gt; comparer)
  - TSource [First](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.first#system-linq-enumerable-first-1%28system-collections-generic-ienumerable%28%28-0%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - TSource [First](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.first#system-linq-enumerable-first-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-boolean%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - TSource [FirstOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.firstordefault#system-linq-enumerable-firstordefault-1%28system-collections-generic-ienumerable%28-0%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - TSource [FirstOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.firstordefault#system-linq-enumerable-firstordefault-1%28system-collections-generic-ienumerable%28-0%29%29-0%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; @this, TSource defaultValue)
  - TSource [FirstOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.firstordefault#system-linq-enumerable-firstordefault-1%28system-collections-generic-ienumerable%28-0%29%29-system-func%28%28-0-system-boolean%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - TSource [FirstOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.firstordefault#system-linq-enumerable-firstordefault-1%28system-collections-generic-ienumerable%28-0%29%29-system-func%28%28-0-system-boolean%29%29-0%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; @this, Func&lt;TSource, bool&gt; predicate, TSource defaultValue)
  - TSource [Single](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.single#system-linq-enumerable-single-1%28system-collections-generic-ienumerable%28%28-0%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - TSource [Single](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.single#system-linq-enumerable-single-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-boolean%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - TSource [SingleOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.singleordefault#system-linq-enumerable-singleordefault-1%28system-collections-generic-ienumerable%28%28-0%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - TSource [SingleOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.singleordefault#system-linq-enumerable-singleordefault-1%28system-collections-generic-ienumerable%28%28-0%29%29-0%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; @this, TSource defaultValue)
  - TSource [SingleOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.singleordefault#system-linq-enumerable-singleordefault-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-boolean%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; @this, Func&lt;TSource, bool&gt; predicate, TSource defaultValue)
  - TSource [SingleOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.singleordefault#system-linq-enumerable-singleordefault-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-boolean%29%29-0%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - TSource [Last](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.last#system-linq-enumerable-last-1%28system-collections-generic-ienumerable%28%28-0%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - TSource [Last](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.last#system-linq-enumerable-last-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-boolean%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - TSource [LastOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.lastordefault#system-linq-enumerable-lastordefault-1%28system-collections-generic-ienumerable%28%28-0%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - TSource [LastOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.lastordefault#system-linq-enumerable-lastordefault-1%28system-collections-generic-ienumerable%28%28-0%29%29-0%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; @this, TSource defaultValue)
  - TSource [LastOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.lastordefault#system-linq-enumerable-lastordefault-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-boolean%29%29%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - TSource [LastOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.lastordefault#system-linq-enumerable-lastordefault-1%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-system-boolean%29%29-0%29)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; @this, Func&lt;TSource, bool&gt; predicate, TSource defaultValue)
  - TSource [Min](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.min)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - TResult [Min](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.min)&lt;TSource, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TResult&gt; selector)
  - TItem [MinBy](https://learn.microsoft.com/dotnet/api/system.linq.queryable.minby#system-linq-queryable-minby-2%28system-linq-iqueryable%28%28-0%29%29-system-linq-expressions-expression%28%28system-func%28%28-0-1%29%29%29%29%29)&lt;TItem, TKey&gt;(this IEnumerable&lt;TItem&gt; @this, Func&lt;TItem, TKey&gt; keySelector)
  - TItem [MinBy](https://learn.microsoft.com/dotnet/api/system.linq.queryable.minby#system-linq-queryable-minby-2%28system-linq-iqueryable%28%28-0%29%29-system-linq-expressions-expression%28%28system-func%28%28-0-1%29%29%29%29-system-collections-generic-icomparer%28%28-0%29%29%29)&lt;TItem, TKey&gt;(this IEnumerable&lt;TItem&gt; @this, Func&lt;TItem, TKey&gt; keySelector, IComparer&lt;TKey&gt; comparer)
  - TSource [Max](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.max)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - TResult [Max](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.max)&lt;TSource, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TResult&gt; selector)
  - TValue [Sum](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.sum)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TValue&gt; selector) — also for the elements themselves; `TValue` is `int`, `long`, `float`, `double`, `decimal` or a nullable of these
  - double [Average](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.average)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TValue&gt; selector) — also for the elements themselves; `TValue` is `int`, `long`, `float`, `double`, `decimal` or a nullable of these (`float` and `decimal` return their own type)
  - bool [Any](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.any)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - bool [Any](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.any)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - bool [All](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.all)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - int [Count](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.count)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - int [Count](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.count)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - TAccumulate [Aggregate](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.aggregate)&lt;TSource, TAccumulate&gt;(this IEnumerable&lt;TSource&gt; source, TAccumulate seed, Func&lt;TAccumulate, TSource, TAccumulate&gt; func)
  - TResult [Aggregate](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.aggregate)&lt;TSource, TAccumulate, TResult&gt;(this IEnumerable&lt;TSource&gt; source, TAccumulate seed, Func&lt;TAccumulate, TSource, TAccumulate&gt; func, Func&lt;TAccumulate, TResult&gt; resultSelector)
  - TSource [Aggregate](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.aggregate)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TSource, TSource&gt; func)
  - TItem [MaxBy](https://learn.microsoft.com/dotnet/api/system.linq.queryable.maxby#system-linq-queryable-maxby-2%28system-linq-iqueryable%28%28-0%29%29-system-linq-expressions-expression%28%28system-func%28%28-0-1%29%29%29%29%29)&lt;TItem, TKey&gt;(this IEnumerable&lt;TItem&gt; @this, Func&lt;TItem, TKey&gt; keySelector)
  - TItem [MaxBy](https://learn.microsoft.com/dotnet/api/system.linq.queryable.maxby#system-linq-queryable-maxby-2%28system-linq-iqueryable%28%28-0%29%29-system-linq-expressions-expression%28%28system-func%28%28-0-1%29%29%29%29-system-collections-generic-icomparer%28%28-0%29%29%29)&lt;TItem, TKey&gt;(this IEnumerable&lt;TItem&gt; @this, Func&lt;TItem, TKey&gt; keySelector, IComparer&lt;TKey&gt; comparer)
  - IEnumerable&lt;IGrouping&lt;TKey, TSource&gt;&gt; [GroupBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupby#system-linq-enumerable-groupby-2%28system-collections-generic-ienumerable%28%28-0%29%29-system-func%28%28-0-1%29%29%29)&lt;TSource, TKey&gt;(IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - IEnumerable&lt;IGrouping&lt;TKey, TElement&gt;&gt; [GroupBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupby)&lt;TSource, TKey, TElement&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TSource, TElement&gt; elementSelector)
  - IEnumerable&lt;TResult&gt; [GroupBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupby)&lt;TSource, TKey, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TKey, IEnumerable&lt;TSource&gt;, TResult&gt; resultSelector)
  - IEnumerable&lt;TResult&gt; [GroupBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupby)&lt;TSource, TKey, TElement, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TSource, TElement&gt; elementSelector, Func&lt;TKey, IEnumerable&lt;TElement&gt;, TResult&gt; resultSelector)
  - IEnumerable&lt;IGrouping&lt;TKey, TElement&gt;&gt; [GroupBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupby)&lt;TSource, TKey, TElement&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TSource, TElement&gt; elementSelector, IEqualityComparer&lt;TKey&gt; comparer)
  - IEnumerable&lt;TResult&gt; [GroupBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupby)&lt;TSource, TKey, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TKey, IEnumerable&lt;TSource&gt;, TResult&gt; resultSelector, IEqualityComparer&lt;TKey&gt; comparer)
  - IEnumerable&lt;TResult&gt; [GroupBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupby)&lt;TSource, TKey, TElement, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TSource, TElement&gt; elementSelector, Func&lt;TKey, IEnumerable&lt;TElement&gt;, TResult&gt; resultSelector, IEqualityComparer&lt;TKey&gt; comparer)
  - IEnumerable&lt;TResult&gt; [Join](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.join)&lt;TOuter, TInner, TKey, TResult&gt;(this IEnumerable&lt;TOuter&gt; outer, IEnumerable&lt;TInner&gt; inner, Func&lt;TOuter, TKey&gt; outerKeySelector, Func&lt;TInner, TKey&gt; innerKeySelector, Func&lt;TOuter, TInner, TResult&gt; resultSelector)
  - IEnumerable&lt;TResult&gt; [GroupJoin](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupjoin)&lt;TOuter, TInner, TKey, TResult&gt;(this IEnumerable&lt;TOuter&gt; outer, IEnumerable&lt;TInner&gt; inner, Func&lt;TOuter, TKey&gt; outerKeySelector, Func&lt;TInner, TKey&gt; innerKeySelector, Func&lt;TOuter, IEnumerable&lt;TInner&gt;, TResult&gt; resultSelector)
  - IEnumerable&lt;TResult&gt; [Join](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.join)&lt;TOuter, TInner, TKey, TResult&gt;(this IEnumerable&lt;TOuter&gt; outer, IEnumerable&lt;TInner&gt; inner, Func&lt;TOuter, TKey&gt; outerKeySelector, Func&lt;TInner, TKey&gt; innerKeySelector, Func&lt;TOuter, TInner, TResult&gt; resultSelector, IEqualityComparer&lt;TKey&gt; comparer)
  - IEnumerable&lt;TResult&gt; [GroupJoin](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.groupjoin)&lt;TOuter, TInner, TKey, TResult&gt;(this IEnumerable&lt;TOuter&gt; outer, IEnumerable&lt;TInner&gt; inner, Func&lt;TOuter, TKey&gt; outerKeySelector, Func&lt;TInner, TKey&gt; innerKeySelector, Func&lt;TOuter, IEnumerable&lt;TInner&gt;, TResult&gt; resultSelector, IEqualityComparer&lt;TKey&gt; comparer)
  - IEnumerable&lt;TItem&gt; [Prepend](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.prepend)&lt;TItem&gt;(this IEnumerable&lt;TItem&gt; @this, TItem item)
  - IEnumerable&lt;TItem&gt; [Append](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.append)&lt;TItem&gt;(this IEnumerable&lt;TItem&gt; @this, TItem item)
  - bool [TryGetNonEnumeratedCount](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.trygetnonenumeratedcount)&lt;TItem&gt;(this IEnumerable&lt;TItem&gt; source, out int count)
  - IEnumerable&lt;TItem&gt; [Zip](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.zip#system-linq-enumerable-zip-3%28system-collections-generic-ienumerable%28%28-0%29%29-system-collections-generic-ienumerable%28%28-1%29%29-system-func%28%28-0-1-2%29%29%29)&lt;TFirst, TSecond, TResult&gt;(IEnumerable&lt;TFirst&gt; @this, IEnumerable&lt;TSecond&gt; second, Func&lt;TFirst, TSecond, TResult&gt; resultSelector)
  - IEnumerable&lt;(TFirst First, TSecond Second)&gt; [Zip](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.zip)&lt;TFirst, TSecond&gt;(this IEnumerable&lt;TFirst&gt; @this, IEnumerable&lt;TSecond&gt; second)
  - IEnumerable&lt;(TFirst First, TSecond Second, TThird Third)&gt; [Zip](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.zip)&lt;TFirst, TSecond, TThird&gt;(this IEnumerable&lt;TFirst&gt; @this, IEnumerable&lt;TSecond&gt; second, IEnumerable&lt;TThird&gt; third)
  - IEnumerable&lt;TSource[]&gt; [Chunk](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.chunk)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, int size)
  - IEnumerable&lt;TSource&gt; [DistinctBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.distinctby)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - IEnumerable&lt;TSource&gt; [ExceptBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.exceptby)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TKey&gt; second, Func&lt;TSource, TKey&gt; keySelector)
  - IEnumerable&lt;TSource&gt; [IntersectBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.intersectby)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TKey&gt; second, Func&lt;TSource, TKey&gt; keySelector)
  - IEnumerable&lt;TSource&gt; [UnionBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.unionby)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second, Func&lt;TSource, TKey&gt; keySelector)
  - IOrderedEnumerable&lt;T&gt; [Order](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.order)&lt;T&gt;(this IEnumerable&lt;T&gt; source)
  - IOrderedEnumerable&lt;T&gt; [OrderDescending](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.orderdescending)&lt;T&gt;(this IEnumerable&lt;T&gt; source)
  - IEnumerable&lt;(int Index, TSource Item)&gt; [Index](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.index)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - IEnumerable&lt;KeyValuePair&lt;TKey, int&gt;&gt; [CountBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.countby)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - IEnumerable&lt;KeyValuePair&lt;TKey, TAccumulate&gt;&gt; [AggregateBy](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.aggregateby)&lt;TSource, TKey, TAccumulate&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TKey, TAccumulate&gt; seed, Func&lt;TAccumulate, TSource, TAccumulate&gt; func)
  - IEnumerable&lt;TSource&gt; [Shuffle](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.shuffle)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - IEnumerable&lt;TResult&gt; [LeftJoin](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.leftjoin)&lt;TOuter, TInner, TKey, TResult&gt;(this IEnumerable&lt;TOuter&gt; outer, IEnumerable&lt;TInner&gt; inner, Func&lt;TOuter, TKey&gt; outerKeySelector, Func&lt;TInner, TKey&gt; innerKeySelector, Func&lt;TOuter, TInner, TResult&gt; resultSelector)
  - IEnumerable&lt;TResult&gt; [RightJoin](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.rightjoin)&lt;TOuter, TInner, TKey, TResult&gt;(this IEnumerable&lt;TOuter&gt; outer, IEnumerable&lt;TInner&gt; inner, Func&lt;TOuter, TKey&gt; outerKeySelector, Func&lt;TInner, TKey&gt; innerKeySelector, Func&lt;TOuter, TInner, TResult&gt; resultSelector)
  - IEnumerable&lt;TSource&gt; [Reverse](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.reverse)&lt;TSource&gt;(this TSource[] source)
  - IEnumerable&lt;T&gt; [Sequence](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.sequence)&lt;T&gt;(T start, T endInclusive, T step)
  - IEnumerable&lt;T&gt; [InfiniteSequence](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.infinitesequence)&lt;T&gt;(T start, T step)
  - IEnumerable&lt;TSource&gt; [TakeLast](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.takelast)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, int count)
  - IEnumerable&lt;TSource&gt; [SkipLast](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.skiplast)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, int count)

- System.Delegate
  - MethodInfo [GetMethodInfo](https://learn.microsoft.com/dotnet/api/system.reflection.runtimereflectionextensions.getmethodinfo)(this Delegate @this)

- System.Random
  - long [NextInt64](https://learn.microsoft.com/dotnet/api/system.random.nextint64#system-random-nextint64)(this Random @this)
  - long [NextInt64](https://learn.microsoft.com/dotnet/api/system.random.nextint64#system-random-nextint64%28system-int64%29)(this Random @this, long maxValue)
  - long [NextInt64](https://learn.microsoft.com/dotnet/api/system.random.nextint64#system-random-nextint64%28system-int64-system-int64%29)(this Random @this, long minValue, long maxValue)
  - float [NextSingle](https://learn.microsoft.com/dotnet/api/system.random.nextsingle)(this Random @this)
  - void [NextBytes](https://learn.microsoft.com/dotnet/api/system.random.nextbytes#system-random-nextbytes%28system-span%28%28system-byte%29%29%29)(this Random @this, Span&lt;byte&gt; buffer)
  - T[] [GetItems](https://learn.microsoft.com/dotnet/api/system.random.getitems)&lt;T&gt;(this Random @this, T[] choices, int length)
  - void [GetItems](https://learn.microsoft.com/dotnet/api/system.random.getitems)&lt;T&gt;(this Random @this, ReadOnlySpan&lt;T&gt; choices, Span&lt;T&gt; destination)
  - void [Shuffle](https://learn.microsoft.com/dotnet/api/system.random.shuffle)&lt;T&gt;(this Random @this, T[] values)
  - void [Shuffle](https://learn.microsoft.com/dotnet/api/system.random.shuffle)&lt;T&gt;(this Random @this, Span&lt;T&gt; values)
  - string [GetHexString](https://learn.microsoft.com/dotnet/api/system.random.gethexstring#system-random-gethexstring%28system-int32-system-boolean%29)(this Random @this, int length, bool lowercase = false)
  - void [GetHexString](https://learn.microsoft.com/dotnet/api/system.random.gethexstring#system-random-gethexstring%28system-span%28%28system-char%29%29-system-boolean%29)(this Random @this, Span&lt;char&gt; destination, bool lowercase = false)
  - string [GetString](https://learn.microsoft.com/dotnet/api/system.random.getstring)(this Random @this, ReadOnlySpan&lt;char&gt; choices, int length)

- System.Reflection.Assembly  
  - Attribute [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-assembly-system-type%29)(this Assembly element, Type attributeType)  
  - T [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-assembly%29)&lt;T&gt;(this Assembly element)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-assembly%29)(this Assembly element)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-assembly-system-type%29)(this Assembly element, Type attributeType)  
  - IEnumerable&lt;T&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-assembly%29)&lt;T&gt;(this Assembly element)  
  - bool [IsDefined](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.isdefined#system-reflection-customattributeextensions-isdefined%28system-reflection-assembly-system-type%29)(this Assembly element, Type attributeType)

- System.Reflection.Module  
  - Attribute [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-module-system-type%29)(this Module element, Type attributeType)  
  - T [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-module%29)&lt;T&gt;(this Module element)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-module%29)(this Module element)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-module-system-type%29)(this Module element, Type attributeType)  
  - IEnumerable&lt;T&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-module%29)&lt;T&gt;(this Module element)  
  - bool [IsDefined](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.isdefined#system-reflection-customattributeextensions-isdefined%28system-reflection-module-system-type%29)(this Module element, Type attributeType)

- System.Reflection.MemberInfo  
  - Attribute [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-memberinfo-system-type%29)(this MemberInfo element, Type attributeType)  
  - Attribute [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-memberinfo-system-type-system-boolean%29)(this MemberInfo element, Type attributeType, bool inherit)  
  - T [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-memberinfo%29)&lt;T&gt;(this MemberInfo element)  
  - T [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-memberinfo-system-boolean%29)&lt;T&gt;(this MemberInfo element, bool inherit)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-memberinfo%29)(this MemberInfo element)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-memberinfo-system-boolean%29)(this MemberInfo element, bool inherit)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-memberinfo-system-type%29)(this MemberInfo element, Type attributeType)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-memberinfo-system-type-system-boolean%29)(this MemberInfo element, Type attributeType, bool inherit)  
  - IEnumerable&lt;T&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-memberinfo%29)&lt;T&gt;(this MemberInfo element)  
  - IEnumerable&lt;T&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-memberinfo-system-boolean%29)&lt;T&gt;(this MemberInfo element, bool inherit)  
  - bool [IsDefined](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.isdefined#system-reflection-customattributeextensions-isdefined%28system-reflection-memberinfo-system-type%29)(this MemberInfo element, Type attributeType)  
  - bool [IsDefined](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.isdefined#system-reflection-customattributeextensions-isdefined%28system-reflection-memberinfo-system-type-system-boolean%29)(this MemberInfo element, Type attributeType, bool inherit)

- System.Reflection.ParameterInfo  
  - Attribute [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-parameterinfo-system-type%29)(this ParameterInfo element, Type attributeType)  
  - Attribute [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-parameterinfo-system-type-system-boolean%29)(this ParameterInfo element, Type attributeType, bool inherit)  
  - T [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-parameterinfo%29)&lt;T&gt;(this ParameterInfo element)  
  - T [GetCustomAttribute](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattribute#system-reflection-customattributeextensions-getcustomattribute%28system-reflection-parameterinfo-system-boolean%29)&lt;T&gt;(this ParameterInfo element, bool inherit)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-parameterinfo%29)(this ParameterInfo element)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-parameterinfo-system-boolean%29)(this ParameterInfo element, bool inherit)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-parameterinfo-system-type%29)(this ParameterInfo element, Type attributeType)  
  - IEnumerable&lt;Attribute&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-parameterinfo-system-type-system-boolean%29)(this ParameterInfo element, Type attributeType, bool inherit)  
  - IEnumerable&lt;T&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-parameterinfo%29)&lt;T&gt;(this ParameterInfo element)  
  - IEnumerable&lt;T&gt; [GetCustomAttributes](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.getcustomattributes#system-reflection-customattributeextensions-getcustomattributes%28system-reflection-parameterinfo-system-boolean%29)&lt;T&gt;(this ParameterInfo element, bool inherit)  
  - bool [IsDefined](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.isdefined#system-reflection-customattributeextensions-isdefined%28system-reflection-parameterinfo-system-type%29)(this ParameterInfo element, Type attributeType)  
  - bool [IsDefined](https://learn.microsoft.com/dotnet/api/system.reflection.customattributeextensions.isdefined#system-reflection-customattributeextensions-isdefined%28system-reflection-parameterinfo-system-type-system-boolean%29)(this ParameterInfo element, Type attributeType, bool inherit)

- System.Reflection.MethodInfo
  - Delegate [CreateDelegate](https://learn.microsoft.com/dotnet/api/system.reflection.methodinfo.createdelegate#system-reflection-methodinfo-createdelegate%28system-type%29)(this MethodInfo @this, Type result)

- System.Reflection.ParameterInfo
  - bool [HasDefaultValue](https://learn.microsoft.com/dotnet/api/system.reflection.parameterinfo.hasdefaultvalue) { get; }

- System.Reflection.PropertyInfo
  - object [GetValue](https://learn.microsoft.com/dotnet/api/system.reflection.propertyinfo.getvalue#system-reflection-propertyinfo-getvalue%28system-object%29)(this PropertyInfo @this, object obj)
  - void [SetValue](https://learn.microsoft.com/dotnet/api/system.reflection.propertyinfo.setvalue#system-reflection-propertyinfo-setvalue%28system-object-system-object%29)(this PropertyInfo @this, object obj, object value)

- System.String
  - int [GetHashCode](https://learn.microsoft.com/dotnet/api/system.string.gethashcode#system-string-gethashcode%28system-stringcomparison%29)(this string @this, StringComparison comparisonType)
  - bool [Contains](https://learn.microsoft.com/dotnet/api/system.string.contains#system-string-contains%28system-string-system-stringcomparison%29)(this string @this, string value, StringComparison comparisonType)
  - bool [Contains](https://learn.microsoft.com/dotnet/api/system.string.contains#system-string-contains%28system-char%29)(this string @this, char value)
  - bool [Contains](https://learn.microsoft.com/dotnet/api/system.string.contains#system-string-contains%28system-char-system-stringcomparison%29)(this string @this, char value, StringComparison comparisonType)
  - bool [StartsWith](https://learn.microsoft.com/dotnet/api/system.string.startswith#system-string-startswith%28system-char%29)(this string @this, char value)
  - bool [EndsWith](https://learn.microsoft.com/dotnet/api/system.string.endswith#system-string-endswith%28system-char%29)(this string @this, char value)
  - string [Trim](https://learn.microsoft.com/dotnet/api/system.string.trim#system-string-trim%28system-char%29)(this string @this, char trimChar)
  - string [TrimStart](https://learn.microsoft.com/dotnet/api/system.string.trimstart#system-string-trimstart%28system-char%29)(this string @this, char trimChar)
  - string [TrimEnd](https://learn.microsoft.com/dotnet/api/system.string.trimend#system-string-trimend%28system-char%29)(this string @this, char trimChar)
  - string [Replace](https://learn.microsoft.com/dotnet/api/system.string.replace#system-string-replace%28system-string-system-string-system-stringcomparison%29)(this string @this, string oldValue, string? newValue, StringComparison comparisonType)
  - string [Replace](https://learn.microsoft.com/dotnet/api/system.string.replace#system-string-replace%28system-string-system-string-system-boolean-system-globalization-cultureinfo%29)(this string @this, string oldValue, string? newValue, bool ignoreCase, CultureInfo? culture)
  - string [ReplaceLineEndings](https://learn.microsoft.com/dotnet/api/system.string.replacelineendings#system-string-replacelineendings)(this string @this)
  - string [ReplaceLineEndings](https://learn.microsoft.com/dotnet/api/system.string.replacelineendings#system-string-replacelineendings%28system-string%29)(this string @this, string replacementText)
  - LineSplitEnumerator [EnumerateLines](https://learn.microsoft.com/dotnet/api/system.string.enumeratelines)(this string @this)
  - void [CopyTo](https://learn.microsoft.com/dotnet/api/system.string.copyto#system-string-copyto%28system-span%28%28system-char%29%29%29)(this string @this, Span&lt;char&gt; destination)
  - bool [TryCopyTo](https://learn.microsoft.com/dotnet/api/system.string.trycopyto)(this string @this, Span&lt;char&gt; destination)
  - string[] [Split](https://learn.microsoft.com/dotnet/api/system.string.split#system-string-split%28system-char-system-stringsplitoptions%29)(this string @this, char separator, StringSplitOptions options = StringSplitOptions.None)
  - string[] [Split](https://learn.microsoft.com/dotnet/api/system.string.split#system-string-split%28system-char-system-int32-system-stringsplitoptions%29)(this string @this, char separator, int count, StringSplitOptions options = StringSplitOptions.None)
  - string[] [Split](https://learn.microsoft.com/dotnet/api/system.string.split#system-string-split%28system-string-system-stringsplitoptions%29)(this string @this, string separator, StringSplitOptions options = StringSplitOptions.None)
  - string[] [Split](https://learn.microsoft.com/dotnet/api/system.string.split#system-string-split%28system-string-system-int32-system-stringsplitoptions%29)(this string @this, string separator, int count, StringSplitOptions options = StringSplitOptions.None)
  - int [IndexOf](https://learn.microsoft.com/dotnet/api/system.string.indexof#system-string-indexof%28system-char-system-stringcomparison%29)(this string @this, char value, StringComparison comparisonType)
  - ReadOnlySpan&lt;char&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan%28system-string%29)(this string @this)
  - ReadOnlySpan&lt;char&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan%28system-string-system-int32%29)(this string @this, int start)
  - ReadOnlySpan&lt;char&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan%28system-string-system-int32-system-int32%29)(this string @this, int start, int length)
  - ReadOnlySpan&lt;char&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan%28system-string-system-index%29)(this string @this, Index startIndex)
  - ReadOnlySpan&lt;char&gt; [AsSpan](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asspan#system-memoryextensions-asspan%28system-string-system-range%29)(this string @this, Range range)
  - ReadOnlyMemory&lt;char&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory%28system-string%29)(this string @this)
  - ReadOnlyMemory&lt;char&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory%28system-string-system-int32%29)(this string @this, int start)
  - ReadOnlyMemory&lt;char&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory%28system-string-system-int32-system-int32%29)(this string @this, int start, int length)
  - ReadOnlyMemory&lt;char&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory%28system-string-system-index%29)(this string @this, Index startIndex)
  - ReadOnlyMemory&lt;char&gt; [AsMemory](https://learn.microsoft.com/dotnet/api/system.memoryextensions.asmemory#system-memoryextensions-asmemory%28system-string-system-range%29)(this string @this, Range range)

- System.Type
  - TypeInfo [GetTypeInfo](https://learn.microsoft.com/dotnet/api/system.reflection.introspectionextensions.gettypeinfo)(this Type @this)

- System.Numerics.Matrix3x2
  - float [GetElement](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.getelement)(this Matrix3x2 @this, int row, int column)
  - Matrix3x2 [WithElement](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.withelement)(this Matrix3x2 @this, int row, int column, float value)
  - Vector2 [GetRow](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.getrow)(this Matrix3x2 @this, int index)
  - Matrix3x2 [WithRow](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.withrow)(this Matrix3x2 @this, int index, Vector2 value)
  - Vector2 [X](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.x) / [Y](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.y) / [Z](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.z) (extension properties)
  - Matrix3x2 [WithX](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.withx)(this Matrix3x2 @this, Vector2 value) / WithY / WithZ
  - Matrix3x2 [Create](https://learn.microsoft.com/dotnet/api/system.numerics.matrix3x2.create)(...) - multiple overloads

- System.Numerics.Matrix4x4
  - Vector4 [GetRow](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.getrow)(this Matrix4x4 @this, int index)
  - Matrix4x4 [WithRow](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.withrow)(this Matrix4x4 @this, int index, Vector4 value)
  - Vector4 [X](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.x) / [Y](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.y) / [Z](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.z) / [W](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.w) (extension properties)
  - Matrix4x4 [WithX](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.withx)(this Matrix4x4 @this, Vector4 value) / WithY / WithZ / WithW
  - Matrix4x4 [Create](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.create)(...) - multiple overloads
  - Matrix4x4 [CreateBillboardLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createbillboardlefthanded)(...)
  - Matrix4x4 [CreateConstrainedBillboardLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createconstrainedbillboardlefthanded)(...)
  - Matrix4x4 [CreateLookAtLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createlookatlefthanded)(...)
  - Matrix4x4 [CreateLookToLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createlooktolefthanded)(...)
  - Matrix4x4 [CreateOrthographicLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createorthographiclefthanded)(...)
  - Matrix4x4 [CreateOrthographicOffCenterLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createorthographicoffcenterlefthanded)(...)
  - Matrix4x4 [CreatePerspectiveLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createperspectivelefthanded)(...)
  - Matrix4x4 [CreatePerspectiveFieldOfViewLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createperspectivefieldofviewlefthanded)(...)
  - Matrix4x4 [CreatePerspectiveOffCenterLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createperspectiveoffcenterlefthanded)(...)
  - Matrix4x4 [CreateViewportLeftHanded](https://learn.microsoft.com/dotnet/api/system.numerics.matrix4x4.createviewportlefthanded)(...)

- System.Numerics.Plane
  - Plane [Create](https://learn.microsoft.com/dotnet/api/system.numerics.plane.create)(Vector4 value)
  - Plane [Create](https://learn.microsoft.com/dotnet/api/system.numerics.plane.create)(Vector3 normal, float d)
  - Plane [Create](https://learn.microsoft.com/dotnet/api/system.numerics.plane.create)(float x, float y, float z, float d)

- System.Numerics.Quaternion
  - Quaternion [Zero](https://learn.microsoft.com/dotnet/api/system.numerics.quaternion.zero) (static property)
  - float [GetElement](https://learn.microsoft.com/dotnet/api/system.numerics.quaternion.item)(this Quaternion @this, int index)
  - Quaternion [WithElement](https://learn.microsoft.com/dotnet/api/system.numerics.quaternion.item)(this Quaternion @this, int index, float value)
  - Quaternion [Create](https://learn.microsoft.com/dotnet/api/system.numerics.quaternion.create)(Vector3 vectorPart, float scalarPart)
  - Quaternion [Create](https://learn.microsoft.com/dotnet/api/system.numerics.quaternion.create)(float x, float y, float z, float w)

- System.Numerics.Vector&lt;T&gt; (.NET Framework and .NET Standard)
  - void [CopyTo](https://learn.microsoft.com/dotnet/api/system.numerics.vector-1.copyto)(this Vector&lt;T&gt; @this, Span&lt;T&gt; destination)
  - void [CopyTo](https://learn.microsoft.com/dotnet/api/system.numerics.vector-1.copyto)(this Vector&lt;T&gt; @this, Span&lt;byte&gt; destination)
  - bool [TryCopyTo](https://learn.microsoft.com/dotnet/api/system.numerics.vector-1.trycopyto)(this Vector&lt;T&gt; @this, Span&lt;T&gt; destination)
  - bool [TryCopyTo](https://learn.microsoft.com/dotnet/api/system.numerics.vector-1.trycopyto)(this Vector&lt;T&gt; @this, Span&lt;byte&gt; destination)

- System.Runtime.Intrinsics.Vector64 / Vector128 / Vector256 / Vector512 (the members of .NET 10; shown for Vector128)
  - Vector128&lt;T&gt; [AddSaturate](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.addsaturate)&lt;T&gt;(Vector128&lt;T&gt; left, Vector128&lt;T&gt; right)
  - Vector128&lt;T&gt; [SubtractSaturate](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.subtractsaturate)&lt;T&gt;(Vector128&lt;T&gt; left, Vector128&lt;T&gt; right)
  - Vector128&lt;TNarrow&gt; [NarrowWithSaturation](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.narrowwithsaturation)(Vector128&lt;TWide&gt; lower, Vector128&lt;TWide&gt; upper) (whole numbers, and `double` to `float`)
  - bool [All](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.all)&lt;T&gt;(Vector128&lt;T&gt; vector, T value)
  - bool [Any](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.any)&lt;T&gt;(Vector128&lt;T&gt; vector, T value)
  - bool [None](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.none)&lt;T&gt;(Vector128&lt;T&gt; vector, T value)
  - int [Count](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.count)&lt;T&gt;(Vector128&lt;T&gt; vector, T value)
  - int [IndexOf](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.indexof)&lt;T&gt;(Vector128&lt;T&gt; vector, T value)
  - int [LastIndexOf](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.lastindexof)&lt;T&gt;(Vector128&lt;T&gt; vector, T value)
  - bool [AllWhereAllBitsSet](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.allwhereallbitsset)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - bool [AnyWhereAllBitsSet](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.anywhereallbitsset)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - bool [NoneWhereAllBitsSet](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.nonewhereallbitsset)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - int [CountWhereAllBitsSet](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.countwhereallbitsset)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - int [IndexOfWhereAllBitsSet](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.indexofwhereallbitsset)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - int [LastIndexOfWhereAllBitsSet](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.lastindexofwhereallbitsset)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [IsFinite](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.isfinite)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [IsInfinity](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.isinfinity)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [IsNegativeInfinity](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.isnegativeinfinity)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [IsNormal](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.isnormal)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [IsSubnormal](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.issubnormal)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [IsInteger](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.isinteger)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [IsEvenInteger](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.iseveninteger)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [IsOddInteger](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.isoddinteger)&lt;T&gt;(Vector128&lt;T&gt; vector)
  - Vector128&lt;T&gt; [ShuffleNative](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.shufflenative)(Vector128&lt;T&gt; vector, Vector128&lt;TIndex&gt; indices)
  - Plane [AsPlane](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.asplane)(this Vector128&lt;float&gt; value) (only Vector128)
  - Quaternion [AsQuaternion](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.asquaternion)(this Vector128&lt;float&gt; value) (only Vector128)
  - Vector128&lt;float&gt; [AsVector128](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.vector128.asvector128)(this Plane value) / (this Quaternion value) (only Vector128)

- System.RuntimeServices.CompilerServices.RuntimeHelpers
  - T[] [GetSubArray](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.runtimehelpers.getsubarray)&lt;T&gt;(T[] array, Range range)
  - int [OffsetToStringData](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.runtimehelpers.offsettostringdata)
  - void [InitializeArray](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.runtimehelpers.initializearray)(Array array, RuntimeFieldHandle fldHandle) (compiler use, forwards to the framework)

- System.Text.StringBuilder
  - void [Clear](https://learn.microsoft.com/dotnet/api/system.text.stringbuilder.clear#system-text-stringbuilder-clear)(this StringBuilder @this)

- System.Threading.Tasks
  - TaskAwaiter [GetAwaiter](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.getawaiter#system-threading-tasks-task-getawaiter)(this Task task)
  - TaskAwaiter&lt;TResult&gt; [GetAwaiter](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1.getawaiter)&lt;TResult&gt;(this Task&lt;TResult&gt; task)
  - ConfiguredTaskAwaitable [ConfigureAwait](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.configureawait#system-threading-tasks-task-configureawait%28system-boolean%29)(this Task task, bool continueOnCapturedContext)
  - ConfiguredTaskAwaitable&lt;TResult&gt; [ConfigureAwait](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1.configureawait#system-threading-tasks-task-1-configureawait%28system-boolean%29)&lt;TResult&gt;(this Task&lt;TResult&gt; task, bool continueOnCapturedContext)

- System.Threading.CancellationTokenSource
  - bool [TryReset](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtokensource.tryreset)(this CancellationTokenSource @this)
  - Task [CancelAsync](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtokensource.cancelasync)(this CancellationTokenSource @this)
  - void [CancelAfter](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtokensource.cancelafter#system-threading-cancellationtokensource-cancelafter%28system-int32%29)(this CancellationTokenSource @this, int millisecondsDelay)
  - void [CancelAfter](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtokensource.cancelafter#system-threading-cancellationtokensource-cancelafter%28system-timespan%29)(this CancellationTokenSource @this, TimeSpan delay)

- System.Threading.CancellationToken
  - CancellationTokenRegistration [Register](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken.register#system-threading-cancellationtoken-register%28system-action%28%28system-object-system-threading-cancellationtoken%29%29-system-object%29)(this CancellationToken @this, Action&lt;object?, CancellationToken&gt; callback, object? state)

- System.Runtime.CompilerServices.ConditionalWeakTable
  - void [AddOrUpdate](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.conditionalweaktable-2.addorupdate)&lt;TKey, TValue&gt;(this ConditionalWeakTable&lt;TKey, TValue&gt; @this, TKey key, TValue value)

- System.Threading.WaitHandle
  - void [Dispose](https://learn.microsoft.com/dotnet/api/system.threading.waithandle.dispose#system-threading-waithandle-dispose)(this WaitHandle @this)

- System.Threading.PeriodicTimer
  - TimeSpan [Period](https://learn.microsoft.com/dotnet/api/system.threading.periodictimer.period) (instance property)

- System.Threading.Tasks.Task
  - Task [WaitAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync%28system-timespan%29)(this Task @this, TimeSpan timeout)
  - Task [WaitAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync%28system-threading-cancellationtoken%29)(this Task @this, CancellationToken cancellationToken)
  - Task [WaitAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.waitasync#system-threading-tasks-task-waitasync%28system-timespan-system-threading-cancellationtoken%29)(this Task @this, TimeSpan timeout, CancellationToken cancellationToken)
  - bool [IsCompletedSuccessfully](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.iscompletedsuccessfully) (property)

- System.Threading.Tasks.TaskCompletionSource
  - bool [TrySetCanceled](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcompletionsource-1.trysetcanceled#system-threading-tasks-taskcompletionsource-1-trysetcanceled%28system-threading-cancellationtoken%29)&lt;TResult&gt;(this TaskCompletionSource&lt;TResult&gt; @this, CancellationToken cancellationToken)

- System.Diagnostics.Process
  - Task [WaitForExitAsync](https://learn.microsoft.com/dotnet/api/system.diagnostics.process.waitforexitasync)(this Process @this, CancellationToken cancellationToken = default)

- System.Text.RegularExpressions.Regex
  - int [Count](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.count)(this Regex @this, string input)
  - int [Count](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.count)(this Regex @this, ReadOnlySpan&lt;char&gt; input)
  - int [Count](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.count)(this Regex @this, string input, int startAt)
  - int [Count](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.count)(ReadOnlySpan&lt;char&gt; input, string pattern, RegexOptions options, TimeSpan matchTimeout)
  - long [LongCount](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.longcount)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - long [LongCount](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.longcount)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, bool&gt; predicate)
  - bool [SequenceEqual](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.sequenceequal)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second)
  - bool [SequenceEqual](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.sequenceequal)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second, IEqualityComparer&lt;TSource&gt; comparer)
  - IEnumerable&lt;TSource&gt; [AsEnumerable](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.asenumerable)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - IEnumerable&lt;TSource&gt; [Distinct](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.distinct)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - IEnumerable&lt;TSource&gt; [Distinct](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.distinct)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, IEqualityComparer&lt;TSource&gt; comparer)
  - IEnumerable&lt;TSource&gt; [Except](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.except)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second)
  - IEnumerable&lt;TSource&gt; [Except](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.except)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second, IEqualityComparer&lt;TSource&gt; comparer)
  - IEnumerable&lt;TSource&gt; [Intersect](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.intersect)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second)
  - IEnumerable&lt;TSource&gt; [Intersect](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.intersect)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second, IEqualityComparer&lt;TSource&gt; comparer)
  - IEnumerable&lt;TSource&gt; [Union](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.union)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second)
  - IEnumerable&lt;TSource&gt; [Union](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.union)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second, IEqualityComparer&lt;TSource&gt; comparer)
  - bool [Contains](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.contains)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, TSource value)
  - bool [Contains](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.contains)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, TSource value, IEqualityComparer&lt;TSource&gt; comparer)
  - IEnumerable&lt;TSource&gt; [Skip](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.skip)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, int count)
  - IEnumerable&lt;TSource&gt; [Take](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.take)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, int count)
  - IEnumerable&lt;TSource&gt; [Concat](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.concat)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; first, IEnumerable&lt;TSource&gt; second)
  - IEnumerable&lt;TSource&gt; [DefaultIfEmpty](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.defaultifempty)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source)
  - IEnumerable&lt;TSource&gt; [DefaultIfEmpty](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.defaultifempty)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, TSource defaultValue)
  - TSource [ElementAt](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.elementat)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, int index)
  - TSource [ElementAt](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.elementat)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Index index)
  - TSource [ElementAtOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.elementatordefault)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, int index)
  - TSource [ElementAtOrDefault](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.elementatordefault)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Index index)
  - Dictionary&lt;TKey, TSource&gt; [ToDictionary](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.todictionary)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector)
  - Dictionary&lt;TKey, TSource&gt; [ToDictionary](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.todictionary)&lt;TSource, TKey&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, IEqualityComparer&lt;TKey&gt; comparer)
  - Dictionary&lt;TKey, TElement&gt; [ToDictionary](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.todictionary)&lt;TSource, TKey, TElement&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TSource, TElement&gt; elementSelector)
  - Dictionary&lt;TKey, TElement&gt; [ToDictionary](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.todictionary)&lt;TSource, TKey, TElement&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, TKey&gt; keySelector, Func&lt;TSource, TElement&gt; elementSelector, IEqualityComparer&lt;TKey&gt; comparer)
  - IEnumerable&lt;TResult&gt; [SelectMany](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.selectmany)&lt;TSource, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, int, IEnumerable&lt;TResult&gt;&gt; selector)
  - IEnumerable&lt;TResult&gt; [SelectMany](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.selectmany)&lt;TSource, TCollection, TResult&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, int, IEnumerable&lt;TCollection&gt;&gt; collectionSelector, Func&lt;TSource, TCollection, TResult&gt; resultSelector)
  - IEnumerable&lt;TSource&gt; [SkipWhile](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.skipwhile)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, int, bool&gt; predicate)
  - IEnumerable&lt;TSource&gt; [TakeWhile](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.takewhile)&lt;TSource&gt;(this IEnumerable&lt;TSource&gt; source, Func&lt;TSource, int, bool&gt; predicate)
  - bool [IsMatch](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.ismatch)(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
  - Match [Match](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.match)(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
  - MatchCollection [Matches](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.matches)(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
  - string [Replace](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.replace)(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout)
  - string [Replace](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.replace)(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout)
  - string[] [Split](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.split)(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
  - TimeSpan [InfiniteMatchTimeout](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.infinitematchtimeout) (static extension property)
  - TimeSpan [MatchTimeout](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.matchtimeout) (extension property; always infinite before .NET Framework 4.5)
  - before .NET Framework 4.5 each match is searched for on a worker thread, which is aborted after the time-out but not before 50 ms; `NextMatch()` and a `MatchCollection` keep the time-out. The constructor `Regex(string, RegexOptions, TimeSpan)` cannot be added there: use the static methods, which cache the expression

- System.Collections.Generic.List
  - void [AddRange](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1.addrange)&lt;T&gt;(this List&lt;T&gt; @this, ReadOnlySpan&lt;T&gt; source)
  - void [InsertRange](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1.insertrange)&lt;T&gt;(this List&lt;T&gt; @this, int index, ReadOnlySpan&lt;T&gt; source)
  - void [CopyTo](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1.copyto)&lt;T&gt;(this List&lt;T&gt; @this, Span&lt;T&gt; destination)
  - List&lt;T&gt; [GetRange](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1.getrange)&lt;T&gt;(this List&lt;T&gt; @this, int index, int count)

- System.Half
  - Half [Clamp](https://learn.microsoft.com/dotnet/api/system.half.clamp)(Half value, Half min, Half max)

- System.Net.Http.HttpContent
  - Stream [ReadAsStream](https://learn.microsoft.com/dotnet/api/system.net.http.httpcontent.readasstream)(this HttpContent @this)

- System.Text.Json.JsonNamingPolicy
  - JsonNamingPolicy [SnakeCaseLower](https://learn.microsoft.com/dotnet/api/system.text.json.jsonnamingpolicy.snakecaselower) (static property)
  - JsonNamingPolicy [SnakeCaseUpper](https://learn.microsoft.com/dotnet/api/system.text.json.jsonnamingpolicy.snakecaseupper) (static property)
  - JsonNamingPolicy [KebabCaseLower](https://learn.microsoft.com/dotnet/api/system.text.json.jsonnamingpolicy.kebabcaselower) (static property)
  - JsonNamingPolicy [KebabCaseUpper](https://learn.microsoft.com/dotnet/api/system.text.json.jsonnamingpolicy.kebabcaseupper) (static property)

- System.StringSplitOptions
  - StringSplitOptions [TrimEntries](https://learn.microsoft.com/dotnet/api/system.stringsplitoptions) (constant value for frameworks without native support)

## Build/Test Guidelines

### Building

```sh
# Build for all target frameworks
dotnet build Backports/Backports.csproj

# Build for a specific target framework
dotnet build Backports/Backports.csproj -f net8.0
```

### Testing

```sh
# Run all tests
dotnet test Backports.Tests/Backports.Tests.csproj

# Run tests for a specific framework
dotnet test Backports.Tests/Backports.Tests.csproj -f net8.0

# Run a specific test category
dotnet test --filter "Category=Unit"
```

### Requirements

- .NET SDK 10.0+ (to build for all target frameworks)
- Visual Studio 2026 or later (recommended for multi-targeting support)
- NuGet package restore is automatic on build

## Usage

Below are some examples of how to use the features provided by this package. Note that the namespaces are kept original, so no additional using directives are needed.

### Range and Index

```csharp
public class Program {
    public static void Main() {
        int[] numbers = { 1, 2, 3, 4, 5 };
        var slice = numbers[1..^1];
        Console.WriteLine(string.Join(", ", slice)); // Output: 2, 3, 4
    }
}
```

### Lazy Initialization

```csharp
public class Program {
    private static Lazy<int> lazyValue = new Lazy<int>(() => ComputeValue());

    public static void Main() {
        Console.WriteLine(lazyValue.Value); // Output: Computed Value
    }

    private static int ComputeValue() {
        Console.WriteLine("Computed Value");
        return 42;
    }
}
```

### LINQ Methods

```csharp
using System.Collections.Generic;
using System.Linq;

public class Program {
    public static void Main() {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        var max = numbers.Max();
        var minBy = numbers.MinBy(n => n);

        Console.WriteLine($"Max: {max}");    // Output: Max: 5
        Console.WriteLine($"MinBy: {minBy}");// Output: MinBy: 1
    }
}
```

### Task Extensions

```csharp
using System.Threading.Tasks;

public class Program {
    public static async Task Main() {
        Task task = Task.Delay(1000);
        await task.ConfigureAwait(false);
        Console.WriteLine("Task completed");
    }
}
```

### Expression Trees

```csharp
using System;
using System.Linq.Expressions;

public class Program {
    public static void Main() {
        // Build an expression tree for: (x, y) => x + y
        var x = Expression.Parameter(typeof(int), "x");
        var y = Expression.Parameter(typeof(int), "y");
        var add = Expression.Add(x, y);
        var lambda = Expression.Lambda<Func<int, int, int>>(add, x, y);

        // Compile and execute
        var compiled = lambda.Compile();
        Console.WriteLine(compiled(3, 4)); // Output: 7

        // Build a conditional expression: x > 0 ? x : -x (absolute value)
        var param = Expression.Parameter(typeof(int), "x");
        var zero = Expression.Constant(0);
        var condition = Expression.GreaterThan(param, zero);
        var negate = Expression.Negate(param);
        var conditional = Expression.Condition(condition, param, negate);
        var absLambda = Expression.Lambda<Func<int, int>>(conditional, param);

        var abs = absLambda.Compile();
        Console.WriteLine(abs(-5)); // Output: 5
        Console.WriteLine(abs(3));  // Output: 3

        // Method call expression
        var str = Expression.Parameter(typeof(string), "str");
        var toUpper = Expression.Call(str, typeof(string).GetMethod("ToUpper", Type.EmptyTypes)!);
        var toUpperLambda = Expression.Lambda<Func<string, string>>(toUpper, str);

        var upper = toUpperLambda.Compile();
        Console.WriteLine(upper("hello")); // Output: HELLO
    }
}
```

### Dynamic Language Runtime (DLR)

The Dynamic Language Runtime (DLR) provides infrastructure for dynamic languages and the `dynamic` keyword in C#. This polyfill enables DLR functionality for .NET 2.0 and .NET 3.5.

```csharp
using System;
using System.Dynamic;
using System.Collections.Generic;

public class Program {
    public static void Main() {
        // ExpandoObject - dynamic property bag
        dynamic expando = new ExpandoObject();
        expando.Name = "John";
        expando.Age = 30;
        expando.Greet = (Func<string>)(() => $"Hello, I'm {expando.Name}!");

        Console.WriteLine(expando.Name);    // Output: John
        Console.WriteLine(expando.Age);     // Output: 30
        Console.WriteLine(expando.Greet()); // Output: Hello, I'm John!

        // Access as dictionary
        var dict = (IDictionary<string, object>)expando;
        dict["City"] = "New York";
        Console.WriteLine(expando.City);    // Output: New York

        // Enumerate properties
        foreach (var kvp in dict)
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
    }
}

// Custom DynamicObject implementation
public class DynamicDictionary : DynamicObject {
    private readonly Dictionary<string, object> _storage = new();

    public override bool TryGetMember(GetMemberBinder binder, out object result) {
        return _storage.TryGetValue(binder.Name, out result);
    }

    public override bool TrySetMember(SetMemberBinder binder, object value) {
        _storage[binder.Name] = value;
        return true;
    }

    public override IEnumerable<string> GetDynamicMemberNames() => _storage.Keys;
}
```

> [!NOTE]
> The DLR polyfill for .NET 2.0/3.5 provides the core dynamic infrastructure including `ExpandoObject`, `DynamicObject`, `CallSite<T>`, and all binder types. On .NET 4.0+, the BCL implementation is used automatically.

### Span Extensions

```csharp
using System;

public class Program {
    public static void Main() {
        // Create a Span from an array
        int[] numbers = { 1, 2, 3, 4, 5 };
        Span<int> span = numbers.AsSpan();
        
        // Slice operations
        Span<int> slice = span.Slice(1, 3); // { 2, 3, 4 }
        Console.WriteLine($"Slice length: {slice.Length}"); // Output: 3
        
        // Fill and Clear
        Span<int> buffer = stackalloc int[10];
        buffer.Fill(42);
        Console.WriteLine($"First element: {buffer[0]}"); // Output: 42
        
        // ReadOnlySpan from string
        ReadOnlySpan<char> text = "Hello World".AsSpan();
        ReadOnlySpan<char> world = text.Slice(6); // "World"
        Console.WriteLine(world.ToString()); // Output: World
        
        // Sequence comparison
        ReadOnlySpan<int> a = new[] { 1, 2, 3 };
        ReadOnlySpan<int> b = new[] { 1, 2, 3 };
        Console.WriteLine(a.SequenceEqual(b)); // Output: True
        
        // Index and LastIndex operations
        ReadOnlySpan<int> data = new[] { 1, 2, 3, 2, 1 };
        Console.WriteLine(data.IndexOf(2));     // Output: 1
        Console.WriteLine(data.LastIndexOf(2)); // Output: 3
    }
}
```

### Vector Extensions

```csharp
using System;
using System.Numerics;

public class Program {
    public static void Main() {
        // Vector2 operations
        Vector2 position = new Vector2(3.0f, 4.0f);
        Console.WriteLine($"Length: {position.Length()}"); // Output: 5
        
        Vector2 normalized = Vector2.Normalize(position);
        Console.WriteLine($"Normalized: {normalized}"); // Output: <0.6, 0.8>
        
        // Vector3 operations
        Vector3 v1 = new Vector3(1, 0, 0);
        Vector3 v2 = new Vector3(0, 1, 0);
        Vector3 cross = Vector3.Cross(v1, v2);
        Console.WriteLine($"Cross product: {cross}"); // Output: <0, 0, 1>
        
        // Vector4 transformations
        Vector4 point = new Vector4(1, 2, 3, 1);
        Matrix4x4 scale = Matrix4x4.CreateScale(2.0f);
        Vector4 transformed = Vector4.Transform(new Vector3(1, 2, 3), scale);
        Console.WriteLine($"Scaled: {transformed}");
        
        // Linear interpolation
        Vector3 start = Vector3.Zero;
        Vector3 end = new Vector3(10, 10, 10);
        Vector3 midpoint = Vector3.Lerp(start, end, 0.5f);
        Console.WriteLine($"Midpoint: {midpoint}"); // Output: <5, 5, 5>
        
        // Matrix operations
        Matrix4x4 rotation = Matrix4x4.CreateRotationZ(MathF.PI / 4); // 45 degrees
        Vector4 row = rotation.GetRow(0);
        Console.WriteLine($"First row: {row}");
    }
}
```

### Intrinsics Extensions

```csharp
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public class Program {
    public static unsafe void Main() {
        // Note: Hardware intrinsics provide SIMD operations.
        // When native support is unavailable, software fallbacks are used.
        
        // Vector128 creation and manipulation
        Vector128<float> vec1 = Vector128.Create(1.0f, 2.0f, 3.0f, 4.0f);
        Vector128<float> vec2 = Vector128.Create(5.0f, 6.0f, 7.0f, 8.0f);
        
        // Element access
        float first = Vector128.GetElement(vec1, 0);
        Console.WriteLine($"First element: {first}"); // Output: 1
        
        // SSE operations (with software fallback)
        // Software fallback always available
        if (Sse.IsSupported || true) {
            Vector128<float> sum = Sse.Add(vec1, vec2);
            float[] result = new float[4];
            fixed (float* ptr = result)
                Sse.Store(ptr, sum);
            
            Console.WriteLine($"Sum: [{result[0]}, {result[1]}, {result[2]}, {result[3]}]");
            // Output: Sum: [6, 8, 10, 12]
        }
        
        // SSE2 integer operations
        Vector128<int> intVec1 = Vector128.Create(10, 20, 30, 40);
        Vector128<int> intVec2 = Vector128.Create(1, 2, 3, 4);
        Vector128<int> intSum = Sse2.Add(intVec1, intVec2);
        
        // SSE41 advanced operations
        float[] data = { 1.5f, 2.7f, 3.2f, 4.9f };
        fixed (float* ptr = data) {
            Vector128<float> loaded = Sse.LoadVector128(ptr);
            Vector128<float> rounded = Sse41.Floor(loaded);
            // Result: { 1.0, 2.0, 3.0, 4.0 }
        }
        
        // Dot product calculation
        Vector128<float> a = Vector128.Create(1.0f, 2.0f, 3.0f, 4.0f);
        Vector128<float> b = Vector128.Create(2.0f, 3.0f, 4.0f, 5.0f);
        Vector128<float> dot = Sse41.DotProduct(a, b, 0xFF);
        // Result contains dot product in all elements: 40 (1*2 + 2*3 + 3*4 + 4*5)
    }
}
```

## Planned Features

The goal is to make Backports __compiler-complete__ for older targets with the same runtime functionality as modern .NET.

### Test Coverage

- Add comprehensive tests for all existing polyfills
- Add tests for Memory<T>, MemoryPool<T>, ReadOnlySequence<T>, Vector128/256/512<T>
- Ensure test parity across all target frameworks (net35-net9.0)

## Known Issues

- __DeflateStream and GZipStream with a CompressionLevel__ - The constructors .NET Framework 4.5 added cannot be polyfilled before it, as C# has no extension constructors; pass `CompressionMode.Compress`, or use `ZLibStream` where the zlib format will do
- __net2.0__ - Unit-tested using Hawkynt's custom nUnit-Runner.
- __netstandard2.0/2.1 test targets__ - These are API specifications, not runtimes. Tests compile but cannot execute directly; functionality is verified via compatible runtimes (netcoreapp3.1, net5.0+)
- __.NET SDK 10.0 test platform__ - VSTest 18.x has compatibility issues with older .NET Core runtimes when running from CLI; Visual Studio Test Explorer handles this better
- __TimeZoneInfo (net2.0)__ - Minimal stub implementation; most operations beyond `Utc` and `Local` throw `NotSupportedException`
- __ExceptionDispatchInfo (pre-net4.5)__ - Stack trace is not fully preserved on re-throw due to framework limitations
- __System.Text.Json polyfill__ - Subset of the full API; complex serialization scenarios may require the official NuGet package on supported frameworks
- __HttpContent.ReadAsStream__ - Only available on .NET Core targets (not .NET Framework) as it requires the built-in System.Net.Http

## Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository.
2. Create a new branch with a descriptive name.
3. Make your changes.
4. __Remember__: Everything *public* in here should polyfill existing Microsoft functionality and thus should be mentioned in the [Readme](https://github.com/Hawkynt/C--FrameworkExtensions/blob/main/Backports/Readme.md) with a link to its original documentation. Don't expose public members not part of Microsoft's API.
5. Submit a pull request.

## Alternatives

Yes, there are other polyfill libraries available for .NET. Some only fill specific gaps, while others aim to provide a more comprehensive set of backports. Some use different approaches, such as source generators or IL weaving - some are indeed very similar. Sadly some are no longer actively maintained or horribly outdated.

Here are a few notable ones:

- [Polyfill.NET](https://github.com/SimonCropp/Polyfill)
- [PolyShim](https://github.com/Tyrrrz/PolyShim)
- [Theraot.Core](https://github.com/theraot/Theraot)
- [Poly#](https://github.com/Sergio0694/PolySharp)

## Acknowledgments

We appreciate the contributions of the .NET community in making this package possible.

## 🚀 Quick start

Add the package, then use the members catalogued above — they are extension methods, so they appear on the framework types directly once the namespace is in scope.

## 📚 API reference

<!-- API:BEGIN generated by Hawkynt/RepositoryTemplate/package-readme — edit the XML docs in source, not here -->

Every public and protected member of all 19 types, generated from the built assembly and its XML documentation, is in [REFERENCE.md](https://github.com/Hawkynt/C--FrameworkExtensions/blob/main/Backports/REFERENCE.md).

<!-- API:END -->

## 🔌 Dependencies

None. The package deliberately carries no dependencies of its own.

## ⚠️ Limitations

- A polyfill supplies the **shape** of a newer API, not necessarily its performance characteristics or its every corner case.
- What the package contributes depends entirely on the target framework: on the newest targets most of it compiles away, because the real BCL already provides it.
- The API reference below documents a single target framework. On older targets the surface is considerably larger.

## ❤️ Support

If this project saves you time or money, consider supporting its development:

[![GitHub Sponsors](https://img.shields.io/badge/GitHub-Sponsor-EA4AAA?logo=githubsponsors)](https://github.com/sponsors/Hawkynt)
[![PayPal](https://img.shields.io/badge/PayPal-Donate-00457C?logo=paypal)](https://www.paypal.me/hawkynt)

## 📜 License

Licensed under LGPL-3.0-or-later — see the repository [LICENSE](https://github.com/Hawkynt/C--FrameworkExtensions/blob/main/LICENSE).
