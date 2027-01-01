namespace System.Security.Policy;

[ComVisible(True)]
[MonoTODO("Serialization format not compatible with .NET")]
public sealed class Evidence : ICollection, IEnumerable
{
	private class EvidenceEnumerator : IEnumerator
	{
		private IEnumerator currentEnum; //Field offset: 0x10
		private IEnumerator hostEnum; //Field offset: 0x18
		private IEnumerator assemblyEnum; //Field offset: 0x20

		public object Current
		{
			 get { } //Length: 73
		}

		public EvidenceEnumerator(IEnumerator hostenum, IEnumerator assemblyenum) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private bool _locked; //Field offset: 0x10
	private ArrayList hostEvidenceList; //Field offset: 0x18
	private ArrayList assemblyEvidenceList; //Field offset: 0x20

	[Obsolete]
	public int Count
	{
		 get { } //Length: 103
	}

	public bool IsSynchronized
	{
		 get { } //Length: 3
	}

	public object SyncRoot
	{
		 get { } //Length: 4
	}

	public Evidence() { }

	[Obsolete]
	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsSynchronized() { }

	public object get_SyncRoot() { }

	[Obsolete]
	public IEnumerator GetEnumerator() { }

}
