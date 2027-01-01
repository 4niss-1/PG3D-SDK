namespace System.ComponentModel;

public class ArrayConverter : CollectionConverter
{
	private class ArrayPropertyDescriptor : SimplePropertyDescriptor
	{
		private readonly int _index; //Field offset: 0x98

		public ArrayPropertyDescriptor(Type arrayType, Type elementType, int index) { }

		public override object GetValue(object instance) { }

		public override void SetValue(object instance, object value) { }

	}


	public ArrayConverter() { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	public override bool GetPropertiesSupported(ITypeDescriptorContext context) { }

}
