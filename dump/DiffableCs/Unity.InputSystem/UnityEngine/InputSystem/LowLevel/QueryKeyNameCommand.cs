namespace UnityEngine.InputSystem.LowLevel;

public struct QueryKeyNameCommand : IInputDeviceCommandInfo
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <nameBuffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	internal const int kMaxNameLength; //Field offset: 0x0
	internal const int kSize; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	public int scanOrKeyCode; //Field offset: 0x8
	[FixedBuffer(typeof(byte), 256)]
	public <nameBuffer>e__FixedBuffer nameBuffer; //Field offset: 0xC

	public static FourCC Type
	{
		 get { } //Length: 58
	}

	public FourCC typeStatic
	{
		 get { } //Length: 58
	}

	public static QueryKeyNameCommand Create(Key key) { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

	public string ReadKeyName() { }

}
