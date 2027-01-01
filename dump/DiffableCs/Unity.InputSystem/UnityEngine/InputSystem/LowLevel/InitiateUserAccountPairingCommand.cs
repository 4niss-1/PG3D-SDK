namespace UnityEngine.InputSystem.LowLevel;

public struct InitiateUserAccountPairingCommand : IInputDeviceCommandInfo
{
	public enum Result
	{
		SuccessfullyInitiated = 1,
		ErrorNotSupported = -1,
		ErrorAlreadyInProgress = -2,
	}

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

	public static InitiateUserAccountPairingCommand Create() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}
