namespace FluentValidation.Validators;

public abstract class PropertyValidator : IPropertyValidator
{
	[CompilerGenerated]
	private struct <IsValidAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public PropertyValidator <>4__this; //Field offset: 0x20
		public PropertyValidatorContext context; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ValidateAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable<ValidationFailure>> <>t__builder; //Field offset: 0x8
		public PropertyValidator <>4__this; //Field offset: 0x20
		public PropertyValidatorContext context; //Field offset: 0x28
		public CancellationToken cancellation; //Field offset: 0x30
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly PropertyValidatorOptions <Options>k__BackingField; //Field offset: 0x10

	public PropertyValidatorOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected PropertyValidator(IStringSource errorMessageSource) { }

	protected PropertyValidator(string errorMessage) { }

	[CompilerGenerated]
	private string <.ctor>b__3_0(ICommonContext ctx) { }

	protected virtual ValidationFailure CreateValidationError(PropertyValidatorContext context) { }

	[CompilerGenerated]
	public PropertyValidatorOptions get_Options() { }

	protected abstract bool IsValid(PropertyValidatorContext context) { }

	[AsyncStateMachine(typeof(<IsValidAsync>d__9))]
	protected virtual Task<bool> IsValidAsync(PropertyValidatorContext context, CancellationToken cancellation) { }

	protected virtual void PrepareMessageFormatterForValidationError(PropertyValidatorContext context) { }

	public virtual bool ShouldValidateAsynchronously(IValidationContext context) { }

	public virtual IEnumerable<ValidationFailure> Validate(PropertyValidatorContext context) { }

	[AsyncStateMachine(typeof(<ValidateAsync>d__6))]
	public virtual Task<IEnumerable<ValidationFailure>> ValidateAsync(PropertyValidatorContext context, CancellationToken cancellation) { }

}
