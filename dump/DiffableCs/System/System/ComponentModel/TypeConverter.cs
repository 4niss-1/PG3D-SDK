namespace System.ComponentModel;

[ComVisible(True)]
public class TypeConverter
{
	protected abstract class SimplePropertyDescriptor : PropertyDescriptor
	{
		private Type componentType; //Field offset: 0x88
		private Type propertyType; //Field offset: 0x90

		public override Type ComponentType
		{
			 get { } //Length: 8
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 126
		}

		public override Type PropertyType
		{
			 get { } //Length: 8
		}

		protected SimplePropertyDescriptor(Type componentType, string name, Type propertyType) { }

		protected SimplePropertyDescriptor(Type componentType, string name, Type propertyType, Attribute[] attributes) { }

		public override bool CanResetValue(object component) { }

		public override Type get_ComponentType() { }

		public override bool get_IsReadOnly() { }

		public override Type get_PropertyType() { }

		public override void ResetValue(object component) { }

		public override bool ShouldSerializeValue(object component) { }

	}

	[DefaultMember("Item")]
	public class StandardValuesCollection : ICollection, IEnumerable
	{
		private ICollection values; //Field offset: 0x10
		private Array valueArray; //Field offset: 0x18

		public int Count
		{
			 get { } //Length: 101
		}

		public object Item
		{
			 get { } //Length: 250
		}

		private int System.Collections.ICollection.Count
		{
			 get { } //Length: 101
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 3
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 3
		}

		public StandardValuesCollection(ICollection values) { }

		public void CopyTo(Array array, int index) { }

		public int get_Count() { }

		public object get_Item(int index) { }

		public IEnumerator GetEnumerator() { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private int System.Collections.ICollection.get_Count() { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private const string s_UseCompatibleTypeConverterBehavior; //Field offset: 0x0
	private static bool useCompatibleTypeConversion; //Field offset: 0x0

	private static bool UseCompatibleTypeConversion
	{
		 get { } //Length: 65
	}

	public TypeConverter() { }

	public bool CanConvertFrom(Type sourceType) { }

	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public bool CanConvertTo(Type destinationType) { }

	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	public object ConvertFrom(object value) { }

	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public object ConvertFromInvariantString(string text) { }

	public object ConvertFromInvariantString(ITypeDescriptorContext context, string text) { }

	public object ConvertFromString(ITypeDescriptorContext context, CultureInfo culture, string text) { }

	public object ConvertFromString(string text) { }

	public object ConvertFromString(ITypeDescriptorContext context, string text) { }

	public object ConvertTo(object value, Type destinationType) { }

	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	public string ConvertToInvariantString(object value) { }

	public string ConvertToInvariantString(ITypeDescriptorContext context, object value) { }

	public string ConvertToString(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public string ConvertToString(object value) { }

	public string ConvertToString(ITypeDescriptorContext context, object value) { }

	public virtual object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues) { }

	public object CreateInstance(IDictionary propertyValues) { }

	private static bool get_UseCompatibleTypeConversion() { }

	protected Exception GetConvertFromException(object value) { }

	protected Exception GetConvertToException(object value, Type destinationType) { }

	public bool GetCreateInstanceSupported() { }

	public virtual bool GetCreateInstanceSupported(ITypeDescriptorContext context) { }

	public PropertyDescriptorCollection GetProperties(object value) { }

	public PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value) { }

	public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	public bool GetPropertiesSupported() { }

	public virtual bool GetPropertiesSupported(ITypeDescriptorContext context) { }

	public virtual StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	public ICollection GetStandardValues() { }

	public bool GetStandardValuesExclusive() { }

	public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	public bool GetStandardValuesSupported() { }

	public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	public bool IsValid(object value) { }

	public virtual bool IsValid(ITypeDescriptorContext context, object value) { }

	protected PropertyDescriptorCollection SortProperties(PropertyDescriptorCollection props, string[] names) { }

}
