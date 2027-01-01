namespace ZeroFormatter.Formatters;

internal class InterfaceCollectionFormatter`2
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0
	private readonly Nullable<int> formatterLength; //Field offset: 0x0

	public InterfaceCollectionFormatter`2() { }

	public override ICollection<T> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, ICollection<T> value) { }

}
