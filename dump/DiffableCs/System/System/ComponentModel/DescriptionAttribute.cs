namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public class DescriptionAttribute : Attribute
{
	public static readonly DescriptionAttribute Default; //Field offset: 0x0
	[CompilerGenerated]
	private string <DescriptionValue>k__BackingField; //Field offset: 0x10

	public virtual string Description
	{
		 get { } //Length: 5
	}

	protected string DescriptionValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static DescriptionAttribute() { }

	public DescriptionAttribute() { }

	public DescriptionAttribute(string description) { }

	public override bool Equals(object obj) { }

	public virtual string get_Description() { }

	[CompilerGenerated]
	protected string get_DescriptionValue() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

	[CompilerGenerated]
	protected void set_DescriptionValue(string value) { }

}
