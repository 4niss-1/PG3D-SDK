namespace FluentValidation.Validators;

public class NullValidator : PropertyValidator, IPropertyValidator
{

	public NullValidator() { }

	protected override bool IsValid(PropertyValidatorContext context) { }

}
