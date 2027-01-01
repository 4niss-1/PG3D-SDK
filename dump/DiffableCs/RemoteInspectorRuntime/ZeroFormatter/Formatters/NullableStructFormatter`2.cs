namespace ZeroFormatter.Formatters;

internal class NullableStructFormatter`2
{
	private readonly Formatter<TTypeResolver, T> innerFormatter; //Field offset: 0x0

	public NullableStructFormatter`2(Formatter<TTypeResolver, T> innerFormatter) { }

	public override Nullable<T> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Nullable<T> value) { }

}
