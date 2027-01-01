namespace Microsoft.Extensions.Logging;

internal class StaticFilterOptionsMonitor : IOptionsMonitor<LoggerFilterOptions>
{
	[CompilerGenerated]
	private readonly LoggerFilterOptions <CurrentValue>k__BackingField; //Field offset: 0x10

	public LoggerFilterOptions CurrentValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StaticFilterOptionsMonitor(LoggerFilterOptions currentValue) { }

	[CompilerGenerated]
	public LoggerFilterOptions get_CurrentValue() { }

	public IDisposable OnChange(Action<LoggerFilterOptions, string> listener) { }

}
