namespace FluentValidation.Internal;

public class MessageBuilderContext : ICommonContext
{
	private PropertyValidatorContext _innerContext; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPropertyValidator <PropertyValidator>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IStringSource <ErrorSource>k__BackingField; //Field offset: 0x20

	public IStringSource ErrorSource
	{
		[CompilerGenerated]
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

	public MessageFormatter MessageFormatter
	{
		 get { } //Length: 29
	}

	public IValidationContext ParentContext
	{
		 get { } //Length: 27
	}

	public object PropertyValue
	{
		 get { } //Length: 74
	}

	public MessageBuilderContext(PropertyValidatorContext innerContext, IStringSource errorSource, IPropertyValidator propertyValidator) { }

	private ICommonContext FluentValidation.ICommonContext.get_ParentContext() { }

	[CompilerGenerated]
	public IStringSource get_ErrorSource() { }

	public object get_InstanceToValidate() { }

	public MessageFormatter get_MessageFormatter() { }

	public IValidationContext get_ParentContext() { }

	public object get_PropertyValue() { }

	public string GetDefaultMessage() { }

}
