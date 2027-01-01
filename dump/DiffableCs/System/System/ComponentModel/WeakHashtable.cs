namespace System.ComponentModel;

internal sealed class WeakHashtable : Hashtable
{
	private sealed class EqualityWeakReference : WeakReference
	{
		private int _hashCode; //Field offset: 0x20

		internal EqualityWeakReference(object o) { }

		public override bool Equals(object o) { }

		public override int GetHashCode() { }

	}

	private class WeakKeyComparer : IEqualityComparer
	{

		public WeakKeyComparer() { }

		private bool System.Collections.IEqualityComparer.Equals(object x, object y) { }

		private int System.Collections.IEqualityComparer.GetHashCode(object obj) { }

	}

	private static IEqualityComparer _comparer; //Field offset: 0x0
	private long _lastGlobalMem; //Field offset: 0x50
	private int _lastHashCount; //Field offset: 0x58

	private static WeakHashtable() { }

	internal WeakHashtable() { }

	public override void Clear() { }

	public override void Remove(object key) { }

	private void ScavengeKeys() { }

	public void SetWeak(object key, object value) { }

}
