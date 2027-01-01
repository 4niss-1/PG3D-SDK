namespace System.Xml.Linq;

internal sealed class XHashtable`1
{
	public delegate ExtractKeyDelegate
	{

		public ExtractKeyDelegate(object object, nint method) { }

		public virtual string Invoke(TValue value) { }

	}

	private sealed class XHashtableState
	{
		private struct Entry
		{
			public TValue Value; //Field offset: 0x0
			public int HashCode; //Field offset: 0x0
			public int Next; //Field offset: 0x0

		}

		private int[] _buckets; //Field offset: 0x0
		private Entry<TValue>[] _entries; //Field offset: 0x0
		private int _numEntries; //Field offset: 0x0
		private ExtractKeyDelegate<TValue> _extractKey; //Field offset: 0x0

		public XHashtableState(ExtractKeyDelegate<TValue> extractKey, int capacity) { }

		private static int ComputeHashCode(string key, int index, int count) { }

		private bool FindEntry(int hashCode, string key, int index, int count, ref int entryIndex) { }

		public XHashtableState<TValue> Resize() { }

		public bool TryAdd(TValue value, out TValue newValue) { }

		public bool TryGetValue(string key, int index, int count, out TValue value) { }

	}

	private XHashtableState<TValue> _state; //Field offset: 0x0

	public XHashtable`1(ExtractKeyDelegate<TValue> extractKey, int capacity) { }

	public TValue Add(TValue value) { }

	public bool TryGetValue(string key, int index, int count, out TValue value) { }

}
