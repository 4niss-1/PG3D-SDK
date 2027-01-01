namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class LazyLookupFormatter`3
{

	[Preserve]
	public LazyLookupFormatter`3() { }

	public override ILazyLookup<TKey, TValue> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, ILazyLookup<TKey, TValue> value) { }

}
