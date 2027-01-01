namespace FluentValidation.Validators;

public class ChildValidatorAdaptor`2 : NoopPropertyValidator
{
	[CompilerGenerated]
	private struct <ValidateAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable<ValidationFailure>> <>t__builder; //Field offset: 0x0
		public ChildValidatorAdaptor<T, TProperty> <>4__this; //Field offset: 0x0
		public PropertyValidatorContext context; //Field offset: 0x0
		public CancellationToken cancellation; //Field offset: 0x0
		private object <originalIndex>5__2; //Field offset: 0x0
		private object <currentIndex>5__3; //Field offset: 0x0
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x0
		private TaskAwaiter<ValidationResult> <>u__2; //Field offset: 0x0

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Func<ICommonContext, IValidator<TProperty>> _validatorProvider; //Field offset: 0x0
	private readonly IValidator<TProperty> _validator; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Type <ValidatorType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string[] <RuleSets>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <PassThroughParentContext>k__BackingField; //Field offset: 0x0

	internal bool PassThroughParentContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string[] RuleSets
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ChildValidatorAdaptor`2(IValidator<TProperty> validator, Type validatorType) { }

	protected IValidationContext CreateNewValidationContextForChildValidator(object instanceToValidate, PropertyValidatorContext context) { }

	[CompilerGenerated]
	internal bool get_PassThroughParentContext() { }

	[CompilerGenerated]
	public string[] get_RuleSets() { }

	public virtual IValidator<TProperty> GetValidator(PropertyValidatorContext context) { }

	private void HandleCollectionIndex(PropertyValidatorContext context, out object originalIndex, out object index) { }

	private void ResetCollectionIndex(PropertyValidatorContext context, object originalIndex, object index) { }

	[CompilerGenerated]
	public void set_RuleSets(string[] value) { }

	public override bool ShouldValidateAsynchronously(IValidationContext context) { }

	public override IEnumerable<ValidationFailure> Validate(PropertyValidatorContext context) { }

	[AsyncStateMachine(typeof(<ValidateAsync>d__16))]
	public override Task<IEnumerable<ValidationFailure>> ValidateAsync(PropertyValidatorContext context, CancellationToken cancellation) { }

}
