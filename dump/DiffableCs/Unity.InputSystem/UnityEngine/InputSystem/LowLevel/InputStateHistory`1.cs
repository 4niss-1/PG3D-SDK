namespace UnityEngine.InputSystem.LowLevel;

[DefaultMember("Item")]
public class InputStateHistory`1 : InputStateHistory, IReadOnlyList<Record<TValue>>, IEnumerable<Record<TValue>>, IEnumerable, IReadOnlyCollection<Record<TValue>>
{
	private struct Enumerator : IEnumerator<Record<TValue>>, IEnumerator, IDisposable
	{
		private readonly InputStateHistory<TValue> m_History; //Field offset: 0x0
		private int m_Index; //Field offset: 0x0

		public Record<TValue> Current
		{
			 get { } //Length: 109
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 190
		}

		public Enumerator(InputStateHistory<TValue> history) { }

		public void Dispose() { }

		public Record<TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public struct Record : IEquatable<Record<TValue>>
	{
		private readonly InputStateHistory<TValue> m_Owner; //Field offset: 0x0
		private readonly int m_IndexPlusOne; //Field offset: 0x0
		private uint m_Version; //Field offset: 0x0

		public InputControl<TValue> control
		{
			 get { } //Length: 580
		}

		internal RecordHeader* header
		{
			 get { } //Length: 70
		}

		public int index
		{
			 get { } //Length: 123
		}

		public Record<TValue> next
		{
			 get { } //Length: 312
		}

		public InputStateHistory<TValue> owner
		{
			 get { } //Length: 4
		}

		public Record<TValue> previous
		{
			 get { } //Length: 308
		}

		internal int recordIndex
		{
			 get { } //Length: 6
		}

		public double time
		{
			 get { } //Length: 155
		}

		public bool valid
		{
			 get { } //Length: 138
		}

		internal Record(InputStateHistory<TValue> owner, int index) { }

		internal Record(InputStateHistory<TValue> owner, int index, RecordHeader* header) { }

		private void CheckValid() { }

		public void CopyFrom(Record<TValue> record) { }

		public override bool Equals(object obj) { }

		public bool Equals(Record<TValue> other) { }

		public InputControl<TValue> get_control() { }

		internal RecordHeader* get_header() { }

		public int get_index() { }

		public Record<TValue> get_next() { }

		public InputStateHistory<TValue> get_owner() { }

		public Record<TValue> get_previous() { }

		internal int get_recordIndex() { }

		public double get_time() { }

		public bool get_valid() { }

		public override int GetHashCode() { }

		public void* GetUnsafeExtraMemoryPtr() { }

		internal void* GetUnsafeExtraMemoryPtrUnchecked() { }

		public void* GetUnsafeMemoryPtr() { }

		internal void* GetUnsafeMemoryPtrUnchecked() { }

		public TValue ReadValue() { }

		public override string ToString() { }

	}


	public Record<TValue> Item
	{
		 get { } //Length: 297
		 set { } //Length: 377
	}

	public InputStateHistory`1(Nullable<int> maxStateSizeInBytes = null) { }

	public InputStateHistory`1(InputControl<TValue> control) { }

	public InputStateHistory`1(string path) { }

	public Record<TValue> AddRecord(Record<TValue> record) { }

	protected override void Finalize() { }

	public Record<TValue> get_Item(int index) { }

	public IEnumerator<Record<TValue>> GetEnumerator() { }

	public Record<TValue> RecordStateChange(InputControl<TValue> control, TValue value, double time = -1) { }

	public void set_Item(int index, Record<TValue> value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
