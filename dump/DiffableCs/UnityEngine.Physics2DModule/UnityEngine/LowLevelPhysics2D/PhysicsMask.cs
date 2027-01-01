namespace UnityEngine.LowLevelPhysics2D;

public struct PhysicsMask : IEnumerable<int>, IEnumerable
{
	public struct SetBitIterator : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int m_BitIndex; //Field offset: 0x0
		private ulong bitMask; //Field offset: 0x8

		private int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[IsReadOnly]
			 get { } //Length: 3
		}

		private object System.Collections.IEnumerator.Current
		{
			[IsReadOnly]
			 get { } //Length: 32
		}

		public SetBitIterator(PhysicsMask bitMask) { }

		public IEnumerator<int> GetEnumerator() { }

		[IsReadOnly]
		private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[IsReadOnly]
		private object System.Collections.IEnumerator.get_Current() { }

		private bool System.Collections.IEnumerator.MoveNext() { }

		private void System.Collections.IEnumerator.Reset() { }

		[IsReadOnly]
		private void System.IDisposable.Dispose() { }

	}

	public static readonly PhysicsMask None; //Field offset: 0x0
	public static readonly PhysicsMask One; //Field offset: 0x8
	public static readonly PhysicsMask All; //Field offset: 0x10
	public ulong bitMask; //Field offset: 0x0

	private static PhysicsMask() { }

	[IsReadOnly]
	public IEnumerator<int> GetEnumerator() { }

	public static ulong op_Implicit(PhysicsMask bitMask) { }

	[IsReadOnly]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[IsReadOnly]
	public override string ToString() { }

}
