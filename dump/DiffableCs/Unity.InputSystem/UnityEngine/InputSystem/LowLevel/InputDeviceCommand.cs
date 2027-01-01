namespace UnityEngine.InputSystem.LowLevel;

public struct InputDeviceCommand : IInputDeviceCommandInfo
{
	internal const int kBaseCommandSize; //Field offset: 0x0
	public const int BaseCommandSize; //Field offset: 0x0
	public const long GenericFailure; //Field offset: 0x0
	public const long GenericSuccess; //Field offset: 0x0
	public FourCC type; //Field offset: 0x0
	public int sizeInBytes; //Field offset: 0x4

	public void* payloadPtr
	{
		 get { } //Length: 5
	}

	public int payloadSizeInBytes
	{
		 get { } //Length: 7
	}

	public FourCC typeStatic
	{
		 get { } //Length: 3
	}

	public InputDeviceCommand(FourCC type, int sizeInBytes = 8) { }

	public static NativeArray<byte> AllocateNative(FourCC type, int payloadSize) { }

	public void* get_payloadPtr() { }

	public int get_payloadSizeInBytes() { }

	public FourCC get_typeStatic() { }

}
