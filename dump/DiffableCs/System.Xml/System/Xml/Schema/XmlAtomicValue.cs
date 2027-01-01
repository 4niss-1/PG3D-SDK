namespace System.Xml.Schema;

public sealed class XmlAtomicValue : XPathItem, ICloneable
{
	private class NamespacePrefixForQName : IXmlNamespaceResolver
	{
		public string prefix; //Field offset: 0x10
		public string ns; //Field offset: 0x18

		public NamespacePrefixForQName(string prefix, string ns) { }

		public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

		public string LookupNamespace(string prefix) { }

		public string LookupPrefix(string namespaceName) { }

	}

	private struct Union
	{
		public bool boolVal; //Field offset: 0x0
		public double dblVal; //Field offset: 0x0
		public long i64Val; //Field offset: 0x0
		public int i32Val; //Field offset: 0x0
		public DateTime dtVal; //Field offset: 0x0

	}

	private XmlSchemaType xmlType; //Field offset: 0x10
	private object objVal; //Field offset: 0x18
	private TypeCode clrType; //Field offset: 0x20
	private Union unionVal; //Field offset: 0x28
	private NamespacePrefixForQName nsPrefix; //Field offset: 0x30

	public override object TypedValue
	{
		 get { } //Length: 517
	}

	public override string Value
	{
		 get { } //Length: 305
	}

	public override bool ValueAsBoolean
	{
		 get { } //Length: 269
	}

	public override DateTime ValueAsDateTime
	{
		 get { } //Length: 269
	}

	public override double ValueAsDouble
	{
		 get { } //Length: 269
	}

	public override int ValueAsInt
	{
		 get { } //Length: 269
	}

	public override long ValueAsLong
	{
		 get { } //Length: 269
	}

	public override Type ValueType
	{
		 get { } //Length: 51
	}

	public override XmlSchemaType XmlType
	{
		 get { } //Length: 5
	}

	internal XmlAtomicValue(XmlSchemaType xmlType, bool value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, object value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, string value, IXmlNamespaceResolver nsResolver) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, string value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, object value, IXmlNamespaceResolver nsResolver) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, int value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, double value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, DateTime value) { }

	internal XmlAtomicValue(XmlSchemaType xmlType, long value) { }

	public override object get_TypedValue() { }

	public override string get_Value() { }

	public override bool get_ValueAsBoolean() { }

	public override DateTime get_ValueAsDateTime() { }

	public override double get_ValueAsDouble() { }

	public override int get_ValueAsInt() { }

	public override long get_ValueAsLong() { }

	public override Type get_ValueType() { }

	public override XmlSchemaType get_XmlType() { }

	private string GetPrefixFromQName(string value) { }

	private object System.ICloneable.Clone() { }

	public override string ToString() { }

	public override object ValueAs(Type type, IXmlNamespaceResolver nsResolver) { }

}
