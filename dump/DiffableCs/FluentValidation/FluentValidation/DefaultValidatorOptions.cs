namespace FluentValidation;

[Extension]
public static class DefaultValidatorOptions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0`2
	{
		public string overridePropertyName; //Field offset: 0x0

		public <>c__DisplayClass18_0`2() { }

		internal void <WithName>b__0(PropertyRule config) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0`2
	{
		public Func<T, string> nameProvider; //Field offset: 0x0
		public Func<ICommonContext, string> <>9__1; //Field offset: 0x0

		public <>c__DisplayClass19_0`2() { }

		internal void <WithName>b__0(PropertyRule config) { }

		internal string <WithName>b__1(ICommonContext ctx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0`2
	{
		public string errorMessage; //Field offset: 0x0

		public <>c__DisplayClass4_0`2() { }

		internal void <WithMessage>b__0(PropertyRule config) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0`2
	{
		public Func<T, string> messageProvider; //Field offset: 0x0
		public Func<ICommonContext, string> <>9__1; //Field offset: 0x0

		public <>c__DisplayClass5_0`2() { }

		internal void <WithMessage>b__0(PropertyRule config) { }

		internal string <WithMessage>b__1(ICommonContext ctx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0`2
	{
		public Func<T, TProperty, string> messageProvider; //Field offset: 0x0
		public Func<ICommonContext, string> <>9__1; //Field offset: 0x0

		public <>c__DisplayClass6_0`2() { }

		internal void <WithMessage>b__0(PropertyRule config) { }

		internal string <WithMessage>b__1(ICommonContext context) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0`2
	{
		public Func<T, bool> predicate; //Field offset: 0x0

		public <>c__DisplayClass8_0`2() { }

		internal bool <When>b__0(T x, ValidationContext<T> ctx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0`2
	{
		public Func<T, ValidationContext<T>, bool> predicate; //Field offset: 0x0
		public ApplyConditionTo applyConditionTo; //Field offset: 0x0
		public Func<PropertyValidatorContext, bool> <>9__1; //Field offset: 0x0

		public <>c__DisplayClass9_0`2() { }

		internal void <When>b__0(PropertyRule config) { }

		internal bool <When>b__1(PropertyValidatorContext ctx) { }

	}


	[Extension]
	public static IRuleBuilderOptions<T, TProperty> When(IRuleBuilderOptions<T, TProperty> rule, Func<T, bool> predicate, ApplyConditionTo applyConditionTo = 0) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> When(IRuleBuilderOptions<T, TProperty> rule, Func<T, ValidationContext<T>, bool> predicate, ApplyConditionTo applyConditionTo = 0) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> WithMessage(IRuleBuilderOptions<T, TProperty> rule, string errorMessage) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> WithMessage(IRuleBuilderOptions<T, TProperty> rule, Func<T, string> messageProvider) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> WithMessage(IRuleBuilderOptions<T, TProperty> rule, Func<T, TProperty, string> messageProvider) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> WithName(IRuleBuilderOptions<T, TProperty> rule, string overridePropertyName) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> WithName(IRuleBuilderOptions<T, TProperty> rule, Func<T, string> nameProvider) { }

}
