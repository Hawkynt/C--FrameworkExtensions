#region (c)2010-2042 Hawkynt

// This file is part of Hawkynt's .NET Framework extensions.
//
// Hawkynt's .NET Framework extensions are free software:
// you can redistribute and/or modify it under the terms
// given in the LICENSE file.
//
// Hawkynt's .NET Framework extensions is distributed in the hope that
// it will be useful, but WITHOUT ANY WARRANTY without even the implied
// warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See the LICENSE file for more details.
//
// You should have received a copy of the License along with Hawkynt's
// .NET Framework extensions. If not, see
// <https://github.com/Hawkynt/C--FrameworkExtensions/blob/master/LICENSE>.

#endregion

#if !SUPPORTS_WEAK_REFERENCE_GENERIC

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;

namespace System;

/// <summary>
/// Represents a typed weak reference, which references an object while still allowing that object to be reclaimed by garbage collection.
/// </summary>
/// <typeparam name="T">The type of the object referenced.</typeparam>
/// <example>
/// <code>
/// var reference = new WeakReference&lt;byte[]&gt;(buffer);
/// if (reference.TryGetTarget(out var alive))
///   Process(alive);
/// </code>
/// </example>
[Serializable]
public sealed class WeakReference<T> : ISerializable where T : class? {

  // Not a GCHandle of our own: the framework's class already guards its handle against finalization, after which
  // a resurrected instance has to report a missing target instead of reading a freed handle.
  private readonly WeakReference _reference;

  /// <summary>
  /// Initializes a new instance of the <see cref="WeakReference{T}"/> class that references the specified object.
  /// </summary>
  /// <param name="target">The object to reference, or <see langword="null"/>.</param>
  public WeakReference(T target) : this(target, false) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="WeakReference{T}"/> class that references the specified object and uses the specified resurrection tracking.
  /// </summary>
  /// <param name="target">The object to reference, or <see langword="null"/>.</param>
  /// <param name="trackResurrection"><see langword="true"/> to track the object after finalization; <see langword="false"/> to track the object only until finalization.</param>
  public WeakReference(T target, bool trackResurrection) => this._reference = new(target, trackResurrection);

  private WeakReference(SerializationInfo info, StreamingContext context) {
    ArgumentNullException.ThrowIfNull(info);

    this._reference = new(info.GetValue("TrackedObject", typeof(T)), info.GetBoolean("TrackResurrection"));
  }

  /// <summary>
  /// Populates a <see cref="SerializationInfo"/> object with all the data needed to serialize the current <see cref="WeakReference{T}"/> object.
  /// </summary>
  /// <param name="info">An object that holds all the data needed to serialize or deserialize the current <see cref="WeakReference{T}"/> object.</param>
  /// <param name="context">The location where serialized data is stored and retrieved.</param>
  /// <exception cref="ArgumentNullException"><paramref name="info"/> is <see langword="null"/>.</exception>
  public void GetObjectData(SerializationInfo info, StreamingContext context) {
    ArgumentNullException.ThrowIfNull(info);

    info.AddValue("TrackedObject", this._reference.Target, typeof(T));
    info.AddValue("TrackResurrection", this._reference.TrackResurrection);
  }

  /// <summary>
  /// Sets the target object that is referenced by this <see cref="WeakReference{T}"/> object.
  /// </summary>
  /// <param name="target">The new target object, or <see langword="null"/>.</param>
  public void SetTarget(T target) => this._reference.Target = target;

  /// <summary>
  /// Tries to retrieve the target object that is referenced by the current <see cref="WeakReference{T}"/> object.
  /// </summary>
  /// <param name="target">When this method returns, contains the target object, if it is available; otherwise, <see langword="null"/>.</param>
  /// <returns><see langword="true"/> if the target was retrieved; otherwise, <see langword="false"/>.</returns>
  public bool TryGetTarget([MaybeNullWhen(false), NotNullWhen(true)] out T target) {
    // Read once: the target may be collected between two reads.
    var result = (T?)this._reference.Target;
    target = result!;
    return result != null;
  }

}

#endif
