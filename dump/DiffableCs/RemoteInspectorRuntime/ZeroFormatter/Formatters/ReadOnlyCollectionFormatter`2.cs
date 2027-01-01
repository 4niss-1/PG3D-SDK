namespace ZeroFormatter.Formatters;

internal class ReadOnlyCollectionFormatter`2
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0
	private readonly Nullable<int> formatterLength; //Field offset: 0x0

	public ReadOnlyCollectionFormatter`2() { }

	public override ReadOnlyCollection<T> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, ReadOnlyCollection<T> value) { }

}
