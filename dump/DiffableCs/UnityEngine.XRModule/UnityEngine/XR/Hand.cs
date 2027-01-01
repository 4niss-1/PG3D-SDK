namespace UnityEngine.XR;

[NativeConditional("ENABLE_VR")]
[NativeHeader("Modules/XR/Subsystems/Input/Public/XRInputDevices.h")]
[NativeHeader("Modules/XR/XRPrefix.h")]
[NativeHeader("XRScriptingClasses.h")]
[RequiredByNativeCode]
[StaticAccessor("XRInputDevices::Get()", StaticAccessorType::Dot (0))]
public struct Hand : IEquatable<Hand>
{
	private ulong m_DeviceId; //Field offset: 0x0
	private uint m_FeatureIndex; //Field offset: 0x8

	internal ulong deviceId
	{
		 get { } //Length: 6
	}

	internal uint featureIndex
	{
		 get { } //Length: 6
	}

	public override bool Equals(object obj) { }

	public bool Equals(Hand other) { }

	internal ulong get_deviceId() { }

	internal uint get_featureIndex() { }

	public override int GetHashCode() { }

}
