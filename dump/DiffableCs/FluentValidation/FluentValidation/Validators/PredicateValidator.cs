namespace FluentValidation.Validators;

public class PredicateValidator : PropertyValidator, IPropertyValidator
{
	public delegate Predicate
	{

		public Predicate(object object, nint method) { }

		public virtual bool Invoke(object instanceToValidate, object propertyValue, PropertyValidatorContext propertyValidatorContext) { }

	}

	private readonly Predicate _predicate; //Field offset: 0x18

	public PredicateValidator(Predicate predicate) { }

	protected override bool IsValid(PropertyValidatorContext context) { }

}
