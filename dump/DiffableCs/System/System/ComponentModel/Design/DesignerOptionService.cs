namespace System.ComponentModel.Design;

public abstract class DesignerOptionService
{
	[DefaultMember("Item")]
	[Editor(null, "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[TypeConverter(typeof(DesignerOptionConverter))]
	public sealed class DesignerOptionCollection : ICollection
	{
		private sealed class WrappedPropertyDescriptor : PropertyDescriptor
		{
			private object target; //Field offset: 0x88
			private PropertyDescriptor property; //Field offset: 0x90

			public override AttributeCollection Attributes
			{
				 get { } //Length: 45
			}

			public override Type ComponentType
			{
				 get { } //Length: 45
			}

			public override bool IsReadOnly
			{
				 get { } //Length: 45
			}

			public override Type PropertyType
			{
				 get { } //Length: 3260
			}

			internal WrappedPropertyDescriptor(PropertyDescriptor property, object target) { }

			public override bool CanResetValue(object component) { }

			public override AttributeCollection get_Attributes() { }

			public override Type get_ComponentType() { }

			public override bool get_IsReadOnly() { }

			public override Type get_PropertyType() { }

			public override object GetValue(object component) { }

			public override void ResetValue(object component) { }

			public override void SetValue(object component, object value) { }

			public override bool ShouldSerializeValue(object component) { }

		}

		private DesignerOptionService _service; //Field offset: 0x10
		private string _name; //Field offset: 0x18
		private object _value; //Field offset: 0x20
		private ArrayList _children; //Field offset: 0x28
		private PropertyDescriptorCollection _properties; //Field offset: 0x30

		public int Count
		{
			 get { } //Length: 55
		}

		public string Name
		{
			 get { } //Length: 5
		}

		public PropertyDescriptorCollection Properties
		{
			 get { } //Length: 1690
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 3
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 4
		}

		public void CopyTo(Array array, int index) { }

		private void EnsurePopulated() { }

		public int get_Count() { }

		public string get_Name() { }

		public PropertyDescriptorCollection get_Properties() { }

		public IEnumerator GetEnumerator() { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

	}

	internal sealed class DesignerOptionConverter : TypeConverter
	{
		private class OptionPropertyDescriptor : PropertyDescriptor
		{
			private DesignerOptionCollection _option; //Field offset: 0x88

			public override Type ComponentType
			{
				 get { } //Length: 32
			}

			public override bool IsReadOnly
			{
				 get { } //Length: 3
			}

			public override Type PropertyType
			{
				 get { } //Length: 32
			}

			internal OptionPropertyDescriptor(DesignerOptionCollection option) { }

			public override bool CanResetValue(object component) { }

			public override Type get_ComponentType() { }

			public override bool get_IsReadOnly() { }

			public override Type get_PropertyType() { }

			public override object GetValue(object component) { }

			public override void ResetValue(object component) { }

			public override void SetValue(object component, object value) { }

			public override bool ShouldSerializeValue(object component) { }

		}


		public DesignerOptionConverter() { }

		public override object ConvertTo(ITypeDescriptorContext cxt, CultureInfo culture, object value, Type destinationType) { }

		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext cxt, object value, Attribute[] attributes) { }

		public override bool GetPropertiesSupported(ITypeDescriptorContext cxt) { }

	}


	protected virtual void PopulateOptionCollection(DesignerOptionCollection options) { }

}
