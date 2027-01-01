namespace ZeroFormatter.Formatters;

internal class NullableUInt32Formatter`1
{

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableUInt32Formatter`1() { }

	public override Nullable<uint> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Nullable<uint> value) { }

}
