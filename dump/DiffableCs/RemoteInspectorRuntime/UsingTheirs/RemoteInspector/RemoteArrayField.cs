namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class RemoteArrayField
{
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <elementType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<string> <value>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <isPublic>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <isEdited>k__BackingField; //Field offset: 0x29

	[Index(1)]
	public virtual string elementType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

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

	[Index(2)]
	public virtual List<string> value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RemoteArrayField() { }

	[CompilerGenerated]
	public virtual string get_elementType() { }

	[CompilerGenerated]
	public virtual bool get_isEdited() { }

	[CompilerGenerated]
	public virtual bool get_isPublic() { }

	[CompilerGenerated]
	public virtual string get_name() { }

	[CompilerGenerated]
	public virtual List<string> get_value() { }

	[CompilerGenerated]
	public virtual void set_elementType(string value) { }

	[CompilerGenerated]
	public virtual void set_isEdited(bool value) { }

	[CompilerGenerated]
	public virtual void set_isPublic(bool value) { }

	[CompilerGenerated]
	public virtual void set_name(string value) { }

	[CompilerGenerated]
	public virtual void set_value(List<string> value) { }

}
