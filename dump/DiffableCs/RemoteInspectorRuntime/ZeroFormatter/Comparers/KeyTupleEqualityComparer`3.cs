namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer`3 : IEqualityComparer<KeyTuple<T1, T2, T3>>
{

	[Preserve]
	public KeyTupleEqualityComparer`3() { }

	public bool Equals(KeyTuple<T1, T2, T3> x, KeyTuple<T1, T2, T3> y) { }

	public int GetHashCode(KeyTuple<T1, T2, T3> obj) { }

}
