namespace FluentValidation.Validators;

public class CustomValidator`1 : PropertyValidator
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public Action<T, CustomContext> action; //Field offset: 0x0

		public <>c__DisplayClass3_0() { }

		internal Task <.ctor>b__0(T x, CustomContext ctx, CancellationToken cancel) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		public T x; //Field offset: 0x0
		public CustomContext ctx; //Field offset: 0x0
		public <>c__DisplayClass3_0<T> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass3_1() { }

		internal void <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private struct <ValidateAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IEnumerable<ValidationFailure>> <>t__builder; //Field offset: 0x0
		public PropertyValidatorContext context; //Field offset: 0x0
		public CustomValidator<T> <>4__this; //Field offset: 0x0
		public CancellationToken cancellation; //Field offset: 0x0
		private CustomContext <customContext>5__2; //Field offset: 0x0
		private TaskAwaiter <>u__1; //Field offset: 0x0

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Action<T, CustomContext> _action; //Field offset: 0x0
	private Func<T, CustomContext, CancellationToken, Task> _asyncAction; //Field offset: 0x0
	private readonly bool _isAsync; //Field offset: 0x0

	public CustomValidator`1(Action<T, CustomContext> action) { }

	protected override bool IsValid(PropertyValidatorContext context) { }

	public override bool ShouldValidateAsynchronously(IValidationContext context) { }

	public override IEnumerable<ValidationFailure> Validate(PropertyValidatorContext context) { }

	[AsyncStateMachine(typeof(<ValidateAsync>d__6))]
	public override Task<IEnumerable<ValidationFailure>> ValidateAsync(PropertyValidatorContext context, CancellationToken cancellation) { }

}
