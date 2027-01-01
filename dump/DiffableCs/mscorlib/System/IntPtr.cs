namespace System;

[ComVisible(True)]
[IsReadOnly]
public struct nint : ISerializable, IEquatable<nint>
{
	public static readonly nint Zero; //Field offset: 0x0
	private readonly void* m_value; //Field offset: 0x0

	public static int Size
	{
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		 get { } //Length: 6
	}

	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public nint(int value) { }

	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public nint(long value) { }

	[CLSCompliant(False)]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public nint(void* value) { }

	private nint(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public static nint Add(nint pointer, int offset) { }

	public override bool Equals(object obj) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public static int get_Size() { }

	public override int GetHashCode() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	internal bool IsNull() { }

	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public static nint op_Addition(nint pointer, int offset) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public static bool op_Equality(nint value1, nint value2) { }

	[CLSCompliant(False)]
	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public static nint op_Explicit(void* value) { }

	[CLSCompliant(False)]
	public static void* op_Explicit(nint value) { }

	public static long op_Explicit(nint value) { }

	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public static nint op_Explicit(int value) { }

	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public static nint op_Explicit(long value) { }

	public static int op_Explicit(nint value) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public static bool op_Inequality(nint value1, nint value2) { }

	[ReliabilityContract(Consistency::MayCorruptInstance (2), Cer::MayFail (1))]
	public static nint op_Subtraction(nint pointer, int offset) { }

	private bool System.IEquatable<System.IntPtr>.Equals(nint other) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public int ToInt32() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public long ToInt64() { }

	[CLSCompliant(False)]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public void* ToPointer() { }

	public override string ToString() { }

	public string ToString(string format) { }

}
