namespace ZeroFormatter.Formatters;

internal class NullableInt32Formatter`1
{

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	public NullableInt32Formatter`1() { }

	public override Nullable<int> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Nullable<int> value) { }

}
