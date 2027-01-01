namespace System.Xml.Schema;

internal sealed class SchemaAttDef : SchemaDeclBase, IDtdDefaultAttributeInfo, IDtdAttributeInfo
{
	internal enum Reserve
	{
		None = 0,
		XmlSpace = 1,
		XmlLang = 2,
	}

	public static readonly SchemaAttDef Empty; //Field offset: 0x0
	private string defExpanded; //Field offset: 0x60
	private int lineNum; //Field offset: 0x68
	private int linePos; //Field offset: 0x6C
	private int valueLineNum; //Field offset: 0x70
	private int valueLinePos; //Field offset: 0x74
	private Reserve reserved; //Field offset: 0x78
	private bool defaultValueChecked; //Field offset: 0x7C
	private XmlSchemaAttribute schemaAttribute; //Field offset: 0x80

	internal bool DefaultValueChecked
	{
		 get { } //Length: 5
	}

	internal string DefaultValueExpanded
	{
		 get { } //Length: 30
		 set { } //Length: 13
	}

	internal int LineNumber
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal int LinePosition
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal Reserve Reserved
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal XmlSchemaAttribute SchemaAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private bool System.Xml.IDtdAttributeInfo.IsDeclaredInExternal
	{
		 get { } //Length: 5
	}

	private bool System.Xml.IDtdAttributeInfo.IsNonCDataType
	{
		 get { } //Length: 47
	}

	private bool System.Xml.IDtdAttributeInfo.IsXmlAttribute
	{
		 get { } //Length: 8
	}

	private int System.Xml.IDtdAttributeInfo.LineNumber
	{
		 get { } //Length: 4
	}

	private int System.Xml.IDtdAttributeInfo.LinePosition
	{
		 get { } //Length: 4
	}

	private string System.Xml.IDtdAttributeInfo.LocalName
	{
		 get { } //Length: 27
	}

	private string System.Xml.IDtdAttributeInfo.Prefix
	{
		 get { } //Length: 7
	}

	private string System.Xml.IDtdDefaultAttributeInfo.DefaultValueExpanded
	{
		 get { } //Length: 30
	}

	private object System.Xml.IDtdDefaultAttributeInfo.DefaultValueTyped
	{
		 get { } //Length: 5
	}

	private int System.Xml.IDtdDefaultAttributeInfo.ValueLineNumber
	{
		 get { } //Length: 4
	}

	private int System.Xml.IDtdDefaultAttributeInfo.ValueLinePosition
	{
		 get { } //Length: 4
	}

	internal XmlTokenizedType TokenizedType
	{
		 get { } //Length: 42
		 set { } //Length: 41
	}

	internal int ValueLineNumber
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal int ValueLinePosition
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static SchemaAttDef() { }

	private SchemaAttDef() { }

	public SchemaAttDef(XmlQualifiedName name, string prefix) { }

	public SchemaAttDef(XmlQualifiedName name) { }

	internal void CheckXmlSpace(IValidationEventHandling validationEventHandling) { }

	internal SchemaAttDef Clone() { }

	internal bool get_DefaultValueChecked() { }

	internal string get_DefaultValueExpanded() { }

	internal int get_LineNumber() { }

	internal int get_LinePosition() { }

	internal Reserve get_Reserved() { }

	internal XmlSchemaAttribute get_SchemaAttribute() { }

	internal XmlTokenizedType get_TokenizedType() { }

	internal int get_ValueLineNumber() { }

	internal int get_ValueLinePosition() { }

	internal void set_DefaultValueExpanded(string value) { }

	internal void set_LineNumber(int value) { }

	internal void set_LinePosition(int value) { }

	internal void set_Reserved(Reserve value) { }

	internal void set_SchemaAttribute(XmlSchemaAttribute value) { }

	internal void set_TokenizedType(XmlTokenizedType value) { }

	internal void set_ValueLineNumber(int value) { }

	internal void set_ValueLinePosition(int value) { }

	private bool System.Xml.IDtdAttributeInfo.get_IsDeclaredInExternal() { }

	private bool System.Xml.IDtdAttributeInfo.get_IsNonCDataType() { }

	private bool System.Xml.IDtdAttributeInfo.get_IsXmlAttribute() { }

	private int System.Xml.IDtdAttributeInfo.get_LineNumber() { }

	private int System.Xml.IDtdAttributeInfo.get_LinePosition() { }

	private string System.Xml.IDtdAttributeInfo.get_LocalName() { }

	private string System.Xml.IDtdAttributeInfo.get_Prefix() { }

	private string System.Xml.IDtdDefaultAttributeInfo.get_DefaultValueExpanded() { }

	private object System.Xml.IDtdDefaultAttributeInfo.get_DefaultValueTyped() { }

	private int System.Xml.IDtdDefaultAttributeInfo.get_ValueLineNumber() { }

	private int System.Xml.IDtdDefaultAttributeInfo.get_ValueLinePosition() { }

}
