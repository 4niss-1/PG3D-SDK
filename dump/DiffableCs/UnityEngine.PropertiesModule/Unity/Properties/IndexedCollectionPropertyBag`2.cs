namespace Unity.Properties;

public class IndexedCollectionPropertyBag`2 : IListPropertyBag<TList, TElement>, ICollectionPropertyBag<TList, TElement>, IPropertyBag<TList>, IPropertyBag, ICollectionPropertyBagAccept<TList>, IListPropertyBagAccept<TList>, IListPropertyAccept<TList>, IIndexedProperties<TList>, IConstructorWithCount<TList>, IConstructor, IIndexedCollectionPropertyBagEnumerator<TList>
{
	private class ListElementProperty : IListElementProperty
	{
		internal int m_Index; //Field offset: 0x0
		internal bool m_IsReadOnly; //Field offset: 0x0

		public int Index
		{
			 get { } //Length: 4
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 5
		}

		public override string Name
		{
			 get { } //Length: 33
		}

		public ListElementProperty() { }

		public int get_Index() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public override TElement GetValue(ref TList container) { }

		public override void SetValue(ref TList container, TElement value) { }

	}

	private readonly ListElementProperty<TList, TElement> m_Property; //Field offset: 0x0

	public IndexedCollectionPropertyBag`2() { }

	public override PropertyCollection<TList> GetProperties() { }

	public override PropertyCollection<TList> GetProperties(ref TList container) { }

	protected virtual TList InstantiateWithCount(int count) { }

	public bool TryGetProperty(ref TList container, int index, out IProperty<TList> property) { }

	private void Unity.Properties.ICollectionPropertyBagAccept<TList>.Accept(ICollectionPropertyBagVisitor visitor, ref TList container) { }

	private TList Unity.Properties.IConstructorWithCount<TList>.InstantiateWithCount(int count) { }

	private int Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetCount(ref TList container) { }

	private IProperty<TList> Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetSharedProperty() { }

	private IndexedCollectionSharedPropertyState Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetSharedPropertyState() { }

	private void Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.SetSharedPropertyState(IndexedCollectionSharedPropertyState state) { }

	private void Unity.Properties.IListPropertyAccept<TList>.Accept(IListPropertyVisitor visitor, Property<TContainer, TList> property, ref TContainer container, ref TList list) { }

	private void Unity.Properties.IListPropertyBagAccept<TList>.Accept(IListPropertyBagVisitor visitor, ref TList list) { }

}
