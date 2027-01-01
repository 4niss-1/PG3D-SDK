namespace ZeroFormatter.Formatters;

internal class InterfaceEnumerableFormatter`2
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0

	public InterfaceEnumerableFormatter`2() { }

	public override IEnumerable<T> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, IEnumerable<T> value) { }

}
