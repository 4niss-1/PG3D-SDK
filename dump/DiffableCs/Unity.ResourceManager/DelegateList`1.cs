//Type is in global namespace

internal class DelegateList`1
{
	private Func<Action<T>, LinkedListNode<Action<T>>> m_acquireFunc; //Field offset: 0x0
	private Action<LinkedListNode<Action<T>>> m_releaseFunc; //Field offset: 0x0
	private LinkedList<Action<T>> m_callbacks; //Field offset: 0x0
	private bool m_invoking; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 18
	}

	public DelegateList`1(Func<Action<T>, LinkedListNode<Action<T>>> acquireFunc, Action<LinkedListNode<Action<T>>> releaseFunc) { }

	public void Add(Action<T> action) { }

	public void Clear() { }

	public static DelegateList<T> CreateWithGlobalCache() { }

	public int get_Count() { }

	public void Invoke(T res) { }

	public void Remove(Action<T> action) { }

}
