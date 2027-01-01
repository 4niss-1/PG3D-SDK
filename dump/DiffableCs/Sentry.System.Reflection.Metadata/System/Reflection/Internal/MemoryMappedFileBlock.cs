namespace System.Reflection.Internal;

internal sealed class MemoryMappedFileBlock : AbstractMemoryBlock
{
	private sealed class DisposableData : CriticalDisposableObject
	{
		private IDisposable _accessor; //Field offset: 0x10
		private SafeBuffer _safeBuffer; //Field offset: 0x18
		private byte* _pointer; //Field offset: 0x20

		public byte* Pointer
		{
			 get { } //Length: 5
		}

		public DisposableData(IDisposable accessor, SafeBuffer safeBuffer, long offset) { }

		public byte* get_Pointer() { }

		protected override void Release() { }

	}

	private readonly DisposableData _data; //Field offset: 0x10
	private readonly int _size; //Field offset: 0x18

	public override byte* Pointer
	{
		 get { } //Length: 27
	}

	public override int Size
	{
		 get { } //Length: 4
	}

	[NullableContext(1)]
	internal MemoryMappedFileBlock(IDisposable accessor, SafeBuffer safeBuffer, long offset, int size) { }

	public override void Dispose() { }

	public override byte* get_Pointer() { }

	public override int get_Size() { }

}
