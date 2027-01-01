namespace System;

[ComVisible(True)]
public struct RuntimeMethodHandle : ISerializable
{
	private nint value; //Field offset: 0x0

	public nint Value
	{
		 get { } //Length: 4
	}

	internal RuntimeMethodHandle(nint v) { }

	private RuntimeMethodHandle(SerializationInfo info, StreamingContext context) { }

	internal static string ConstructInstantiation(RuntimeMethodInfo method, TypeNameFormatFlags format) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public override bool Equals(object obj) { }

	public nint get_Value() { }

	public override int GetHashCode() { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal bool IsNullHandle() { }

}
