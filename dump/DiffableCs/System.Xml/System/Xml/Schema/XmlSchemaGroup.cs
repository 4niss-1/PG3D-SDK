namespace System.Xml.Schema;

public class XmlSchemaGroup : XmlSchemaAnnotated
{
	private string name; //Field offset: 0x50
	private XmlSchemaGroupBase particle; //Field offset: 0x58
	private XmlSchemaParticle canonicalParticle; //Field offset: 0x60
	private XmlQualifiedName qname; //Field offset: 0x68
	private XmlSchemaGroup redefined; //Field offset: 0x70
	private int selfReferenceCount; //Field offset: 0x78

	[XmlIgnore]
	internal XmlSchemaParticle CanonicalParticle
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[XmlAttribute("name")]
	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[XmlIgnore]
	internal override string NameAttribute
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[XmlElement("choice", typeof(XmlSchemaChoice))]
	[XmlElement("all", typeof(XmlSchemaAll))]
	[XmlElement("sequence", typeof(XmlSchemaSequence))]
	public XmlSchemaGroupBase Particle
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[XmlIgnore]
	public XmlQualifiedName QualifiedName
	{
		 get { } //Length: 5
	}

	[XmlIgnore]
	internal XmlSchemaGroup Redefined
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[XmlIgnore]
	internal int SelfReferenceCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public XmlSchemaGroup() { }

	internal override XmlSchemaObject Clone() { }

	internal XmlSchemaObject Clone(XmlSchema parentSchema) { }

	internal XmlSchemaParticle get_CanonicalParticle() { }

	public string get_Name() { }

	internal override string get_NameAttribute() { }

	public XmlSchemaGroupBase get_Particle() { }

	public XmlQualifiedName get_QualifiedName() { }

	internal XmlSchemaGroup get_Redefined() { }

	internal int get_SelfReferenceCount() { }

	internal void set_CanonicalParticle(XmlSchemaParticle value) { }

	public void set_Name(string value) { }

	internal override void set_NameAttribute(string value) { }

	public void set_Particle(XmlSchemaGroupBase value) { }

	internal void set_Redefined(XmlSchemaGroup value) { }

	internal void set_SelfReferenceCount(int value) { }

	internal void SetQualifiedName(XmlQualifiedName value) { }

}
