namespace ZeroFormatter.Formatters;

internal class LookupFormatter`3
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTypeResolver, TKey, TElement> <>9; //Field offset: 0x0
		public static Func<KeyTuple<TKey, TElement>, TKey> <>9__6_0; //Field offset: 0x0
		public static Func<KeyTuple<TKey, TElement>, TElement> <>9__6_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TKey <Deserialize>b__6_0(KeyTuple<TKey, TElement> x) { }

		internal TElement <Deserialize>b__6_1(KeyTuple<TKey, TElement> x) { }

	}

	private class DeserializeSequence : IEnumerable<KeyTuple<TKey, TElement>>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__7 : IEnumerator<KeyTuple<TKey, TElement>>, IDisposable, IEnumerator
		{
			private int <>1__state; //Field offset: 0x0
			private KeyTuple<TKey, TElement> <>2__current; //Field offset: 0x0
			public DeserializeSequence<TTypeResolver, TKey, TElement> <>4__this; //Field offset: 0x0
			private byte[] <bytes>5__1; //Field offset: 0x0
			private TKey <key>5__2; //Field offset: 0x0
			private int <j>5__3; //Field offset: 0x0
			private int <valuesLength>5__4; //Field offset: 0x0
			private int <i>5__5; //Field offset: 0x0

			private KeyTuple<TKey, TElement> System.Collections.Generic.IEnumerator<ZeroFormatter.KeyTuple<TKey,TElement>>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 172
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 173
			}

			[DebuggerHidden]
			public <GetEnumerator>d__7(int <>1__state) { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private KeyTuple<TKey, TElement> System.Collections.Generic.IEnumerator<ZeroFormatter.KeyTuple<TKey,TElement>>.get_Current() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		public int offset; //Field offset: 0x0
		private readonly byte[] refBytes; //Field offset: 0x0
		private readonly DirtyTracker tracker; //Field offset: 0x0
		private readonly int length; //Field offset: 0x0
		private readonly Formatter<TTypeResolver, TKey> keyFormatter; //Field offset: 0x0
		private readonly Formatter<TTypeResolver, TElement> valueFormatter; //Field offset: 0x0

		public DeserializeSequence(byte[] bytes, int offset, DirtyTracker tracker, int length, Formatter<TTypeResolver, TKey> keyFormatter, Formatter<TTypeResolver, TElement> valueFormatter) { }

		public IEnumerator<KeyTuple<TKey, TElement>> GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private readonly Formatter<TTypeResolver, TKey> keyFormatter; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, TElement> valueFormatter; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, IEnumerable<TElement>> valuesFormatter; //Field offset: 0x0

	public LookupFormatter`3() { }

	public override ILookup<TKey, TElement> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, ILookup<TKey, TElement> value) { }

}
