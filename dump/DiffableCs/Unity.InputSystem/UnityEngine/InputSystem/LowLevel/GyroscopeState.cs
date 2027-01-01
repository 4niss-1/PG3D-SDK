namespace UnityEngine.InputSystem.LowLevel;

internal struct GyroscopeState : IInputStateTypeInfo
{
	[InputControl(displayName = "Angular Velocity", processors = "CompensateDirection", noisy = True)]
	public Vector3 angularVelocity; //Field offset: 0x0

	public FourCC format
	{
		 get { } //Length: 58
	}

	public static FourCC kFormat
	{
		 get { } //Length: 58
	}

	public FourCC get_format() { }

	public static FourCC get_kFormat() { }

}
