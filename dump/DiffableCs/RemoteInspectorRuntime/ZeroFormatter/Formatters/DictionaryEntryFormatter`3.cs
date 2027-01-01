namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class DictionaryEntryFormatter`3
{

	[Preserve]
	public DictionaryEntryFormatter`3() { }

	public override DictionaryEntry<TTypeResolver, TKey, TValue> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, DictionaryEntry<TTypeResolver, TKey, TValue> value) { }

}
