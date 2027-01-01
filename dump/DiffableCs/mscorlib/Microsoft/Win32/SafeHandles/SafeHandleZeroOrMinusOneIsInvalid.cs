namespace Microsoft.Win32.SafeHandles;

public abstract class SafeHandleZeroOrMinusOneIsInvalid : SafeHandle
{

	public override bool IsInvalid
	{
		 get { } //Length: 77
	}

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	protected SafeHandleZeroOrMinusOneIsInvalid(bool ownsHandle) { }

	public override bool get_IsInvalid() { }

}
