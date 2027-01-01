namespace ZeroFormatter.Formatters;

internal class ArrayFormatter`2
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0
	private readonly Nullable<int> formatterLength; //Field offset: 0x0

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	public ArrayFormatter`2() { }

	public override T[] Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, T[] value) { }

}
