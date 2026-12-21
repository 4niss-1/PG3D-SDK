namespace PGCompany.HealthMetrics;

internal sealed class MetricsRunner : MonoBehaviour
{
	private static MetricsRunner 丏世丑丌且丂业丒世; //Field offset: 0x0
	private static readonly List<丗丘上丄丅丄丌丗三> 丞下专与丐丐上丘丑; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Boolean> 丐丌且丆丝丟丛万丄; //Field offset: 0x10

	public static event Action<Boolean> 丐丌且丆丝丟丛万丄
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	private static MetricsRunner() { }

	public MetricsRunner() { }

	[CompilerGenerated]
	public static void add_AppPauseChanged(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	public static void EnsureExists() { }

	public static Scene GetDontDestroyOnLoadScene() { }

	private void OnApplicationPause(bool 丟上丁七上丐七丅丐) { }

	public static void Register(丗丘上丄丅丄丌丗三 东丕丙丒丈一丄丈三) { }

	[CompilerGenerated]
	public static void remove_AppPauseChanged(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	public static void Unregister(丗丘上丄丅丄丌丗三 东丕丙丒丈一丄丈三) { }

	private void Update() { }

}
