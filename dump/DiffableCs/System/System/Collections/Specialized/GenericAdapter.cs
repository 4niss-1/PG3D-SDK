namespace System.Collections.Specialized;

[DefaultMember("Item")]
internal class GenericAdapter : IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__25 : IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, string> <>2__current; //Field offset: 0x18
		public GenericAdapter <>4__this; //Field offset: 0x28
		private IEnumerator <>7__wrap1; //Field offset: 0x30

		private KeyValuePair<string, string> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 69
		}

		[DebuggerHidden]
		public <GetEnumerator>d__25(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<string, string> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private class ICollectionToGenericCollectionAdapter : ICollection<string>, IEnumerable<string>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__14 : IEnumerator<string>, IDisposable, IEnumerator
		{
			private int <>1__state; //Field offset: 0x10
			private string <>2__current; //Field offset: 0x18
			public ICollectionToGenericCollectionAdapter <>4__this; //Field offset: 0x20
			private IEnumerator <>7__wrap1; //Field offset: 0x28

			private string System.Collections.Generic.IEnumerator<System.String>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 5
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 5
			}

			[DebuggerHidden]
			public <GetEnumerator>d__14(int <>1__state) { }

			private void <>m__Finally1() { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		private StringDictionary _internal; //Field offset: 0x10
		private KeyOrValue _keyOrValue; //Field offset: 0x18

		public int Count
		{
			 get { } //Length: 42
		}

		public bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public ICollectionToGenericCollectionAdapter(StringDictionary source, KeyOrValue keyOrValue) { }

		public void Add(string item) { }

		public void Clear() { }

		public bool Contains(string item) { }

		public void CopyTo(string[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__14))]
		public IEnumerator<string> GetEnumerator() { }

		private ICollection GetUnderlyingCollection() { }

		public bool Remove(string item) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public void ThrowNotSupportedException() { }

	}

	internal enum KeyOrValue
	{
		Key = 0,
		Value = 1,
	}

	private StringDictionary m_stringDictionary; //Field offset: 0x10
	private ICollectionToGenericCollectionAdapter _values; //Field offset: 0x18
	private ICollectionToGenericCollectionAdapter _keys; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 42
	}

	public string Item
	{
		 get { } //Length: 238
		 set { } //Length: 129
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 219
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.IsReadOnly
	{
		 get { } //Length: 3
	}

	public ICollection<string> Values
	{
		 get { } //Length: 219
	}

	internal GenericAdapter(StringDictionary stringDictionary) { }

	public void Add(string key, string value) { }

	public void Clear() { }

	public bool ContainsKey(string key) { }

	public int get_Count() { }

	public string get_Item(string key) { }

	public ICollection<string> get_Keys() { }

	public ICollection<string> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__25))]
	public IEnumerator<KeyValuePair<string, string>> GetEnumerator() { }

	public bool Remove(string key) { }

	public void set_Item(string key, string value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Add(KeyValuePair<string, string> item) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Contains(KeyValuePair<string, string> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.CopyTo(KeyValuePair<string, string>[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Remove(KeyValuePair<string, string> item) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(string key, out string value) { }

}
