namespace UnityEngine.XR;

[NativeConditional("ENABLE_VR")]
[UsedByNativeCode]
public struct InputDevice : IEquatable<InputDevice>
{
	private ulong m_DeviceId; //Field offset: 0x0
	private bool m_Initialized; //Field offset: 0x8

	private ulong deviceId
	{
		 get { } //Length: 18
	}

	internal InputDevice(ulong deviceId) { }

	public override bool Equals(object obj) { }

	public bool Equals(InputDevice other) { }

	private ulong get_deviceId() { }

	public override int GetHashCode() { }

}
