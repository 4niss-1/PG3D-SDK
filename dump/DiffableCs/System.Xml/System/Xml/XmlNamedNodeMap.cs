namespace System.Xml;

public class XmlNamedNodeMap : IEnumerable
{
	[DefaultMember("Item")]
	internal struct SmallXmlNodeList
	{
		private class SingleObjectEnumerator : IEnumerator
		{
			private object loneValue; //Field offset: 0x10
			private int position; //Field offset: 0x18

			public object Current
			{
				 get { } //Length: 85
			}

			public SingleObjectEnumerator(object value) { }

			public object get_Current() { }

			public bool MoveNext() { }

			public void Reset() { }

		}

		private object field; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 131
		}

		public object Item
		{
			 get { } //Length: 288
		}

		public void Add(object value) { }

		public int get_Count() { }

		public object get_Item(int index) { }

		public IEnumerator GetEnumerator() { }

		public void Insert(int index, object value) { }

		public void RemoveAt(int index) { }

	}

	internal XmlNode parent; //Field offset: 0x10
	internal SmallXmlNodeList nodes; //Field offset: 0x18

	public virtual int Count
	{
		 get { } //Length: 11
	}

	internal XmlNamedNodeMap(XmlNode parent) { }

	internal virtual XmlNode AddNode(XmlNode node) { }

	internal virtual XmlNode AddNodeForLoad(XmlNode node, XmlDocument doc) { }

	internal int FindNodeOffset(string name) { }

	internal int FindNodeOffset(string localName, string namespaceURI) { }

	public virtual int get_Count() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual XmlNode GetNamedItem(string name) { }

	internal virtual XmlNode InsertNodeAt(int i, XmlNode node) { }

	internal virtual XmlNode RemoveNodeAt(int i) { }

	internal XmlNode ReplaceNodeAt(int i, XmlNode node) { }

	public virtual XmlNode SetNamedItem(XmlNode node) { }

}
