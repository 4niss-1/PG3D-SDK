namespace UnityEngine.InputSystem.LowLevel;

public struct RequestResetCommand : IInputDeviceCommandInfo
{
	internal const int kSize; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0

	public static FourCC Type
	{
		 get { } //Length: 58
	}

	public FourCC typeStatic
	{
		 get { } //Length: 58
	}

	public static RequestResetCommand Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}
