namespace System.ComponentModel;

public class UInt64Converter : BaseNumberConverter
{

	internal override Type TargetType
	{
		 get { } //Length: 50
	}

	public UInt64Converter() { }

	internal override object FromString(string value, int radix) { }

	internal override object FromString(string value, NumberFormatInfo formatInfo) { }

	internal override Type get_TargetType() { }

	internal override string ToString(object value, NumberFormatInfo formatInfo) { }

}
