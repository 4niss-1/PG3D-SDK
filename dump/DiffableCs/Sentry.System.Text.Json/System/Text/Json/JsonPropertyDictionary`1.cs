namespace System.Text.Json;

[DefaultMember("Item")]
internal sealed class JsonPropertyDictionary`1
{
	[DefaultMember("Item")]
	private sealed class KeyCollection : IList<string>, ICollection<string>, IEnumerable<string>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__14 : IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private string <>2__current; //Field offset: 0x0
			public KeyCollection<T> <>4__this; //Field offset: 0x0
			private Enumerator<KeyValuePair<string, T>> <>7__wrap1; //Field offset: 0x0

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

		[CompilerGenerated]
		private sealed class <System-Collections-IEnumerable-GetEnumerator>d__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private object <>2__current; //Field offset: 0x0
			public KeyCollection<T> <>4__this; //Field offset: 0x0
			private Enumerator<KeyValuePair<string, T>> <>7__wrap1; //Field offset: 0x0

			private object System.Collections.Generic.IEnumerator<System.Object>.Current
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
			public <System-Collections-IEnumerable-GetEnumerator>d__9(int <>1__state) { }

			private void <>m__Finally1() { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		private readonly JsonPropertyDictionary<T> _parent; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 42
		}

		public bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public string Item
		{
			 get { } //Length: 68
			 set { } //Length: 27
		}

		public KeyCollection(JsonPropertyDictionary<T> jsonObject) { }

		public void Add(string propertyName) { }

		public void Clear() { }

		public bool Contains(string propertyName) { }

		public void CopyTo(string[] propertyNameArray, int index) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public string get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__14))]
		public IEnumerator<string> GetEnumerator() { }

		public int IndexOf(string item) { }

		public void Insert(int index, string item) { }

		public void RemoveAt(int index) { }

		public void set_Item(int index, string value) { }

		private bool System.Collections.Generic.ICollection<System.String>.Remove(string propertyName) { }

		[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__9))]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[DefaultMember("Item")]
	private sealed class ValueCollection : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__14 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private T <>2__current; //Field offset: 0x0
			public ValueCollection<T> <>4__this; //Field offset: 0x0
			private Enumerator<KeyValuePair<string, T>> <>7__wrap1; //Field offset: 0x0

			private T System.Collections.Generic.IEnumerator<T>.Current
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
			private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		[CompilerGenerated]
		private sealed class <System-Collections-IEnumerable-GetEnumerator>d__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private object <>2__current; //Field offset: 0x0
			public ValueCollection<T> <>4__this; //Field offset: 0x0
			private Enumerator<KeyValuePair<string, T>> <>7__wrap1; //Field offset: 0x0

			private object System.Collections.Generic.IEnumerator<System.Object>.Current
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
			public <System-Collections-IEnumerable-GetEnumerator>d__9(int <>1__state) { }

			private void <>m__Finally1() { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		private readonly JsonPropertyDictionary<T> _parent; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 42
		}

		public bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public T Item
		{
			 get { } //Length: 68
			 set { } //Length: 27
		}

		public ValueCollection(JsonPropertyDictionary<T> jsonObject) { }

		public void Add(T jsonNode) { }

		public void Clear() { }

		public bool Contains(T jsonNode) { }

		public void CopyTo(T[] nodeArray, int index) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public T get_Item(int index) { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__14))]
		public IEnumerator<T> GetEnumerator() { }

		public int IndexOf(T item) { }

		public void Insert(int index, T item) { }

		public void RemoveAt(int index) { }

		public void set_Item(int index, T value) { }

		private bool System.Collections.Generic.ICollection<T>.Remove(T node) { }

		[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__9))]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private Dictionary<string, T> _propertyDictionary; //Field offset: 0x0
	private readonly List<KeyValuePair<string, T>> _propertyList; //Field offset: 0x0
	private readonly StringComparer _stringComparer; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsReadOnly>k__BackingField; //Field offset: 0x0
	private KeyCollection<T> _keyCollection; //Field offset: 0x0
	private ValueCollection<T> _valueCollection; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 26
	}

	public bool IsReadOnly
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IList<string> Keys
	{
		 get { } //Length: 160
	}

	public List<KeyValuePair<string, T>> List
	{
		 get { } //Length: 5
	}

	public IList<T> Values
	{
		 get { } //Length: 23
	}

	public JsonPropertyDictionary`1(bool caseInsensitive) { }

	public JsonPropertyDictionary`1(bool caseInsensitive, int capacity) { }

	public void Add(KeyValuePair<string, T> property) { }

	public void Add(string propertyName, T value) { }

	private void AddValue(string propertyName, T value) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<string, T> item) { }

	public bool ContainsKey(string propertyName) { }

	private bool ContainsProperty(string propertyName) { }

	internal bool ContainsValue(T value) { }

	public void CopyTo(KeyValuePair<string, T>[] array, int index) { }

	private void CreateDictionaryIfThresholdMet() { }

	private int FindValueIndex(string propertyName) { }

	public int get_Count() { }

	[CompilerGenerated]
	public bool get_IsReadOnly() { }

	public IList<string> get_Keys() { }

	public List<KeyValuePair<string, T>> get_List() { }

	public IList<T> get_Values() { }

	public Enumerator<KeyValuePair<string, T>> GetEnumerator() { }

	public IList<string> GetKeyCollection() { }

	public IList<T> GetValueCollection() { }

	public T SetValue(string propertyName, T value, out bool valueAlreadyInDictionary) { }

	internal bool TryAddValue(string propertyName, T value) { }

	public bool TryGetValue(string propertyName, out T value) { }

	public bool TryRemoveProperty(string propertyName, out T existing) { }

}
