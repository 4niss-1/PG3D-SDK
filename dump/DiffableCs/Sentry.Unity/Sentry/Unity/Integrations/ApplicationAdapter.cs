namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
public sealed class ApplicationAdapter : IApplication
{
	public static readonly ApplicationAdapter Instance; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private LogCallback LogMessageReceived; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private Action LowMemory; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private Action Quitting; //Field offset: 0x20

	[Nullable(2)]
	public event LogCallback LogMessageReceived
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 158
	}

	[Nullable(2)]
	public event Action LowMemory
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 158
	}

	[Nullable(2)]
	public event Action Quitting
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 158
	}

	public string ActiveSceneName
	{
		 get { } //Length: 89
	}

	public string BuildGUID
	{
		 get { } //Length: 64
	}

	public bool IsEditor
	{
		 get { } //Length: 64
	}

	public string PersistentDataPath
	{
		 get { } //Length: 64
	}

	public RuntimePlatform Platform
	{
		 get { } //Length: 64
	}

	public string ProductName
	{
		 get { } //Length: 64
	}

	public string UnityVersion
	{
		 get { } //Length: 64
	}

	public string Version
	{
		 get { } //Length: 64
	}

	private static ApplicationAdapter() { }

	private ApplicationAdapter() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void add_LogMessageReceived(LogCallback value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void add_LowMemory(Action value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void add_Quitting(Action value) { }

	public string get_ActiveSceneName() { }

	public string get_BuildGUID() { }

	public bool get_IsEditor() { }

	public string get_PersistentDataPath() { }

	public RuntimePlatform get_Platform() { }

	public string get_ProductName() { }

	public string get_UnityVersion() { }

	public string get_Version() { }

	private void OnLogMessageReceived(string condition, string stackTrace, LogType type) { }

	private void OnLowMemory() { }

	private void OnQuitting() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void remove_LogMessageReceived(LogCallback value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void remove_LowMemory(Action value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void remove_Quitting(Action value) { }

}
