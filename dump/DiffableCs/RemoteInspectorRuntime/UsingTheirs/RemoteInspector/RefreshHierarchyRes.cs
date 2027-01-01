namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class RefreshHierarchyRes : BaseResponse
{
	[CompilerGenerated]
	private RemoteScene[] <scenes>k__BackingField; //Field offset: 0x18

	[Index(1)]
	public virtual RemoteScene[] scenes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RefreshHierarchyRes() { }

	[CompilerGenerated]
	public virtual RemoteScene[] get_scenes() { }

	[CompilerGenerated]
	public virtual void set_scenes(RemoteScene[] value) { }

}
