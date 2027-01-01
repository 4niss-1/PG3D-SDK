namespace System.Collections.Generic;

internal sealed class LowLevelListWithIList`1 : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private LowLevelListWithIList<T> _list; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private T _current; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 123
		}

		internal Enumerator(LowLevelListWithIList<T> list) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private bool MoveNextRare() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}


	private bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		 get { } //Length: 3
	}

	public LowLevelListWithIList`1() { }

	public LowLevelListWithIList`1(int capacity) { }

	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
