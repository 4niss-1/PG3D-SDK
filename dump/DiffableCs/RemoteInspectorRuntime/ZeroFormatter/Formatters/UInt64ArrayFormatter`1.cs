namespace ZeroFormatter.Formatters;

internal class UInt64ArrayFormatter`1
{

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public UInt64ArrayFormatter`1() { }

	public override ulong[] Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, ulong[] value) { }

}
