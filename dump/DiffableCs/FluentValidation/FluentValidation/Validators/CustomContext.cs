namespace FluentValidation.Validators;

public class CustomContext : ICommonContext
{
	private PropertyValidatorContext _context; //Field offset: 0x10
	private List<ValidationFailure> _failures; //Field offset: 0x18

	internal IEnumerable<ValidationFailure> Failures
	{
		 get { } //Length: 5
	}

	private ICommonContext FluentValidation.ICommonContext.ParentContext
	{
		 get { } //Length: 27
	}

	public object InstanceToValidate
	{
		 get { } //Length: 76
	}

	public IValidationContext ParentContext
	{
		 get { } //Length: 27
	}

	public string PropertyName
	{
		 get { } //Length: 27
	}

	public object PropertyValue
	{
		 get { } //Length: 74
	}

	public CustomContext(PropertyValidatorContext context) { }

	public void AddFailure(string propertyName, string errorMessage) { }

	public void AddFailure(string errorMessage) { }

	public void AddFailure(ValidationFailure failure) { }

	private ICommonContext FluentValidation.ICommonContext.get_ParentContext() { }

	internal IEnumerable<ValidationFailure> get_Failures() { }

	public object get_InstanceToValidate() { }

	public IValidationContext get_ParentContext() { }

	public string get_PropertyName() { }

	public object get_PropertyValue() { }

}
