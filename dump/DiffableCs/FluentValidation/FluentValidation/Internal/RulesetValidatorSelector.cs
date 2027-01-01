namespace FluentValidation.Internal;

public class RulesetValidatorSelector : IValidatorSelector
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<HashSet<string>> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal HashSet<string> <CanExecute>b__4_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public HashSet<string> executed; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal void <CanExecute>b__1(string r) { }

		internal void <CanExecute>b__2(string r) { }

	}

	private readonly string[] _rulesetsToExecute; //Field offset: 0x10

	public RulesetValidatorSelector(string[] rulesetsToExecute) { }

	public virtual bool CanExecute(IValidationRule rule, string propertyPath, IValidationContext context) { }

	protected bool IsIncludeRule(IValidationRule rule) { }

}
