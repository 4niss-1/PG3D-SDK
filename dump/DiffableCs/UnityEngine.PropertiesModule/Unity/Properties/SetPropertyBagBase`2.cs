namespace Unity.Properties;

public class SetPropertyBagBase`2 : ISetPropertyBag<TSet, TElement>, ICollectionPropertyBag<TSet, TElement>, IPropertyBag<TSet>, IPropertyBag, ICollectionPropertyBagAccept<TSet>, ISetPropertyBagAccept<TSet>, IKeyedProperties<TSet, object>
{
	[CompilerGenerated]
	private sealed class <GetPropertiesEnumerable>d__4 : IEnumerable<IProperty<TSet>>, IEnumerable, IEnumerator<IProperty<TSet>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private IProperty<TSet> <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private TSet container; //Field offset: 0x0
		public TSet <>3__container; //Field offset: 0x0
		public SetPropertyBagBase<TSet, TElement> <>4__this; //Field offset: 0x0
		private IEnumerator<TElement> <>s__1; //Field offset: 0x0
		private TElement <element>5__2; //Field offset: 0x0

		private IProperty<TSet> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<TSet>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 42
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 42
		}

		[DebuggerHidden]
		public <GetPropertiesEnumerable>d__4(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<IProperty<TSet>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TSet>>.GetEnumerator() { }

		[DebuggerHidden]
		private IProperty<TSet> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<TSet>>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private class SetElementProperty : ISetElementProperty
	{
		internal TElement m_Value; //Field offset: 0x0

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public override string Name
		{
			 get { } //Length: 230
		}

		public object ObjectKey
		{
			 get { } //Length: 169
		}

		public SetElementProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public object get_ObjectKey() { }

		public override TElement GetValue(ref TSet container) { }

		public override void SetValue(ref TSet container, TElement value) { }

	}

	private readonly SetElementProperty<TSet, TElement> m_Property; //Field offset: 0x0

	public SetPropertyBagBase`2() { }

	public override PropertyCollection<TSet> GetProperties() { }

	public override PropertyCollection<TSet> GetProperties(ref TSet container) { }

	[IteratorStateMachine(typeof(<GetPropertiesEnumerable>d__4))]
	private IEnumerable<IProperty<TSet>> GetPropertiesEnumerable(TSet container) { }

	public bool TryGetProperty(ref TSet container, object key, out IProperty<TSet> property) { }

	private void Unity.Properties.ICollectionPropertyBagAccept<TSet>.Accept(ICollectionPropertyBagVisitor visitor, ref TSet container) { }

	private void Unity.Properties.ISetPropertyBagAccept<TSet>.Accept(ISetPropertyBagVisitor visitor, ref TSet container) { }

}
