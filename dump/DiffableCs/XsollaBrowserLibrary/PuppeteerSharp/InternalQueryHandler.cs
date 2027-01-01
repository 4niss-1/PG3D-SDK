namespace PuppeteerSharp;

internal class InternalQueryHandler
{
	[CompilerGenerated]
	private Func<IElementHandle, string, Task<IElementHandle>> <QueryOne>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Func<IElementHandle, string, WaitForSelectorOptions, Task<IElementHandle>> <WaitFor>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Func<IElementHandle, string, Task<IElementHandle[]>> <QueryAll>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Func<IElementHandle, string, Task<IJSHandle>> <QueryAllArray>k__BackingField; //Field offset: 0x28

	public Func<IElementHandle, string, Task<IElementHandle[]>> QueryAll
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Func<IElementHandle, string, Task<IJSHandle>> QueryAllArray
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Func<IElementHandle, string, Task<IElementHandle>> QueryOne
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Func<IElementHandle, string, WaitForSelectorOptions, Task<IElementHandle>> WaitFor
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InternalQueryHandler() { }

	[CompilerGenerated]
	public void set_QueryAll(Func<IElementHandle, string, Task<IElementHandle[]>> value) { }

	[CompilerGenerated]
	public void set_QueryAllArray(Func<IElementHandle, string, Task<IJSHandle>> value) { }

	[CompilerGenerated]
	public void set_QueryOne(Func<IElementHandle, string, Task<IElementHandle>> value) { }

	[CompilerGenerated]
	public void set_WaitFor(Func<IElementHandle, string, WaitForSelectorOptions, Task<IElementHandle>> value) { }

}
