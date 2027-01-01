namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class RemoteScene
{
	[CompilerGenerated]
	private string <path>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <isActive>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RemoteGameObject[] <rootGameObjects>k__BackingField; //Field offset: 0x20

	[Index(1)]
	public virtual bool isActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(0)]
	public virtual string path
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(2)]
	public virtual RemoteGameObject[] rootGameObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RemoteScene() { }

	[CompilerGenerated]
	public virtual bool get_isActive() { }

	[CompilerGenerated]
	public virtual string get_path() { }

	[CompilerGenerated]
	public virtual RemoteGameObject[] get_rootGameObjects() { }

	[CompilerGenerated]
	public virtual void set_isActive(bool value) { }

	[CompilerGenerated]
	public virtual void set_path(string value) { }

	[CompilerGenerated]
	public virtual void set_rootGameObjects(RemoteGameObject[] value) { }

}
