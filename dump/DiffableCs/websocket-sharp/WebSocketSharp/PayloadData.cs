namespace WebSocketSharp;

internal class PayloadData : IEnumerable<byte>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__0 : IEnumerator<byte>, IEnumerator, IDisposable
	{
		private byte <>2__current; //Field offset: 0x10
		private int <>1__state; //Field offset: 0x14
		public PayloadData <>4__this; //Field offset: 0x18
		public byte <b>5__1; //Field offset: 0x20
		public byte[] <>7__wrap3; //Field offset: 0x28
		public int <>7__wrap4; //Field offset: 0x30

		private byte System.Collections.Generic.IEnumerator<System.Byte>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 7
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 34
		}

		[DebuggerHidden]
		public <GetEnumerator>d__0(int <>1__state) { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private byte System.Collections.Generic.IEnumerator<System.Byte>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public static readonly PayloadData Empty; //Field offset: 0x0
	public static readonly ulong MaxLength; //Field offset: 0x8
	private byte[] _data; //Field offset: 0x10
	private long _extDataLength; //Field offset: 0x18
	private long _length; //Field offset: 0x20

	public byte[] ApplicationData
	{
		 get { } //Length: 162
	}

	internal bool IncludesReservedCloseStatusCode
	{
		 get { } //Length: 405
	}

	public ulong Length
	{
		 get { } //Length: 7
	}

	private static PayloadData() { }

	internal PayloadData() { }

	internal PayloadData(byte[] data) { }

	internal PayloadData(byte[] data, long length) { }

	public byte[] get_ApplicationData() { }

	internal bool get_IncludesReservedCloseStatusCode() { }

	public ulong get_Length() { }

	public IEnumerator<byte> GetEnumerator() { }

	internal void Mask(byte[] key) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public byte[] ToArray() { }

	public override string ToString() { }

}
