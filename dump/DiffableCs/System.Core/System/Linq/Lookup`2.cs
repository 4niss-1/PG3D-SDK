namespace System.Linq;

[DefaultMember("Item")]
public class Lookup`2 : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable, ILookup<TKey, TElement>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__12 : IEnumerator<IGrouping<TKey, TElement>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private IGrouping<TKey, TElement> <>2__current; //Field offset: 0x0
		public Lookup<TKey, TElement> <>4__this; //Field offset: 0x0
		private Grouping<TKey, TElement> <g>5__2; //Field offset: 0x0

		private IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.Current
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
		public <GetEnumerator>d__12(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal class Grouping : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable, IList<TElement>, ICollection<TElement>
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__7 : IEnumerator<TElement>, IDisposable, IEnumerator
		{
			private int <>1__state; //Field offset: 0x0
			private TElement <>2__current; //Field offset: 0x0
			public Grouping<TKey, TElement> <>4__this; //Field offset: 0x0
			private int <i>5__2; //Field offset: 0x0

			private TElement System.Collections.Generic.IEnumerator<TElement>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 29
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 63
			}

			[DebuggerHidden]
			public <GetEnumerator>d__7(int <>1__state) { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private TElement System.Collections.Generic.IEnumerator<TElement>.get_Current() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		internal TKey key; //Field offset: 0x0
		internal int hashCode; //Field offset: 0x0
		internal TElement[] elements; //Field offset: 0x0
		internal int count; //Field offset: 0x0
		internal Grouping<TKey, TElement> hashNext; //Field offset: 0x0
		internal Grouping<TKey, TElement> next; //Field offset: 0x0

		public TKey Key
		{
			 get { } //Length: 11
		}

		private int System.Collections.Generic.ICollection<TElement>.Count
		{
			 get { } //Length: 4
		}

		private bool System.Collections.Generic.ICollection<TElement>.IsReadOnly
		{
			 get { } //Length: 3
		}

		private TElement System.Collections.Generic.IList<TElement>.Item
		{
			 get { } //Length: 130
			 set { } //Length: 27
		}

		public Grouping() { }

		internal void Add(TElement element) { }

		public TKey get_Key() { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__7))]
		public IEnumerator<TElement> GetEnumerator() { }

		private void System.Collections.Generic.ICollection<TElement>.Add(TElement item) { }

		private void System.Collections.Generic.ICollection<TElement>.Clear() { }

		private bool System.Collections.Generic.ICollection<TElement>.Contains(TElement item) { }

		private void System.Collections.Generic.ICollection<TElement>.CopyTo(TElement[] array, int arrayIndex) { }

		private int System.Collections.Generic.ICollection<TElement>.get_Count() { }

		private bool System.Collections.Generic.ICollection<TElement>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item) { }

		private TElement System.Collections.Generic.IList<TElement>.get_Item(int index) { }

		private int System.Collections.Generic.IList<TElement>.IndexOf(TElement item) { }

		private void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item) { }

		private void System.Collections.Generic.IList<TElement>.RemoveAt(int index) { }

		private void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private IEqualityComparer<TKey> comparer; //Field offset: 0x0
	private Grouping<TKey, TElement>[] groupings; //Field offset: 0x0
	private Grouping<TKey, TElement> lastGrouping; //Field offset: 0x0
	private int count; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public IEnumerable<TElement> Item
	{
		 get { } //Length: 147
	}

	private Lookup`2(IEqualityComparer<TKey> comparer) { }

	public bool Contains(TKey key) { }

	internal static Lookup<TKey, TElement> Create(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	public int get_Count() { }

	public IEnumerable<TElement> get_Item(TKey key) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__12))]
	public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() { }

	internal Grouping<TKey, TElement> GetGrouping(TKey key, bool create) { }

	internal int InternalGetHashCode(TKey key) { }

	private void Resize() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
