namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer`2 : IEqualityComparer<KeyTuple<T1, T2>>
{

	[Preserve]
	public KeyTupleEqualityComparer`2() { }

	public bool Equals(KeyTuple<T1, T2> x, KeyTuple<T1, T2> y) { }

	public int GetHashCode(KeyTuple<T1, T2> obj) { }

}
