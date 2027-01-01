namespace FluentValidation;

public class PropertyValidatorOptions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Func<PropertyValidatorContext, bool> condition; //Field offset: 0x10
		public Func<PropertyValidatorContext, bool> original; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal bool <ApplyCondition>b__0(PropertyValidatorContext ctx) { }

	}

	private IStringSource _errorSource; //Field offset: 0x10
	private IStringSource _errorCodeSource; //Field offset: 0x18
	[CompilerGenerated]
	private Func<PropertyValidatorContext, bool> <Condition>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Func<PropertyValidatorContext, CancellationToken, Task<bool>> <AsyncCondition>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Func<PropertyValidatorContext, object> <CustomStateProvider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Func<PropertyValidatorContext, Severity> <SeverityProvider>k__BackingField; //Field offset: 0x38

	public Func<PropertyValidatorContext, CancellationToken, Task<bool>> AsyncCondition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<PropertyValidatorContext, bool> Condition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Func<PropertyValidatorContext, object> CustomStateProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IStringSource ErrorCodeSource
	{
		 get { } //Length: 5
	}

	public IStringSource ErrorMessageSource
	{
		 get { } //Length: 5
		 set { } //Length: 118
	}

	public Func<PropertyValidatorContext, Severity> SeverityProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PropertyValidatorOptions() { }

	public void ApplyCondition(Func<PropertyValidatorContext, bool> condition) { }

	[CompilerGenerated]
	public Func<PropertyValidatorContext, CancellationToken, Task<bool>> get_AsyncCondition() { }

	[CompilerGenerated]
	public Func<PropertyValidatorContext, bool> get_Condition() { }

	[CompilerGenerated]
	public Func<PropertyValidatorContext, object> get_CustomStateProvider() { }

	public IStringSource get_ErrorCodeSource() { }

	public IStringSource get_ErrorMessageSource() { }

	[CompilerGenerated]
	public Func<PropertyValidatorContext, Severity> get_SeverityProvider() { }

	[CompilerGenerated]
	private void set_Condition(Func<PropertyValidatorContext, bool> value) { }

	public void set_ErrorMessageSource(IStringSource value) { }

}
