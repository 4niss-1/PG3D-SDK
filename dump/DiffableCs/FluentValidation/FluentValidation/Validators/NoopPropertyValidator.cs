namespace FluentValidation.Validators;

public abstract class NoopPropertyValidator : IPropertyValidator
{
	[CompilerGenerated]
	private readonly PropertyValidatorOptions <Options>k__BackingField; //Field offset: 0x10

	public PropertyValidatorOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected NoopPropertyValidator() { }

	[CompilerGenerated]
	public PropertyValidatorOptions get_Options() { }

	public virtual bool ShouldValidateAsynchronously(IValidationContext context) { }

	public abstract IEnumerable<ValidationFailure> Validate(PropertyValidatorContext context) { }

	public virtual Task<IEnumerable<ValidationFailure>> ValidateAsync(PropertyValidatorContext context, CancellationToken cancellation) { }

}
