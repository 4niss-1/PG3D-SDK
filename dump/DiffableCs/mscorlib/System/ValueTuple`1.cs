namespace System;

public struct ValueTuple`1 : IEquatable<ValueTuple<T1>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1>>, IValueTupleInternal, ITuple
{
	public T1 Item1; //Field offset: 0x0

	private int System.Runtime.CompilerServices.ITuple.Length
	{
		 get { } //Length: 6
	}

	public ValueTuple`1(T1 item1) { }

	public int CompareTo(ValueTuple<T1> other) { }

	public override bool Equals(object obj) { }

	public bool Equals(ValueTuple<T1> other) { }

	public override int GetHashCode() { }

	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	private int System.IComparable.CompareTo(object other) { }

	private int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }

	private string System.IValueTupleInternal.ToStringEnd() { }

	private int System.Runtime.CompilerServices.ITuple.get_Length() { }

	public override string ToString() { }

}
