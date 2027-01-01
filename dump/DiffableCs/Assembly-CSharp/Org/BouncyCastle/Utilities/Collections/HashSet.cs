namespace Org.BouncyCastle.Utilities.Collections;

public class HashSet : ISet, ICollection, IEnumerable
{
	private readonly IDictionary impl; //Field offset: 0x10

	public virtual int Count
	{
		 get { } //Length: 73
	}

	public virtual bool IsEmpty
	{
		 get { } //Length: 79
	}

	public virtual bool IsFixedSize
	{
		 get { } //Length: 73
	}

	public virtual bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public virtual bool IsSynchronized
	{
		 get { } //Length: 73
	}

	public virtual object SyncRoot
	{
		 get { } //Length: 73
	}

	public HashSet() { }

	public HashSet(IEnumerable s) { }

	public virtual void Add(object o) { }

	public virtual void AddAll(IEnumerable e) { }

	public virtual void Clear() { }

	public virtual bool Contains(object o) { }

	public virtual void CopyTo(Array array, int index) { }

	public virtual int get_Count() { }

	public virtual bool get_IsEmpty() { }

	public virtual bool get_IsFixedSize() { }

	public virtual bool get_IsReadOnly() { }

	public virtual bool get_IsSynchronized() { }

	public virtual object get_SyncRoot() { }

	public virtual IEnumerator GetEnumerator() { }

	public virtual void Remove(object o) { }

	public virtual void RemoveAll(IEnumerable e) { }

}
