namespace FluentValidation;

public class ValidatorSelectorOptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IValidatorSelector> <>9__12_0; //Field offset: 0x8
		public static Func<string[], IValidatorSelector> <>9__12_1; //Field offset: 0x10
		public static Func<string[], IValidatorSelector> <>9__12_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal IValidatorSelector <.ctor>b__12_0() { }

		internal IValidatorSelector <.ctor>b__12_1(string[] properties) { }

		internal IValidatorSelector <.ctor>b__12_2(string[] ruleSets) { }

	}

	private Func<IValidatorSelector> _defaultValidatorSelector; //Field offset: 0x10
	private Func<string[], IValidatorSelector> _memberNameValidatorSelector; //Field offset: 0x18
	private Func<string[], IValidatorSelector> _rulesetValidatorSelector; //Field offset: 0x20

	public Func<IValidatorSelector> DefaultValidatorSelectorFactory
	{
		 get { } //Length: 5
	}

	public ValidatorSelectorOptions() { }

	public Func<IValidatorSelector> get_DefaultValidatorSelectorFactory() { }

}
