namespace ZeroFormatter.Formatters;

internal class CollectionFormatter`3
{
	private readonly Formatter<TTypeResolver, TElement> formatter; //Field offset: 0x0
	private readonly Nullable<int> formatterLength; //Field offset: 0x0
	private readonly bool isList; //Field offset: 0x0

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	public CollectionFormatter`3() { }

	public override TCollection Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, TCollection value) { }

}
