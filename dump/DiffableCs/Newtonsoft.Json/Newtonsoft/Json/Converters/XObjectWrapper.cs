namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
internal class XObjectWrapper : IXmlNode
{
	private readonly XObject _xmlObject; //Field offset: 0x10

	[Nullable(1)]
	public virtual List<IXmlNode> Attributes
	{
		[NullableContext(1)]
		 get { } //Length: 78
	}

	[Nullable(1)]
	public virtual List<IXmlNode> ChildNodes
	{
		[NullableContext(1)]
		 get { } //Length: 78
	}

	public virtual string LocalName
	{
		 get { } //Length: 3
	}

	public virtual string NamespaceUri
	{
		 get { } //Length: 3
	}

	public virtual XmlNodeType NodeType
	{
		 get { } //Length: 32
	}

	public virtual IXmlNode ParentNode
	{
		 get { } //Length: 3
	}

	public virtual string Value
	{
		 get { } //Length: 3
		 set { } //Length: 62
	}

	public object WrappedNode
	{
		 get { } //Length: 5
	}

	public XObjectWrapper(XObject xmlObject) { }

	[NullableContext(1)]
	public virtual IXmlNode AppendChild(IXmlNode newChild) { }

	[NullableContext(1)]
	public virtual List<IXmlNode> get_Attributes() { }

	[NullableContext(1)]
	public virtual List<IXmlNode> get_ChildNodes() { }

	public virtual string get_LocalName() { }

	public virtual string get_NamespaceUri() { }

	public virtual XmlNodeType get_NodeType() { }

	public virtual IXmlNode get_ParentNode() { }

	public virtual string get_Value() { }

	public object get_WrappedNode() { }

	public virtual void set_Value(string value) { }

}
