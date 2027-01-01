namespace ZeroFormatter.Comparers;

[Preserve(AllMembers = True)]
internal class KeyTupleEqualityComparer`5 : IEqualityComparer<KeyTuple<T1, T2, T3, T4, T5>>
{

	[Preserve]
	public KeyTupleEqualityComparer`5() { }

	public bool Equals(KeyTuple<T1, T2, T3, T4, T5> x, KeyTuple<T1, T2, T3, T4, T5> y) { }

	public int GetHashCode(KeyTuple<T1, T2, T3, T4, T5> obj) { }

}
