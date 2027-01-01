namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class KeyTupleFormatter`2
{
	private readonly Formatter<TTypeResolver, T1> formatter1; //Field offset: 0x0

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	[Preserve]
	public KeyTupleFormatter`2() { }

	public override KeyTuple<T1> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, KeyTuple<T1> value) { }

}
