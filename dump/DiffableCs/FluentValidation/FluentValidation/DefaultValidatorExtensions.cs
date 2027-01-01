namespace FluentValidation;

[Extension]
public static class DefaultValidatorExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0`2
	{
		public Func<TProperty, bool> predicate; //Field offset: 0x0

		public <>c__DisplayClass21_0`2() { }

		internal bool <Must>b__0(T x, TProperty val) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0`2
	{
		public Func<T, TProperty, bool> predicate; //Field offset: 0x0

		public <>c__DisplayClass22_0`2() { }

		internal bool <Must>b__0(T x, TProperty val, PropertyValidatorContext propertyValidatorContext) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0`2
	{
		public Func<T, TProperty, PropertyValidatorContext, bool> predicate; //Field offset: 0x0

		public <>c__DisplayClass23_0`2() { }

		internal bool <Must>b__0(object instance, object property, PropertyValidatorContext propertyValidatorContext) { }

	}


	[Extension]
	public static IRuleBuilderOptions<T, TProperty> ChildRules(IRuleBuilder<T, TProperty> ruleBuilder, Action<InlineValidator<TProperty>> action) { }

	[Extension]
	public static IRuleBuilderInitial<T, TProperty> Custom(IRuleBuilder<T, TProperty> ruleBuilder, Action<TProperty, CustomContext> action) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> Empty(IRuleBuilder<T, TProperty> ruleBuilder) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> Equal(IRuleBuilder<T, TProperty> ruleBuilder, TProperty toCompare, IEqualityComparer comparer = null) { }

	private static string GetDisplayName(MemberInfo member, Expression<Func<T, TProperty>> expression) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> GreaterThan(IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> expression) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> GreaterThan(IRuleBuilder<T, TProperty> ruleBuilder, TProperty valueToCompare) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> GreaterThanOrEqualTo(IRuleBuilder<T, TProperty> ruleBuilder, TProperty valueToCompare) { }

	[Extension]
	public static IRuleBuilderOptions<T, Nullable<TProperty>> GreaterThanOrEqualTo(IRuleBuilder<T, Nullable<TProperty>> ruleBuilder, TProperty valueToCompare) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> GreaterThanOrEqualTo(IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> valueToCompare) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> InclusiveBetween(IRuleBuilder<T, TProperty> ruleBuilder, TProperty from, TProperty to) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> IsInEnum(IRuleBuilder<T, TProperty> ruleBuilder) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> LessThan(IRuleBuilder<T, TProperty> ruleBuilder, Expression<Func<T, TProperty>> expression) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> LessThanOrEqualTo(IRuleBuilder<T, TProperty> ruleBuilder, TProperty valueToCompare) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> Must(IRuleBuilder<T, TProperty> ruleBuilder, Func<T, TProperty, bool> predicate) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> Must(IRuleBuilder<T, TProperty> ruleBuilder, Func<T, TProperty, PropertyValidatorContext, bool> predicate) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> Must(IRuleBuilder<T, TProperty> ruleBuilder, Func<TProperty, bool> predicate) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> NotEmpty(IRuleBuilder<T, TProperty> ruleBuilder) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> NotEqual(IRuleBuilder<T, TProperty> ruleBuilder, TProperty toCompare, IEqualityComparer comparer = null) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> NotNull(IRuleBuilder<T, TProperty> ruleBuilder) { }

	[Extension]
	public static IRuleBuilderOptions<T, TProperty> Null(IRuleBuilder<T, TProperty> ruleBuilder) { }

}
