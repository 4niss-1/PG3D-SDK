namespace ZeroFormatter.Formatters;

internal class KeyValuePairFormatter`3
{

	public KeyValuePairFormatter`3() { }

	public override KeyValuePair<TKey, TValue> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, KeyValuePair<TKey, TValue> value) { }

}
