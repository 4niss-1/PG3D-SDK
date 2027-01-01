namespace Firebase;

[DefaultMember("Item")]
internal class VariantVariantMap : IDisposable, IDictionary<Variant, Variant>, ICollection<KeyValuePair<Variant, Variant>>, IEnumerable<KeyValuePair<Variant, Variant>>, IEnumerable
{
	public sealed class VariantVariantMapEnumerator : IEnumerator, IEnumerator<KeyValuePair<Variant, Variant>>, IDisposable
	{
		private VariantVariantMap collectionRef; //Field offset: 0x10
		private IList<Variant> keyCollection; //Field offset: 0x18
		private int currentIndex; //Field offset: 0x20
		private object currentObject; //Field offset: 0x28
		private int currentSize; //Field offset: 0x30

		public KeyValuePair<Variant, Variant> Current
		{
			 get { } //Length: 357
		}

		private object global::System.Collections.IEnumerator.Current
		{
			 get { } //Length: 84
		}

		public VariantVariantMapEnumerator(VariantVariantMap collection) { }

		public void Dispose() { }

		public KeyValuePair<Variant, Variant> get_Current() { }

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

	public bool IsReadOnly
	{
		 get { } //Length: 5
	}

	public Variant Item
	{
		 get { } //Length: 464
		 set { } //Length: 445
	}

	public ICollection<Variant> Keys
	{
		 get { } //Length: 1245
	}

	public ICollection<Variant> Values
	{
		 get { } //Length: 840
	}

	internal VariantVariantMap(nint cPtr, bool cMemoryOwn) { }

	public void Add(Variant key, Variant value) { }

	public void Add(KeyValuePair<Variant, Variant> item) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<Variant, Variant> item) { }

	public bool ContainsKey(Variant key) { }

	public void CopyTo(KeyValuePair<Variant, Variant>[] array, int arrayIndex) { }

	private nint create_iterator_begin() { }

	private void destroy_iterator(nint swigiterator) { }

	public virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	protected override void Finalize() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public Variant get_Item(Variant key) { }

	public ICollection<Variant> get_Keys() { }

	private Variant get_next_key(nint swigiterator) { }

	public ICollection<Variant> get_Values() { }

	public VariantVariantMapEnumerator GetEnumerator() { }

	private Variant getitem(Variant key) { }

	private IEnumerator<KeyValuePair<Variant, Variant>> global::System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Firebase.Variant,Firebase.Variant>>.GetEnumerator() { }

	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	public bool Remove(KeyValuePair<Variant, Variant> item) { }

	public bool Remove(Variant key) { }

	public void set_Item(Variant key, Variant value) { }

	private void setitem(Variant key, Variant x) { }

	private uint size() { }

	public bool TryGetValue(Variant key, out Variant value) { }

}
