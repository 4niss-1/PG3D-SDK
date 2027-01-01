namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class ContextMenuGameObjectRes : BaseResponse
{
	[CompilerGenerated]
	private RemoteGameObject <newGameObject>k__BackingField; //Field offset: 0x18

	[Index(1)]
	public virtual RemoteGameObject newGameObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ContextMenuGameObjectRes() { }

	[CompilerGenerated]
	public virtual RemoteGameObject get_newGameObject() { }

	[CompilerGenerated]
	public virtual void set_newGameObject(RemoteGameObject value) { }

}
