namespace System.Xml;

internal class PositionInfo : IXmlLineInfo
{

	public virtual int LineNumber
	{
		 get { } //Length: 3
	}

	public virtual int LinePosition
	{
		 get { } //Length: 3
	}

	public PositionInfo() { }

	public virtual int get_LineNumber() { }

	public virtual int get_LinePosition() { }

	public static PositionInfo GetPositionInfo(object o) { }

	public virtual bool HasLineInfo() { }

}
