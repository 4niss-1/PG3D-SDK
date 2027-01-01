namespace System.Xml;

public abstract class XmlCharacterData : XmlLinkedNode
{
	private string data; //Field offset: 0x20

	public virtual string Data
	{
		 get { } //Length: 30
		 set { } //Length: 218
	}

	public override string InnerText
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public override string Value
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	protected internal XmlCharacterData(string data, XmlDocument doc) { }

	internal bool CheckOnData(string data) { }

	public virtual string get_Data() { }

	public override string get_InnerText() { }

	public override string get_Value() { }

	public virtual void set_Data(string value) { }

	public override void set_InnerText(string value) { }

	public override void set_Value(string value) { }

}
