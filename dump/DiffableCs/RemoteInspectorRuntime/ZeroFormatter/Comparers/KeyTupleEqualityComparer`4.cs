namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer`4 : IEqualityComparer<KeyTuple<T1, T2, T3, T4>>
{

	[Preserve]
	public KeyTupleEqualityComparer`4() { }

	public bool Equals(KeyTuple<T1, T2, T3, T4> x, KeyTuple<T1, T2, T3, T4> y) { }

	public int GetHashCode(KeyTuple<T1, T2, T3, T4> obj) { }

}
