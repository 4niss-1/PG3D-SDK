namespace System.Linq.Expressions;

[DefaultMember("Item")]
internal class BlockExpressionList : IList<Expression>, ICollection<Expression>, IEnumerable<Expression>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__18 : IEnumerator<Expression>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Expression <>2__current; //Field offset: 0x18
		public BlockExpressionList <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

		private Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.Current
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
		public <GetEnumerator>d__18(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private Expression System.Collections.Generic.IEnumerator<System.Linq.Expressions.Expression>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private readonly BlockExpression _block; //Field offset: 0x10
	private readonly Expression _arg0; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 42
	}

	[ExcludeFromCodeCoverage]
	public bool IsReadOnly
	{
		 get { } //Length: 39
	}

	public Expression Item
	{
		 get { } //Length: 55
		[ExcludeFromCodeCoverage]
		 set { } //Length: 39
	}

	internal BlockExpressionList(BlockExpression provider, Expression arg0) { }

	[ExcludeFromCodeCoverage]
	public void Add(Expression item) { }

	[ExcludeFromCodeCoverage]
	public void Clear() { }

	public bool Contains(Expression item) { }

	public void CopyTo(Expression[] array, int index) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public Expression get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__18))]
	public IEnumerator<Expression> GetEnumerator() { }

	public int IndexOf(Expression item) { }

	[ExcludeFromCodeCoverage]
	public void Insert(int index, Expression item) { }

	[ExcludeFromCodeCoverage]
	public bool Remove(Expression item) { }

	[ExcludeFromCodeCoverage]
	public void RemoveAt(int index) { }

	[ExcludeFromCodeCoverage]
	public void set_Item(int index, Expression value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
