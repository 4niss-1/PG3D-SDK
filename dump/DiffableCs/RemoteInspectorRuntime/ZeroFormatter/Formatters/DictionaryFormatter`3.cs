namespace ZeroFormatter.Formatters;

internal class DictionaryFormatter`3
{
	private readonly Formatter<TTypeResolver, KeyValuePair<TKey, TValue>> formatter; //Field offset: 0x0

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 42
	}

	public DictionaryFormatter`3() { }

	public override Dictionary<TKey, TValue> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override bool get_NoUseDirtyTracker() { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, Dictionary<TKey, TValue> value) { }

}
