namespace FluentValidation.Validators;

public class LengthValidator : PropertyValidator, IPropertyValidator
{
	[CompilerGenerated]
	private readonly int <Min>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <Max>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Func<object, int> <MinFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Func<object, int> <MaxFunc>k__BackingField; //Field offset: 0x28

	public int Max
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Func<object, int> MaxFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Min
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Func<object, int> MinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public int get_Max() { }

	[CompilerGenerated]
	public Func<object, int> get_MaxFunc() { }

	[CompilerGenerated]
	public int get_Min() { }

	[CompilerGenerated]
	public Func<object, int> get_MinFunc() { }

	protected override bool IsValid(PropertyValidatorContext context) { }

}
