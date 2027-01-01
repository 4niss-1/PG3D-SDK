namespace FluentValidation.Validators;

public class EmptyValidator : PropertyValidator, IPropertyValidator
{
	private readonly object _defaultValueForType; //Field offset: 0x18

	public EmptyValidator(object defaultValueForType) { }

	protected override bool IsValid(PropertyValidatorContext context) { }

}
