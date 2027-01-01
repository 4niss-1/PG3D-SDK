namespace ZeroFormatter.Formatters;

[Preserve(AllMembers = True)]
internal class GroupingSegmentFormatter`3
{

	[Preserve]
	public GroupingSegmentFormatter`3() { }

	public override GroupingSegment<TTypeResolver, TKey, TValue> Deserialize(ref byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override Nullable<int> GetLength() { }

	public override int Serialize(ref byte[] bytes, int offset, GroupingSegment<TTypeResolver, TKey, TValue> value) { }

}
