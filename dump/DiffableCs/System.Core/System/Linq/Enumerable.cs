namespace System.Linq;

[Extension]
public static class Enumerable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0`1
	{
		public Func<TSource, bool> predicate1; //Field offset: 0x0
		public Func<TSource, bool> predicate2; //Field offset: 0x0

		public <>c__DisplayClass6_0`1() { }

		internal bool <CombinePredicates>b__0(TSource x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0`3
	{
		public Func<TMiddle, TResult> selector2; //Field offset: 0x0
		public Func<TSource, TMiddle> selector1; //Field offset: 0x0

		public <>c__DisplayClass7_0`3() { }

		internal TResult <CombineSelectors>b__0(TSource x) { }

	}

	[CompilerGenerated]
	private sealed class <AppendIterator>d__61`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private TSource element; //Field offset: 0x0
		public TSource <>3__element; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <AppendIterator>d__61`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <CastIterator>d__99`1 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable source; //Field offset: 0x0
		public IEnumerable <>3__source; //Field offset: 0x0
		private IEnumerator <>7__wrap1; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <CastIterator>d__99`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[DebuggerHidden]
		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ConcatIterator>d__59`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> first; //Field offset: 0x0
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		private IEnumerable<TSource> second; //Field offset: 0x0
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <ConcatIterator>d__59`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <DefaultIfEmptyIterator>d__95`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private TSource defaultValue; //Field offset: 0x0
		public TSource <>3__defaultValue; //Field offset: 0x0
		private IEnumerator<TSource> <e>5__2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 41
		}

		[DebuggerHidden]
		public <DefaultIfEmptyIterator>d__95`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <DistinctIterator>d__68`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Set<TSource> <set>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <DistinctIterator>d__68`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ExceptIterator>d__77`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		private IEnumerable<TSource> second; //Field offset: 0x0
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		private IEnumerable<TSource> first; //Field offset: 0x0
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		private Set<TSource> <set>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <ExceptIterator>d__77`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <IntersectIterator>d__74`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		private IEnumerable<TSource> second; //Field offset: 0x0
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		private IEnumerable<TSource> first; //Field offset: 0x0
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		private Set<TSource> <set>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 41
		}

		[DebuggerHidden]
		public <IntersectIterator>d__74`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <OfTypeIterator>d__97`1 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable source; //Field offset: 0x0
		public IEnumerable <>3__source; //Field offset: 0x0
		private IEnumerator <>7__wrap1; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 41
		}

		[DebuggerHidden]
		public <OfTypeIterator>d__97`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[DebuggerHidden]
		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <RangeIterator>d__115 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private int <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		private int start; //Field offset: 0x1C
		public int <>3__start; //Field offset: 0x20
		private int count; //Field offset: 0x24
		public int <>3__count; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x2C

		private int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 33
		}

		[DebuggerHidden]
		public <RangeIterator>d__115(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[DebuggerHidden]
		private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <RepeatIterator>d__117`1 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private TResult element; //Field offset: 0x0
		public TResult <>3__element; //Field offset: 0x0
		private int count; //Field offset: 0x0
		public int <>3__count; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 41
		}

		[DebuggerHidden]
		public <RepeatIterator>d__117`1(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[DebuggerHidden]
		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ReverseIterator>d__79`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Buffer<TSource> <buffer>5__2; //Field offset: 0x0
		private int <i>5__3; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <ReverseIterator>d__79`1(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SelectIterator>d__5`2 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Func<TSource, int, TResult> selector; //Field offset: 0x0
		public Func<TSource, int, TResult> <>3__selector; //Field offset: 0x0
		private int <index>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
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
		public <SelectIterator>d__5`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[DebuggerHidden]
		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SelectManyIterator>d__17`2 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Func<TSource, IEnumerable<TResult>> selector; //Field offset: 0x0
		public Func<TSource, IEnumerable<TResult>> <>3__selector; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0
		private IEnumerator<TResult> <>7__wrap2; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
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
		public <SelectManyIterator>d__17`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[DebuggerHidden]
		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SelectManyIterator>d__23`3 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Func<TSource, IEnumerable<TCollection>> collectionSelector; //Field offset: 0x0
		public Func<TSource, IEnumerable<TCollection>> <>3__collectionSelector; //Field offset: 0x0
		private Func<TSource, TCollection, TResult> resultSelector; //Field offset: 0x0
		public Func<TSource, TCollection, TResult> <>3__resultSelector; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0
		private TSource <element>5__3; //Field offset: 0x0
		private IEnumerator<TCollection> <>7__wrap3; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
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
		public <SelectManyIterator>d__23`3(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[DebuggerHidden]
		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SkipIterator>d__31`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private int count; //Field offset: 0x0
		public int <>3__count; //Field offset: 0x0
		private IEnumerator<TSource> <e>5__2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <SkipIterator>d__31`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SkipLastIterator>d__216`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private int count; //Field offset: 0x0
		public int <>3__count; //Field offset: 0x0
		private Queue<TSource> <queue>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <e>5__3; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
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
		public <SkipLastIterator>d__216`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SkipWhileIterator>d__33`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		public Func<TSource, bool> <>3__predicate; //Field offset: 0x0
		private bool <yielding>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 41
		}

		[DebuggerHidden]
		public <SkipWhileIterator>d__33`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <SkipWhileIterator>d__35`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Func<TSource, int, bool> predicate; //Field offset: 0x0
		public Func<TSource, int, bool> <>3__predicate; //Field offset: 0x0
		private int <index>5__2; //Field offset: 0x0
		private bool <yielding>5__3; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap3; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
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
		public <SkipWhileIterator>d__35`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <TakeIterator>d__25`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private int count; //Field offset: 0x0
		public int <>3__count; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <TakeIterator>d__25`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <UnionIterator>d__71`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		private IEnumerable<TSource> first; //Field offset: 0x0
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		private IEnumerable<TSource> second; //Field offset: 0x0
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		private Set<TSource> <set>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 43
		}

		[DebuggerHidden]
		public <UnionIterator>d__71`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <WhereIterator>d__2`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TSource> source; //Field offset: 0x0
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		private Func<TSource, int, bool> predicate; //Field offset: 0x0
		public Func<TSource, int, bool> <>3__predicate; //Field offset: 0x0
		private int <index>5__2; //Field offset: 0x0
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 42
		}

		[DebuggerHidden]
		public <WhereIterator>d__2`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[DebuggerHidden]
		private TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ZipIterator>d__65`3 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private TResult <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<TFirst> first; //Field offset: 0x0
		public IEnumerable<TFirst> <>3__first; //Field offset: 0x0
		private IEnumerable<TSecond> second; //Field offset: 0x0
		public IEnumerable<TSecond> <>3__second; //Field offset: 0x0
		private Func<TFirst, TSecond, TResult> resultSelector; //Field offset: 0x0
		public Func<TFirst, TSecond, TResult> <>3__resultSelector; //Field offset: 0x0
		private IEnumerator<TFirst> <e1>5__2; //Field offset: 0x0
		private IEnumerator<TSecond> <e2>5__3; //Field offset: 0x0

		private TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 42
		}

		[DebuggerHidden]
		public <ZipIterator>d__65`3(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[DebuggerHidden]
		private TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private abstract class Iterator`1 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		private int threadId; //Field offset: 0x0
		internal int state; //Field offset: 0x0
		internal TSource current; //Field offset: 0x0

		public TSource Current
		{
			 get { } //Length: 19
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 52
		}

		public Iterator`1() { }

		public abstract Iterator<TSource> Clone() { }

		public virtual void Dispose() { }

		public TSource get_Current() { }

		public IEnumerator<TSource> GetEnumerator() { }

		public abstract bool MoveNext() { }

		public abstract IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		public abstract IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }

	}

	private class WhereArrayIterator`1
	{
		private TSource[] source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private int index; //Field offset: 0x0

		public WhereArrayIterator`1(TSource[] source, Func<TSource, bool> predicate) { }

		public override Iterator<TSource> Clone() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }

	}

	private class WhereEnumerableIterator`1
	{
		private IEnumerable<TSource> source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private IEnumerator<TSource> enumerator; //Field offset: 0x0

		public WhereEnumerableIterator`1(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

		public override Iterator<TSource> Clone() { }

		public override void Dispose() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }

	}

	private class WhereListIterator`1
	{
		private List<TSource> source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private Enumerator<TSource> enumerator; //Field offset: 0x0

		public WhereListIterator`1(List<TSource> source, Func<TSource, bool> predicate) { }

		public override Iterator<TSource> Clone() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		public override IEnumerable<TSource> Where(Func<TSource, bool> predicate) { }

	}

	private class WhereSelectArrayIterator`2
	{
		private TSource[] source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private Func<TSource, TResult> selector; //Field offset: 0x0
		private int index; //Field offset: 0x0

		public WhereSelectArrayIterator`2(TSource[] source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }

		public override Iterator<TResult> Clone() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult2> Select(Func<TResult, TResult2> selector) { }

		public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }

	}

	private class WhereSelectEnumerableIterator`2
	{
		private IEnumerable<TSource> source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private Func<TSource, TResult> selector; //Field offset: 0x0
		private IEnumerator<TSource> enumerator; //Field offset: 0x0

		public WhereSelectEnumerableIterator`2(IEnumerable<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }

		public override Iterator<TResult> Clone() { }

		public override void Dispose() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult2> Select(Func<TResult, TResult2> selector) { }

		public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }

	}

	private class WhereSelectListIterator`2
	{
		private List<TSource> source; //Field offset: 0x0
		private Func<TSource, bool> predicate; //Field offset: 0x0
		private Func<TSource, TResult> selector; //Field offset: 0x0
		private Enumerator<TSource> enumerator; //Field offset: 0x0

		public WhereSelectListIterator`2(List<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector) { }

		public override Iterator<TResult> Clone() { }

		public override bool MoveNext() { }

		public override IEnumerable<TResult2> Select(Func<TResult, TResult2> selector) { }

		public override IEnumerable<TResult> Where(Func<TResult, bool> predicate) { }

	}


	[Extension]
	public static TSource Aggregate(IEnumerable<TSource> source, Func<TSource, TSource, TSource> func) { }

	[Extension]
	public static TAccumulate Aggregate(IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func) { }

	[Extension]
	public static bool All(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static bool Any(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static bool Any(IEnumerable<TSource> source) { }

	[Extension]
	public static IEnumerable<TSource> Append(IEnumerable<TSource> source, TSource element) { }

	[IteratorStateMachine(typeof(<AppendIterator>d__61`1))]
	private static IEnumerable<TSource> AppendIterator(IEnumerable<TSource> source, TSource element) { }

	[Extension]
	public static IEnumerable<TSource> AsEnumerable(IEnumerable<TSource> source) { }

	[Extension]
	public static decimal Average(IEnumerable<decimal> source) { }

	[Extension]
	public static IEnumerable<TResult> Cast(IEnumerable source) { }

	[IteratorStateMachine(typeof(<CastIterator>d__99`1))]
	private static IEnumerable<TResult> CastIterator(IEnumerable source) { }

	private static Func<TSource, bool> CombinePredicates(Func<TSource, bool> predicate1, Func<TSource, bool> predicate2) { }

	private static Func<TSource, TResult> CombineSelectors(Func<TSource, TMiddle> selector1, Func<TMiddle, TResult> selector2) { }

	[Extension]
	public static IEnumerable<TSource> Concat(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[IteratorStateMachine(typeof(<ConcatIterator>d__59`1))]
	private static IEnumerable<TSource> ConcatIterator(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Extension]
	public static bool Contains(IEnumerable<TSource> source, TSource value) { }

	[Extension]
	public static bool Contains(IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer) { }

	[Extension]
	public static int Count(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static int Count(IEnumerable<TSource> source) { }

	[Extension]
	public static IEnumerable<TSource> DefaultIfEmpty(IEnumerable<TSource> source, TSource defaultValue) { }

	[IteratorStateMachine(typeof(<DefaultIfEmptyIterator>d__95`1))]
	private static IEnumerable<TSource> DefaultIfEmptyIterator(IEnumerable<TSource> source, TSource defaultValue) { }

	[Extension]
	public static IEnumerable<TSource> Distinct(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) { }

	[Extension]
	public static IEnumerable<TSource> Distinct(IEnumerable<TSource> source) { }

	[IteratorStateMachine(typeof(<DistinctIterator>d__68`1))]
	private static IEnumerable<TSource> DistinctIterator(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) { }

	[Extension]
	public static TSource ElementAt(IEnumerable<TSource> source, int index) { }

	[Extension]
	public static TSource ElementAtOrDefault(IEnumerable<TSource> source, int index) { }

	public static IEnumerable<TResult> Empty() { }

	[Extension]
	public static IEnumerable<TSource> Except(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Extension]
	public static IEnumerable<TSource> Except(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[IteratorStateMachine(typeof(<ExceptIterator>d__77`1))]
	private static IEnumerable<TSource> ExceptIterator(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[Extension]
	public static TSource First(IEnumerable<TSource> source) { }

	[Extension]
	public static TSource First(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static TSource FirstOrDefault(IEnumerable<TSource> source) { }

	[Extension]
	public static TSource FirstOrDefault(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static IEnumerable<IGrouping<TKey, TElement>> GroupBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector) { }

	[Extension]
	public static IEnumerable<IGrouping<TKey, TSource>> GroupBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Extension]
	public static IEnumerable<TSource> Intersect(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Extension]
	public static IEnumerable<TSource> Intersect(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[IteratorStateMachine(typeof(<IntersectIterator>d__74`1))]
	private static IEnumerable<TSource> IntersectIterator(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[Extension]
	public static TSource Last(IEnumerable<TSource> source) { }

	[Extension]
	public static TSource Last(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static TSource LastOrDefault(IEnumerable<TSource> source) { }

	[Extension]
	public static TSource LastOrDefault(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static int Max(IEnumerable<int> source) { }

	[Extension]
	public static int Max(IEnumerable<TSource> source, Func<TSource, int> selector) { }

	[Extension]
	public static TResult Max(IEnumerable<TSource> source, Func<TSource, TResult> selector) { }

	[Extension]
	public static float Max(IEnumerable<TSource> source, Func<TSource, float> selector) { }

	[Extension]
	public static TSource Max(IEnumerable<TSource> source) { }

	[Extension]
	public static float Max(IEnumerable<float> source) { }

	[Extension]
	public static decimal Max(IEnumerable<decimal> source) { }

	[Extension]
	public static TResult Min(IEnumerable<TSource> source, Func<TSource, TResult> selector) { }

	[Extension]
	public static float Min(IEnumerable<TSource> source, Func<TSource, float> selector) { }

	[Extension]
	public static int Min(IEnumerable<int> source) { }

	[Extension]
	public static long Min(IEnumerable<long> source) { }

	[Extension]
	public static long Min(IEnumerable<TSource> source, Func<TSource, long> selector) { }

	[Extension]
	public static int Min(IEnumerable<TSource> source, Func<TSource, int> selector) { }

	[Extension]
	public static TSource Min(IEnumerable<TSource> source) { }

	[Extension]
	public static float Min(IEnumerable<float> source) { }

	[Extension]
	public static IEnumerable<TResult> OfType(IEnumerable source) { }

	[IteratorStateMachine(typeof(<OfTypeIterator>d__97`1))]
	private static IEnumerable<TResult> OfTypeIterator(IEnumerable source) { }

	[Extension]
	public static IOrderedEnumerable<TSource> OrderBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer) { }

	[Extension]
	public static IOrderedEnumerable<TSource> OrderBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Extension]
	public static IOrderedEnumerable<TSource> OrderByDescending(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Extension]
	public static IOrderedEnumerable<TSource> OrderByDescending(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer) { }

	public static IEnumerable<int> Range(int start, int count) { }

	[IteratorStateMachine(typeof(<RangeIterator>d__115))]
	private static IEnumerable<int> RangeIterator(int start, int count) { }

	public static IEnumerable<TResult> Repeat(TResult element, int count) { }

	[IteratorStateMachine(typeof(<RepeatIterator>d__117`1))]
	private static IEnumerable<TResult> RepeatIterator(TResult element, int count) { }

	[Extension]
	public static IEnumerable<TSource> Reverse(IEnumerable<TSource> source) { }

	[IteratorStateMachine(typeof(<ReverseIterator>d__79`1))]
	private static IEnumerable<TSource> ReverseIterator(IEnumerable<TSource> source) { }

	[Extension]
	public static IEnumerable<TResult> Select(IEnumerable<TSource> source, Func<TSource, TResult> selector) { }

	[Extension]
	public static IEnumerable<TResult> Select(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) { }

	[IteratorStateMachine(typeof(<SelectIterator>d__5`2))]
	private static IEnumerable<TResult> SelectIterator(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) { }

	[Extension]
	public static IEnumerable<TResult> SelectMany(IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) { }

	[Extension]
	public static IEnumerable<TResult> SelectMany(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) { }

	[IteratorStateMachine(typeof(<SelectManyIterator>d__23`3))]
	private static IEnumerable<TResult> SelectManyIterator(IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) { }

	[IteratorStateMachine(typeof(<SelectManyIterator>d__17`2))]
	private static IEnumerable<TResult> SelectManyIterator(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) { }

	[Extension]
	public static bool SequenceEqual(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[Extension]
	public static bool SequenceEqual(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Extension]
	public static TSource Single(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static TSource Single(IEnumerable<TSource> source) { }

	[Extension]
	public static TSource SingleOrDefault(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static TSource SingleOrDefault(IEnumerable<TSource> source) { }

	[Extension]
	public static IEnumerable<TSource> Skip(IEnumerable<TSource> source, int count) { }

	[IteratorStateMachine(typeof(<SkipIterator>d__31`1))]
	private static IEnumerable<TSource> SkipIterator(IEnumerable<TSource> source, int count) { }

	[Extension]
	public static IEnumerable<TSource> SkipLast(IEnumerable<TSource> source, int count) { }

	[IteratorStateMachine(typeof(<SkipLastIterator>d__216`1))]
	private static IEnumerable<TSource> SkipLastIterator(IEnumerable<TSource> source, int count) { }

	[Extension]
	public static IEnumerable<TSource> SkipWhile(IEnumerable<TSource> source, Func<TSource, int, bool> predicate) { }

	[Extension]
	public static IEnumerable<TSource> SkipWhile(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[IteratorStateMachine(typeof(<SkipWhileIterator>d__35`1))]
	private static IEnumerable<TSource> SkipWhileIterator(IEnumerable<TSource> source, Func<TSource, int, bool> predicate) { }

	[IteratorStateMachine(typeof(<SkipWhileIterator>d__33`1))]
	private static IEnumerable<TSource> SkipWhileIterator(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[Extension]
	public static float Sum(IEnumerable<TSource> source, Func<TSource, float> selector) { }

	[Extension]
	public static int Sum(IEnumerable<TSource> source, Func<TSource, int> selector) { }

	[Extension]
	public static decimal Sum(IEnumerable<TSource> source, Func<TSource, decimal> selector) { }

	[Extension]
	public static float Sum(IEnumerable<float> source) { }

	[Extension]
	public static int Sum(IEnumerable<int> source) { }

	[Extension]
	public static decimal Sum(IEnumerable<decimal> source) { }

	[Extension]
	public static IEnumerable<TSource> Take(IEnumerable<TSource> source, int count) { }

	[IteratorStateMachine(typeof(<TakeIterator>d__25`1))]
	private static IEnumerable<TSource> TakeIterator(IEnumerable<TSource> source, int count) { }

	[Extension]
	public static IOrderedEnumerable<TSource> ThenBy(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Extension]
	public static IOrderedEnumerable<TSource> ThenBy(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer) { }

	[Extension]
	public static IOrderedEnumerable<TSource> ThenByDescending(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Extension]
	public static TSource[] ToArray(IEnumerable<TSource> source) { }

	[Extension]
	public static Dictionary<TKey, TElement> ToDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector) { }

	[Extension]
	public static Dictionary<TKey, TElement> ToDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	[Extension]
	public static List<TSource> ToList(IEnumerable<TSource> source) { }

	[Extension]
	public static ILookup<TKey, TSource> ToLookup(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Extension]
	public static ILookup<TKey, TElement> ToLookup(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	[Extension]
	public static IEnumerable<TSource> Union(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[IteratorStateMachine(typeof(<UnionIterator>d__71`1))]
	private static IEnumerable<TSource> UnionIterator(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[Extension]
	public static IEnumerable<TSource> Where(IEnumerable<TSource> source, Func<TSource, int, bool> predicate) { }

	[Extension]
	public static IEnumerable<TSource> Where(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }

	[IteratorStateMachine(typeof(<WhereIterator>d__2`1))]
	private static IEnumerable<TSource> WhereIterator(IEnumerable<TSource> source, Func<TSource, int, bool> predicate) { }

	[Extension]
	public static IEnumerable<TResult> Zip(IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector) { }

	[IteratorStateMachine(typeof(<ZipIterator>d__65`3))]
	private static IEnumerable<TResult> ZipIterator(IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector) { }

}
