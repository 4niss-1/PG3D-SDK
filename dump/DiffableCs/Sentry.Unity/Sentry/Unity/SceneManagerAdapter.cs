namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(2)]
internal sealed class SceneManagerAdapter : ISceneManager
{
	[Nullable(1)]
	public static readonly SceneManagerAdapter Instance; //Field offset: 0x0
	[CompilerGenerated]
	private Action<SceneAdapter, LoadSceneMode> SceneLoaded; //Field offset: 0x10
	[CompilerGenerated]
	private Action<SceneAdapter> SceneUnloaded; //Field offset: 0x18
	[CompilerGenerated]
	private Action<SceneAdapter, SceneAdapter> ActiveSceneChanged; //Field offset: 0x20

	public event Action<SceneAdapter, SceneAdapter> ActiveSceneChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<SceneAdapter, LoadSceneMode> SceneLoaded
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<SceneAdapter> SceneUnloaded
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	private static SceneManagerAdapter() { }

	private SceneManagerAdapter() { }

	[CompilerGenerated]
	private void <.ctor>b__10_0(Scene scene, LoadSceneMode mode) { }

	[CompilerGenerated]
	private void <.ctor>b__10_1(Scene scene) { }

	[CompilerGenerated]
	private void <.ctor>b__10_2(Scene sceneFrom, Scene sceneTo) { }

	[CompilerGenerated]
	public void add_ActiveSceneChanged(Action<SceneAdapter, SceneAdapter> value) { }

	[CompilerGenerated]
	public void add_SceneLoaded(Action<SceneAdapter, LoadSceneMode> value) { }

	[CompilerGenerated]
	public void add_SceneUnloaded(Action<SceneAdapter> value) { }

	public SceneAdapter GetActiveScene() { }

	[CompilerGenerated]
	public void remove_ActiveSceneChanged(Action<SceneAdapter, SceneAdapter> value) { }

	[CompilerGenerated]
	public void remove_SceneLoaded(Action<SceneAdapter, LoadSceneMode> value) { }

	[CompilerGenerated]
	public void remove_SceneUnloaded(Action<SceneAdapter> value) { }

}
