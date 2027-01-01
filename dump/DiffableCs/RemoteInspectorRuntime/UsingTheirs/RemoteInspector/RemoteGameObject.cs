namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class RemoteGameObject
{
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <instanceId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <active>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private RemoteComponent[] <components>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <parentInstanceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <pendingChildCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private List<RemoteGameObject> <childGameObjects>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private RemoteGameObject <parent>k__BackingField; //Field offset: 0x38

	[Index(2)]
	public virtual bool active
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(6)]
	public virtual List<RemoteGameObject> childGameObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(3)]
	public virtual RemoteComponent[] components
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(1)]
	public virtual int instanceId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(0)]
	public virtual string name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[IgnoreFormat]
	public virtual RemoteGameObject parent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(4)]
	public virtual int parentInstanceId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(5)]
	public virtual int pendingChildCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RemoteGameObject() { }

	[CompilerGenerated]
	public virtual bool get_active() { }

	[CompilerGenerated]
	public virtual List<RemoteGameObject> get_childGameObjects() { }

	[CompilerGenerated]
	public virtual RemoteComponent[] get_components() { }

	[CompilerGenerated]
	public virtual int get_instanceId() { }

	[CompilerGenerated]
	public virtual string get_name() { }

	[CompilerGenerated]
	public virtual RemoteGameObject get_parent() { }

	[CompilerGenerated]
	public virtual int get_parentInstanceId() { }

	[CompilerGenerated]
	public virtual int get_pendingChildCount() { }

	[CompilerGenerated]
	public virtual void set_active(bool value) { }

	[CompilerGenerated]
	public virtual void set_childGameObjects(List<RemoteGameObject> value) { }

	[CompilerGenerated]
	public virtual void set_components(RemoteComponent[] value) { }

	[CompilerGenerated]
	public virtual void set_instanceId(int value) { }

	[CompilerGenerated]
	public virtual void set_name(string value) { }

	[CompilerGenerated]
	public virtual void set_parent(RemoteGameObject value) { }

	[CompilerGenerated]
	public virtual void set_parentInstanceId(int value) { }

	[CompilerGenerated]
	public virtual void set_pendingChildCount(int value) { }

}
