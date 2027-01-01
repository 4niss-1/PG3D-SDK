namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class RemoteField
{
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <type>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <value>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <isPublic>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <isEdited>k__BackingField; //Field offset: 0x29

	[IgnoreFormat]
	public virtual bool isEdited
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(3)]
	public virtual bool isPublic
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	[Index(1)]
	public virtual string type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(2)]
	public virtual string value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RemoteField() { }

	[CompilerGenerated]
	public virtual bool get_isEdited() { }

	[CompilerGenerated]
	public virtual bool get_isPublic() { }

	[CompilerGenerated]
	public virtual string get_name() { }

	[CompilerGenerated]
	public virtual string get_type() { }

	[CompilerGenerated]
	public virtual string get_value() { }

	[CompilerGenerated]
	public virtual void set_isEdited(bool value) { }

	[CompilerGenerated]
	public virtual void set_isPublic(bool value) { }

	[CompilerGenerated]
	public virtual void set_name(string value) { }

	[CompilerGenerated]
	public virtual void set_type(string value) { }

	[CompilerGenerated]
	public virtual void set_value(string value) { }

}
