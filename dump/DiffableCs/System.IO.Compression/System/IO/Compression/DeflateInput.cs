namespace System.IO.Compression;

internal sealed class DeflateInput
{
	[IsReadOnly]
	internal struct InputState
	{
		internal readonly int _count; //Field offset: 0x0
		internal readonly int _startIndex; //Field offset: 0x4

		internal InputState(int count, int startIndex) { }

	}

	[CompilerGenerated]
	private byte[] <Buffer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <StartIndex>k__BackingField; //Field offset: 0x1C

	internal byte[] Buffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal int StartIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DeflateInput() { }

	internal void ConsumeBytes(int n) { }

	internal InputState DumpState() { }

	[CompilerGenerated]
	internal byte[] get_Buffer() { }

	[CompilerGenerated]
	internal int get_Count() { }

	[CompilerGenerated]
	internal int get_StartIndex() { }

	internal void RestoreState(InputState state) { }

	[CompilerGenerated]
	internal void set_Buffer(byte[] value) { }

	[CompilerGenerated]
	internal void set_Count(int value) { }

	[CompilerGenerated]
	internal void set_StartIndex(int value) { }

}
