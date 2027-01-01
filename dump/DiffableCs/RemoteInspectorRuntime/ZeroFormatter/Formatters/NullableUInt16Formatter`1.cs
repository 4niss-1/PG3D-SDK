namespace ZeroFormatter.Formatters;

internal class NullableUInt16Formatter`1
{

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableUInt16Formatter`1() { }

	public override Nullable<ushort> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Nullable<ushort> value) { }

}
