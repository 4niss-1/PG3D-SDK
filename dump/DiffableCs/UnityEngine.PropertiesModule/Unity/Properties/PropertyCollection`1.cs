namespace Unity.Properties;

[IsReadOnly]
public struct PropertyCollection`1 : IEnumerable<IProperty<TContainer>>, IEnumerable
{
	public struct Enumerator : IEnumerator<IProperty<TContainer>>, IEnumerator, IDisposable
	{
		private readonly EnumeratorType<TContainer> m_Type; //Field offset: 0x0
		private IEnumerator<IProperty<TContainer>> m_Enumerator; //Field offset: 0x0
		private Enumerator<IProperty<TContainer>> m_Properties; //Field offset: 0x0
		private IndexedCollectionPropertyBagEnumerator<TContainer> m_IndexedCollectionPropertyBag; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private IProperty<TContainer> <Current>k__BackingField; //Field offset: 0x0

		public IProperty<TContainer> Current
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 37
		}

		internal Enumerator(IEnumerator<IProperty<TContainer>> enumerator) { }

		internal Enumerator(Enumerator<IProperty<TContainer>> properties) { }

		internal Enumerator(IndexedCollectionPropertyBagEnumerator<TContainer> enumerator) { }

		public void Dispose() { }

		[CompilerGenerated]
		[IsReadOnly]
		public IProperty<TContainer> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		[CompilerGenerated]
		private void set_Current(IProperty<TContainer> value) { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private enum EnumeratorType
	{
		Empty = 0,
		Enumerable = 1,
		List = 2,
		IndexedCollectionPropertyBag = 3,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static readonly PropertyCollection<TContainer> <Empty>k__BackingField; //Field offset: 0x0
	private readonly EnumeratorType<TContainer> m_Type; //Field offset: 0x0
	private readonly IEnumerable<IProperty<TContainer>> m_Enumerable; //Field offset: 0x0
	private readonly List<IProperty<TContainer>> m_Properties; //Field offset: 0x0
	private readonly IndexedCollectionPropertyBagEnumerable<TContainer> m_IndexedCollectionPropertyBag; //Field offset: 0x0

	public static PropertyCollection<TContainer> Empty
	{
		[CompilerGenerated]
		 get { } //Length: 176
	}

	private static PropertyCollection`1() { }

	public PropertyCollection`1(IEnumerable<IProperty<TContainer>> enumerable) { }

	public PropertyCollection`1(List<IProperty<TContainer>> properties) { }

	internal PropertyCollection`1(IndexedCollectionPropertyBagEnumerable<TContainer> enumerable) { }

	[CompilerGenerated]
	public static PropertyCollection<TContainer> get_Empty() { }

	public Enumerator<TContainer> GetEnumerator() { }

	private IEnumerator<IProperty<TContainer>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TContainer>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
