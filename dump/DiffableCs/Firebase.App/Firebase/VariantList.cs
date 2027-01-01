namespace Firebase;

[DefaultMember("Item")]
internal class VariantList : IDisposable, IEnumerable, IEnumerable<Variant>
{
	public sealed class VariantListEnumerator : IEnumerator, IEnumerator<Variant>, IDisposable
	{
		private VariantList collectionRef; //Field offset: 0x10
		private int currentIndex; //Field offset: 0x18
		private object currentObject; //Field offset: 0x20
		private int currentSize; //Field offset: 0x28

		public Variant Current
		{
			 get { } //Length: 351
		}

		private object global::System.Collections.IEnumerator.Current
		{
			 get { } //Length: 351
		}

		public VariantListEnumerator(VariantList collection) { }

		public void Dispose() { }

		public Variant get_Current() { }

		private object global::System.Collections.IEnumerator.get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 291
	}

	public Variant Item
	{
		 get { } //Length: 394
	}

	internal VariantList(nint cPtr, bool cMemoryOwn) { }

	public VariantList() { }

	public void Add(Variant x) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public int get_Count() { }

	public Variant get_Item(int index) { }

	internal static HandleRef getCPtr(VariantList obj) { }

	private Variant getitem(int index) { }

	private IEnumerator<Variant> global::System.Collections.Generic.IEnumerable<Firebase.Variant>.GetEnumerator() { }

	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	private uint size() { }

}
