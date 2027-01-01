namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer`1 : IEqualityComparer<KeyTuple<T1>>
{

	[Preserve]
	public KeyTupleEqualityComparer`1() { }

	public bool Equals(KeyTuple<T1> x, KeyTuple<T1> y) { }

	public int GetHashCode(KeyTuple<T1> obj) { }

}
