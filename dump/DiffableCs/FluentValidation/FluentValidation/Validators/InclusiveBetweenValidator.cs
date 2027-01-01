namespace FluentValidation.Validators;

public class InclusiveBetweenValidator : PropertyValidator, IPropertyValidator
{
	[CompilerGenerated]
	private readonly IComparable <From>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IComparable <To>k__BackingField; //Field offset: 0x20

	public IComparable From
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IComparable To
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InclusiveBetweenValidator(IComparable from, IComparable to) { }

	[CompilerGenerated]
	public IComparable get_From() { }

	[CompilerGenerated]
	public IComparable get_To() { }

	protected override bool IsValid(PropertyValidatorContext context) { }

}
