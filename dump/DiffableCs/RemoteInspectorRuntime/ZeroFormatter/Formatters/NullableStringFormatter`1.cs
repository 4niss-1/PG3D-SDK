namespace ZeroFormatter.Formatters;

internal class NullableStringFormatter`1
{
	private static readonly Encoding encoding; //Field offset: 0x0

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	private static NullableStringFormatter`1() { }

	public NullableStringFormatter`1() { }

	public override string Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, string value) { }

}
