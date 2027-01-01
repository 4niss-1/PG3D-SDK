namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class ListFormatter`2
{
	private readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0

	[Preserve]
	public ListFormatter`2() { }

	public override IList<T> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, IList<T> value) { }

}
