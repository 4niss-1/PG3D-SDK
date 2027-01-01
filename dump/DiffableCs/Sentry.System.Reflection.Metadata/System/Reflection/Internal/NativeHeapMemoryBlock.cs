namespace System.Reflection.Internal;

internal sealed class NativeHeapMemoryBlock : AbstractMemoryBlock
{
	private sealed class DisposableData : CriticalDisposableObject
	{
		private nint _pointer; //Field offset: 0x10

		public byte* Pointer
		{
			 get { } //Length: 11
		}

		public DisposableData(int size) { }

		public byte* get_Pointer() { }

		protected override void Release() { }

	}

	private readonly DisposableData _data; //Field offset: 0x10
	private readonly int _size; //Field offset: 0x18

	public override byte* Pointer
	{
		 get { } //Length: 33
	}

	public override int Size
	{
		 get { } //Length: 4
	}

	internal NativeHeapMemoryBlock(int size) { }

	public override void Dispose() { }

	public override byte* get_Pointer() { }

	public override int get_Size() { }

}
