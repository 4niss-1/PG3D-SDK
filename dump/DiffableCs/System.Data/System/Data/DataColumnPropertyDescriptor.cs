namespace System.Data;

internal sealed class DataColumnPropertyDescriptor : PropertyDescriptor
{
	[CompilerGenerated]
	private readonly DataColumn <Column>k__BackingField; //Field offset: 0x88

	public override AttributeCollection Attributes
	{
		 get { } //Length: 458
	}

	internal DataColumn Column
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override Type ComponentType
	{
		 get { } //Length: 77
	}

	public override bool IsBrowsable
	{
		 get { } //Length: 73
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 30
	}

	public override Type PropertyType
	{
		 get { } //Length: 30
	}

	internal DataColumnPropertyDescriptor(DataColumn dataColumn) { }

	public override bool CanResetValue(object component) { }

	public override bool Equals(object other) { }

	public override AttributeCollection get_Attributes() { }

	[CompilerGenerated]
	internal DataColumn get_Column() { }

	public override Type get_ComponentType() { }

	public override bool get_IsBrowsable() { }

	public override bool get_IsReadOnly() { }

	public override Type get_PropertyType() { }

	public override int GetHashCode() { }

	public override object GetValue(object component) { }

	public override void ResetValue(object component) { }

	public override void SetValue(object component, object value) { }

	public override bool ShouldSerializeValue(object component) { }

}
