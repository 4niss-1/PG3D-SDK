namespace Mono;

[DefaultMember("Item")]
internal struct SafeGPtrArrayHandle : IDisposable
{
	private RuntimeGPtrArrayHandle handle; //Field offset: 0x0

	internal nint Item
	{
		 get { } //Length: 8
	}

	internal int Length
	{
		 get { } //Length: 25
	}

	internal SafeGPtrArrayHandle(nint ptr) { }

	public void Dispose() { }

	internal nint get_Item(int i) { }

	internal int get_Length() { }

}
