namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class NullableKeyTupleFormatter`3
{
	private readonly Formatter<TTypeResolver, T1> formatter1; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T2> formatter2; //Field offset: 0x0

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 86
	}

	[Preserve]
	public NullableKeyTupleFormatter`3() { }

	public override Nullable<KeyTuple<T1, T2>> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Nullable<KeyTuple<T1, T2>> value) { }

}
