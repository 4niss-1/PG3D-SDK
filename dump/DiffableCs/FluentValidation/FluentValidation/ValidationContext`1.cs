namespace FluentValidation;

public class ValidationContext`1 : IValidationContext, ICommonContext
{
	private ICommonContext _parentContext; //Field offset: 0x0
	[CompilerGenerated]
	private T <InstanceToValidate>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IDictionary<string, object> <RootContextData>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private PropertyChain <PropertyChain>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IValidatorSelector <Selector>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsChildContext>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsChildCollectionContext>k__BackingField; //Field offset: 0x0

	private object FluentValidation.ICommonContext.InstanceToValidate
	{
		 get { } //Length: 42
	}

	private ICommonContext FluentValidation.ICommonContext.ParentContext
	{
		 get { } //Length: 5
	}

	private object FluentValidation.ICommonContext.PropertyValue
	{
		 get { } //Length: 3
	}

	public T InstanceToValidate
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 18
	}

	public virtual bool IsChildCollectionContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public virtual bool IsChildContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public PropertyChain PropertyChain
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IDictionary<string, object> RootContextData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private protected set { } //Length: 13
	}

	public IValidatorSelector Selector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ValidationContext`1(T instanceToValidate) { }

	public ValidationContext`1(T instanceToValidate, PropertyChain propertyChain, IValidatorSelector validatorSelector) { }

	public ValidationContext<TNew> CloneForChildCollectionValidator(TNew instanceToValidate, bool preserveParentContext = false) { }

	public ValidationContext<TChild> CloneForChildValidator(TChild instanceToValidate, bool preserveParentContext = false, IValidatorSelector selector = null) { }

	private object FluentValidation.ICommonContext.get_InstanceToValidate() { }

	private ICommonContext FluentValidation.ICommonContext.get_ParentContext() { }

	private object FluentValidation.ICommonContext.get_PropertyValue() { }

	[CompilerGenerated]
	public T get_InstanceToValidate() { }

	[CompilerGenerated]
	public virtual bool get_IsChildCollectionContext() { }

	[CompilerGenerated]
	public virtual bool get_IsChildContext() { }

	[CompilerGenerated]
	public PropertyChain get_PropertyChain() { }

	[CompilerGenerated]
	public IDictionary<string, object> get_RootContextData() { }

	[CompilerGenerated]
	public IValidatorSelector get_Selector() { }

	public static ValidationContext<T> GetFromNonGenericContext(IValidationContext context) { }

	[CompilerGenerated]
	private void set_InstanceToValidate(T value) { }

	[CompilerGenerated]
	internal virtual void set_IsChildCollectionContext(bool value) { }

	[CompilerGenerated]
	internal virtual void set_IsChildContext(bool value) { }

	[CompilerGenerated]
	private void set_PropertyChain(PropertyChain value) { }

	[CompilerGenerated]
	private protected void set_RootContextData(IDictionary<string, object> value) { }

	[CompilerGenerated]
	private void set_Selector(IValidatorSelector value) { }

}
