namespace System.Runtime.Serialization.Formatters.Binary;

[DefaultMember("Item")]
internal sealed class IntSizedArray : ICloneable
{
	internal int[] objects; //Field offset: 0x10
	internal int[] negObjects; //Field offset: 0x18

	internal int Item
	{
		 get { } //Length: 103
		 set { } //Length: 175
	}

	public IntSizedArray() { }

	private IntSizedArray(IntSizedArray sizedArray) { }

	public object Clone() { }

	internal int get_Item(int index) { }

	internal void IncreaseCapacity(int index) { }

	internal void set_Item(int index, int value) { }

}
