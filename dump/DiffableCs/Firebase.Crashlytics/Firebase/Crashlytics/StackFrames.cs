namespace Firebase.Crashlytics;

[DefaultMember("Item")]
internal class StackFrames : IDisposable, IEnumerable, IEnumerable<FirebaseCrashlyticsFrame>
{
	public sealed class StackFramesEnumerator : IEnumerator, IEnumerator<FirebaseCrashlyticsFrame>, IDisposable
	{
		private StackFrames collectionRef; //Field offset: 0x10
		private int currentIndex; //Field offset: 0x18
		private object currentObject; //Field offset: 0x20
		private int currentSize; //Field offset: 0x28

		public FirebaseCrashlyticsFrame Current
		{
			 get { } //Length: 351
		}

		private object global::System.Collections.IEnumerator.Current
		{
			 get { } //Length: 351
		}

		public StackFramesEnumerator(StackFrames collection) { }

		public void Dispose() { }

		public FirebaseCrashlyticsFrame get_Current() { }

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

	public FirebaseCrashlyticsFrame Item
	{
		 get { } //Length: 394
	}

	internal StackFrames(nint cPtr, bool cMemoryOwn) { }

	public StackFrames() { }

	public void Add(FirebaseCrashlyticsFrame x) { }

	public void Dispose() { }

	public virtual void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public int get_Count() { }

	public FirebaseCrashlyticsFrame get_Item(int index) { }

	internal static HandleRef getCPtr(StackFrames obj) { }

	private FirebaseCrashlyticsFrame getitem(int index) { }

	private IEnumerator<FirebaseCrashlyticsFrame> global::System.Collections.Generic.IEnumerable<Firebase.Crashlytics.FirebaseCrashlyticsFrame>.GetEnumerator() { }

	private IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	private uint size() { }

}
