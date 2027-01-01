//Type is in global namespace

public interface IXsollaBaseModule : IDisposable
{

	public event Action<string> LogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_LogEvent(Action<string> value) { }

	[CompilerGenerated]
	public void remove_LogEvent(Action<string> value) { }

	public void SetDriver(IBrowserDriver driver) { }

}
