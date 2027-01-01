namespace System.ComponentModel;

public class ReferenceConverter : TypeConverter
{
	private class ReferenceComparer : IComparer
	{
		private ReferenceConverter _converter; //Field offset: 0x10

		public ReferenceComparer(ReferenceConverter converter) { }

		public int Compare(object item1, object item2) { }

	}

	private static readonly string s_none; //Field offset: 0x0
	private Type _type; //Field offset: 0x10

	private static ReferenceConverter() { }

	public ReferenceConverter(Type type) { }

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	protected virtual bool IsValueAllowed(ITypeDescriptorContext context, object value) { }

}
