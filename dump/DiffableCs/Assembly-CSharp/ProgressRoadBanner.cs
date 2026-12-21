//Type is in global namespace

internal sealed class ProgressRoadBanner : BannerWindowWithBack
{
	private enum 与丟丛丁丏下与世丛 : int
	{
		None = 0,
		GamePause = 1,
		Map = 2,
		Chat = 3,
	}

	[CompilerGenerated]
	private static Action 上一丅丐丂且丛丑丑; //Field offset: 0x0
	[SerializeField]
	private ProgressRoadView progressRoadView; //Field offset: 0x1A8
	[SerializeField]
	private GameObject backButton; //Field offset: 0x1B0
	[SerializeField]
	private GameObject continueButtonForTutor; //Field offset: 0x1B8
	private 丂东丏丅丗丈丏一上 世万丒丒丗丕丅丕丒; //Field offset: 0x1C0
	private 与丟丛丁丏下与世丛 丐上丌丘丌世一丆丟; //Field offset: 0x1C8
	private bool 丐丗丘丏丟丛丁与三; //Field offset: 0x1CC

	internal static event Action 上一丅丐丂且丛丑丑
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	public ProgressRoadBanner() { }

	public virtual void Back() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_ContinueTutor() { }

	protected virtual void 下且丟丕万丌下丟丏() { }

	[CompilerGenerated]
	internal static void 下丟丕丄丛丁丄与万(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丐丅丑丂七丄下丂万() { }

	[CompilerGenerated]
	internal static void 世丘丐专丛一下东东(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丘丗且丘丄下世业丄() { }

}
