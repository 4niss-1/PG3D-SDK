namespace ZeroFormatter.Formatters;

internal class NullableInt64Formatter`1
{

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableInt64Formatter`1() { }

	public override Nullable<long> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Nullable<long> value) { }

}
