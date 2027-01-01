namespace System.ComponentModel;

public class CultureInfoConverter : TypeConverter
{
	private class CultureComparer : IComparer
	{
		private CultureInfoConverter _converter; //Field offset: 0x10

		public CultureComparer(CultureInfoConverter cultureConverter) { }

		public int Compare(object item1, object item2) { }

	}

	private static class CultureInfoMapper
	{
		private static readonly Dictionary<string, string> s_cultureInfoNameMap; //Field offset: 0x0

		private static CultureInfoMapper() { }

		private static Dictionary<string, string> CreateMap() { }

		public static string GetCultureInfoName(string cultureInfoDisplayName) { }

	}

	private const string DefaultInvariantCultureString; //Field offset: 0x0
	private StandardValuesCollection _values; //Field offset: 0x10

	private string DefaultCultureString
	{
		 get { } //Length: 44
	}

	public CultureInfoConverter() { }

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	private string get_DefaultCultureString() { }

	protected virtual string GetCultureName(CultureInfo culture) { }

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

}
