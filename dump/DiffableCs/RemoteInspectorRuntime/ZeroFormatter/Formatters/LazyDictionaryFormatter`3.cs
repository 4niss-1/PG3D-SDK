namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class LazyDictionaryFormatter`3
{

	[Preserve]
	public LazyDictionaryFormatter`3() { }

	public override ILazyDictionary<TKey, TValue> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, ILazyDictionary<TKey, TValue> value) { }

}
