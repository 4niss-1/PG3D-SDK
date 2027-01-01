namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class RefreshGameObjectRes : BaseResponse
{
	[CompilerGenerated]
	private RemoteGameObject <gameObject>k__BackingField; //Field offset: 0x18

	[Index(1)]
	public virtual RemoteGameObject gameObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RefreshGameObjectRes() { }

	[CompilerGenerated]
	public virtual RemoteGameObject get_gameObject() { }

	[CompilerGenerated]
	public virtual void set_gameObject(RemoteGameObject value) { }

}
