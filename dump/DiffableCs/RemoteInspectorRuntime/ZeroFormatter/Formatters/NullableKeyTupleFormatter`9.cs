namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class NullableKeyTupleFormatter`9
{
	private readonly Formatter<TTypeResolver, T1> formatter1; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T2> formatter2; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T3> formatter3; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T4> formatter4; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T5> formatter5; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T6> formatter6; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, T7> formatter7; //Field offset: 0x0
	private readonly Formatter<TTypeResolver, TRest> formatter8; //Field offset: 0x0

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 316
	}

	[Preserve]
	public NullableKeyTupleFormatter`9() { }

	public override Nullable<KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest>> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Nullable<KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest>> value) { }

}
