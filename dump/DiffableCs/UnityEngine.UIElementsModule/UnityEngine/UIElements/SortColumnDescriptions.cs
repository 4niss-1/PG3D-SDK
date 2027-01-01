namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[UxmlObject]
public class SortColumnDescriptions : ICollection<SortColumnDescription>, IEnumerable<SortColumnDescription>, IEnumerable
{
	[Obsolete("UxmlObjectFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectFactory
	{

		public UxmlObjectFactory() { }

	}

	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectFactory`1
	{

		public UxmlObjectFactory`1() { }

	}

	[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	internal class UxmlObjectTraits`1
	{
		private readonly UxmlObjectListAttributeDescription<SortColumnDescription> m_SortColumnDescriptions; //Field offset: 0x0

		public UxmlObjectTraits`1() { }

		public override void Init(ref T obj, IUxmlAttributes bag, CreationContext cc) { }

	}

	[SerializeField]
	private readonly IList<SortColumnDescription> m_Descriptions; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action changed; //Field offset: 0x18

	internal event Action changed
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public int Count
	{
		 get { } //Length: 70
	}

	public bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public SortColumnDescriptions() { }

	public void Add(SortColumnDescription item) { }

	[CompilerGenerated]
	internal void add_changed(Action value) { }

	public void Clear() { }

	public bool Contains(SortColumnDescription item) { }

	public void CopyTo(SortColumnDescription[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public IEnumerator<SortColumnDescription> GetEnumerator() { }

	public void Insert(int index, SortColumnDescription desc) { }

	private void OnDescriptionChanged(SortColumnDescription desc) { }

	public bool Remove(SortColumnDescription desc) { }

	[CompilerGenerated]
	internal void remove_changed(Action value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
