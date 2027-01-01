namespace MoonSharp.Interpreter.DataStructs;

[DefaultMember("Item")]
internal class Slice`1 : IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__15 : IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public Slice<T> <>4__this; //Field offset: 0x0
		private int <i>5__1; //Field offset: 0x0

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
		public <GetEnumerator>d__15(int <>1__state) { }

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
	private sealed class <System-Collections-IEnumerable-GetEnumerator>d__16 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public Slice<T> <>4__this; //Field offset: 0x0
		private int <i>5__1; //Field offset: 0x0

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
		public <System-Collections-IEnumerable-GetEnumerator>d__16(int <>1__state) { }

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

	private IList<T> m_SourceList; //Field offset: 0x0
	private int m_From; //Field offset: 0x0
	private int m_Length; //Field offset: 0x0
	private bool m_Reversed; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public int From
	{
		 get { } //Length: 4
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public T Item
	{
		 get { } //Length: 116
		 set { } //Length: 236
	}

	public bool Reversed
	{
		 get { } //Length: 5
	}

	public Slice`1(IList<T> list, int from, int length, bool reversed) { }

	public void Add(T item) { }

	private int CalcRealIndex(int index) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	public int get_From() { }

	public bool get_IsReadOnly() { }

	public T get_Item(int index) { }

	public bool get_Reversed() { }

	public IEnumerator<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public bool Remove(T item) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, T value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	public List<T> ToList() { }

}
