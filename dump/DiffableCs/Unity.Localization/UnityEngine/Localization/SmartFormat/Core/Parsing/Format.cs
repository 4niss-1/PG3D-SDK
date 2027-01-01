namespace UnityEngine.Localization.SmartFormat.Core.Parsing;

public class Format : FormatItem
{
	[DefaultMember("Item")]
	internal class SplitList : IList<Format>, ICollection<Format>, IEnumerable<Format>, IEnumerable
	{
		private Format m_Format; //Field offset: 0x10
		private List<int> m_Splits; //Field offset: 0x18
		private List<Format> m_FormatCache; //Field offset: 0x20

		public int Count
		{
			 get { } //Length: 62
		}

		public bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public Format Item
		{
			 get { } //Length: 569
			 set { } //Length: 62
		}

		public SplitList() { }

		public void Add(Format item) { }

		public void Clear() { }

		public bool Contains(Format item) { }

		public void CopyTo(Format[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public Format get_Item(int index) { }

		public IEnumerator<Format> GetEnumerator() { }

		public int IndexOf(Format item) { }

		public void Init(Format format, List<int> splits) { }

		public void Insert(int index, Format item) { }

		public bool Remove(Format item) { }

		public void RemoveAt(int index) { }

		public void set_Item(int index, Format value) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public Placeholder parent; //Field offset: 0x40
	[CompilerGenerated]
	private readonly List<FormatItem> <Items>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <HasNested>k__BackingField; //Field offset: 0x50
	private List<SplitList> m_Splits; //Field offset: 0x58
	private char splitCacheChar; //Field offset: 0x60
	private IList<Format> splitCache; //Field offset: 0x68

	public bool HasNested
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public List<FormatItem> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Format() { }

	private List<int> FindAll(char search) { }

	private List<int> FindAll(char search, int maxCount) { }

	[CompilerGenerated]
	public bool get_HasNested() { }

	[CompilerGenerated]
	public List<FormatItem> get_Items() { }

	public string GetLiteralText() { }

	public int IndexOf(char search) { }

	public int IndexOf(char search, int startIndex) { }

	public void ReleaseToPool() { }

	[CompilerGenerated]
	public void set_HasNested(bool value) { }

	public IList<Format> Split(char search) { }

	public IList<Format> Split(char search, int maxCount) { }

	public Format Substring(int startIndex) { }

	public Format Substring(int startIndex, int length) { }

	public override string ToString() { }

}
