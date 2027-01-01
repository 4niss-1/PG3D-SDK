namespace UnityEngine.InputSystem.Utilities;

[DefaultMember("Item")]
public struct ReadOnlyArray`1 : IReadOnlyList<TValue>, IEnumerable<TValue>, IEnumerable, IReadOnlyCollection<TValue>
{
	public struct Enumerator : IEnumerator<TValue>, IEnumerator, IDisposable
	{
		private readonly TValue[] m_Array; //Field offset: 0x0
		private readonly int m_IndexStart; //Field offset: 0x0
		private readonly int m_IndexEnd; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 207
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 181
		}

		internal Enumerator(TValue[] array, int index, int length) { }

		public void Dispose() { }

		public TValue get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	internal TValue[] m_Array; //Field offset: 0x0
	internal int m_StartIndex; //Field offset: 0x0
	internal int m_Length; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public TValue Item
	{
		 get { } //Length: 175
	}

	public ReadOnlyArray`1(TValue[] array) { }

	public ReadOnlyArray`1(TValue[] array, int index, int length) { }

	public int get_Count() { }

	public TValue get_Item(int index) { }

	public Enumerator<TValue> GetEnumerator() { }

	public int IndexOf(Predicate<TValue> predicate) { }

	public static ReadOnlyArray<TValue> op_Implicit(TValue[] array) { }

	private IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public TValue[] ToArray() { }

}
