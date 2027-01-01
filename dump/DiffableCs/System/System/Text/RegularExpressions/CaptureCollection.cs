namespace System.Text.RegularExpressions;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(System.Text.RegularExpressions.CollectionDebuggerProxy`1<System.Text.RegularExpressions.Capture>))]
[DefaultMember("Item")]
public class CaptureCollection : IList<Capture>, ICollection<Capture>, IEnumerable<Capture>, IEnumerable, IReadOnlyList<Capture>, IReadOnlyCollection<Capture>, IList, ICollection
{
	private sealed class Enumerator : IEnumerator<Capture>, IDisposable, IEnumerator
	{
		private readonly CaptureCollection _collection; //Field offset: 0x10
		private int _index; //Field offset: 0x18

		public Capture Current
		{
			 get { } //Length: 133
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 133
		}

		internal Enumerator(CaptureCollection collection) { }

		public Capture get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private readonly Group _group; //Field offset: 0x10
	private readonly int _capcount; //Field offset: 0x18
	private Capture[] _captures; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 4
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public bool IsSynchronized
	{
		 get { } //Length: 3
	}

	public Capture Item
	{
		 get { } //Length: 8
	}

	public object SyncRoot
	{
		 get { } //Length: 5
	}

	private Capture System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.Item
	{
		 get { } //Length: 8
		 set { } //Length: 78
	}

	private bool System.Collections.IList.IsFixedSize
	{
		 get { } //Length: 3
	}

	private object System.Collections.IList.Item
	{
		 get { } //Length: 8
		 set { } //Length: 78
	}

	internal CaptureCollection(Group group) { }

	internal CaptureCollection() { }

	public void CopyTo(Array array, int arrayIndex) { }

	public void CopyTo(Capture[] array, int arrayIndex) { }

	internal void ForceInitialized() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public Capture get_Item(int i) { }

	public object get_SyncRoot() { }

	private Capture GetCapture(int i) { }

	public IEnumerator GetEnumerator() { }

	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Add(Capture item) { }

	private void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Clear() { }

	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Contains(Capture item) { }

	private bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Capture>.Remove(Capture item) { }

	private IEnumerator<Capture> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Capture>.GetEnumerator() { }

	private Capture System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.get_Item(int index) { }

	private int System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.IndexOf(Capture item) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.Insert(int index, Capture item) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<System.Text.RegularExpressions.Capture>.set_Item(int index, Capture value) { }

	private int System.Collections.IList.Add(object value) { }

	private void System.Collections.IList.Clear() { }

	private bool System.Collections.IList.Contains(object value) { }

	private bool System.Collections.IList.get_IsFixedSize() { }

	private object System.Collections.IList.get_Item(int index) { }

	private int System.Collections.IList.IndexOf(object value) { }

	private void System.Collections.IList.Insert(int index, object value) { }

	private void System.Collections.IList.Remove(object value) { }

	private void System.Collections.IList.RemoveAt(int index) { }

	private void System.Collections.IList.set_Item(int index, object value) { }

}
