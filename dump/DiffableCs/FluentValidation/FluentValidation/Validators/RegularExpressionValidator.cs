namespace FluentValidation.Validators;

public class RegularExpressionValidator : PropertyValidator, IPropertyValidator
{
	private readonly Func<object, Regex> _regexFunc; //Field offset: 0x18

	protected override bool IsValid(PropertyValidatorContext context) { }

}
