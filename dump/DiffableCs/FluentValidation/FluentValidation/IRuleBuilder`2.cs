namespace FluentValidation;

public interface IRuleBuilder`2
{

	public IRuleBuilderOptions<T, TProperty> SetValidator(IPropertyValidator validator) { }

	public IRuleBuilderOptions<T, TProperty> SetValidator(IValidator<TProperty> validator, string[] ruleSets) { }

}
