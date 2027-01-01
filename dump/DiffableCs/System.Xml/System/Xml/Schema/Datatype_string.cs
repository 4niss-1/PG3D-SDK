namespace System.Xml.Schema;

internal class Datatype_string : Datatype_anySimpleType
{

	internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
	{
		 get { } //Length: 3
	}

	internal override FacetsChecker FacetsChecker
	{
		 get { } //Length: 79
	}

	public override XmlTokenizedType TokenizedType
	{
		 get { } //Length: 3
	}

	public override XmlTypeCode TypeCode
	{
		 get { } //Length: 6
	}

	internal override RestrictionFlags ValidRestrictionFlags
	{
		 get { } //Length: 6
	}

	public Datatype_string() { }

	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	internal override XmlSchemaWhiteSpace get_BuiltInWhitespaceFacet() { }

	internal override FacetsChecker get_FacetsChecker() { }

	public override XmlTokenizedType get_TokenizedType() { }

	public override XmlTypeCode get_TypeCode() { }

	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}
