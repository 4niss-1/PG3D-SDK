namespace System.Xml.Schema;

[DefaultMember("Item")]
public class XmlSchemaObjectTable
{
	internal enum EnumeratorType
	{
		Keys = 0,
		Values = 1,
		DictionaryEntry = 2,
	}

	internal class ValuesCollection : ICollection, IEnumerable
	{
		private List<XmlSchemaObjectEntry> entries; //Field offset: 0x10
		private int size; //Field offset: 0x18

		public int Count
		{
			 get { } //Length: 4
		}

		public bool IsSynchronized
		{
			 get { } //Length: 73
		}

		public object SyncRoot
		{
			 get { } //Length: 73
		}

		internal ValuesCollection(List<XmlSchemaObjectEntry> entries, int size) { }

		public void CopyTo(Array array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsSynchronized() { }

		public object get_SyncRoot() { }

		public IEnumerator GetEnumerator() { }

	}

	internal struct XmlSchemaObjectEntry
	{
		internal XmlQualifiedName qname; //Field offset: 0x0
		internal XmlSchemaObject xso; //Field offset: 0x8

		public XmlSchemaObjectEntry(XmlQualifiedName name, XmlSchemaObject value) { }

	}

	internal class XSODictionaryEnumerator : XSOEnumerator, IDictionaryEnumerator, IEnumerator
	{

		public DictionaryEntry Entry
		{
			 get { } //Length: 399
		}

		public object Key
		{
			 get { } //Length: 372
		}

		public object Value
		{
			 get { } //Length: 372
		}

		internal XSODictionaryEnumerator(List<XmlSchemaObjectEntry> entries, int size, EnumeratorType enumType) { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

	}

	internal class XSOEnumerator : IEnumerator
	{
		private List<XmlSchemaObjectEntry> entries; //Field offset: 0x10
		private EnumeratorType enumType; //Field offset: 0x18
		protected int currentIndex; //Field offset: 0x1C
		protected int size; //Field offset: 0x20
		protected XmlQualifiedName currentKey; //Field offset: 0x28
		protected XmlSchemaObject currentValue; //Field offset: 0x30

		public object Current
		{
			 get { } //Length: 521
		}

		internal XSOEnumerator(List<XmlSchemaObjectEntry> entries, int size, EnumeratorType enumType) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private Dictionary<XmlQualifiedName, XmlSchemaObject> table; //Field offset: 0x10
	private List<XmlSchemaObjectEntry> entries; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 68
	}

	public XmlSchemaObject Item
	{
		 get { } //Length: 120
	}

	public ICollection Values
	{
		 get { } //Length: 153
	}

	internal XmlSchemaObjectTable() { }

	internal void Add(XmlQualifiedName name, XmlSchemaObject value) { }

	internal void Clear() { }

	public bool Contains(XmlQualifiedName name) { }

	private int FindIndexByValue(XmlSchemaObject xso) { }

	public int get_Count() { }

	public XmlSchemaObject get_Item(XmlQualifiedName name) { }

	public ICollection get_Values() { }

	public IDictionaryEnumerator GetEnumerator() { }

	internal void Insert(XmlQualifiedName name, XmlSchemaObject value) { }

	internal void Remove(XmlQualifiedName name) { }

	internal void Replace(XmlQualifiedName name, XmlSchemaObject value) { }

}
