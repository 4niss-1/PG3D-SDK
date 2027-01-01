namespace Microsoft.Extensions.Options;

public interface IOptionsMonitor`1
{

	public TOptions CurrentValue
	{
		 get { } //Length: 0
	}

	public TOptions get_CurrentValue() { }

	public IDisposable OnChange(Action<TOptions, string> listener) { }

}
