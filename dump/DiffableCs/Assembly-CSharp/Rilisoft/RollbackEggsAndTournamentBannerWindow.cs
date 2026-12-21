namespace Rilisoft;

public class RollbackEggsAndTournamentBannerWindow : BannerWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 万一七专丏丄丙丗丝() { }

	}

	internal enum 一丆且东丂丅丈东七 : int
	{
		Unknown = 0,
		BeforeNursery = 10,
		Nursery = 20,
		Other = 30,
	}

	[CompilerGenerated]
	private sealed class 三七丑一丝丁丏丕丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 三七丑一丝丁丏丕丕(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static RollbackEggsAndTournamentBannerWindow 丏世丑丌且丂业丒世; //Field offset: 0x0
	private static 丛丝上丂世丁丒万丝 七丆不丐与丕丞一下; //Field offset: 0x8
	private static 一丆且东丂丅丈东七 丙七丂丈一丂丞丒世; //Field offset: 0x10
	[SerializeField]
	private GameObject _tournamentWithReward; //Field offset: 0x1A0
	[SerializeField]
	private UILabel _tournamentWithRewardText; //Field offset: 0x1A8
	[SerializeField]
	private UITable _tournamentWithRewardTable; //Field offset: 0x1B0
	[SerializeField]
	private UILabel _tournamentWithRewardGems; //Field offset: 0x1B8
	[SerializeField]
	private UILabel _tournamentWithRewardCoins; //Field offset: 0x1C0
	[SerializeField]
	private UIBasicSprite _eggTexture; //Field offset: 0x1C8
	[SerializeField]
	private GameObject _tournamentWithoutReward; //Field offset: 0x1D0
	[SerializeField]
	private UILabel _tournamentWithoutRewardText; //Field offset: 0x1D8
	[SerializeField]
	private GameObject _pets; //Field offset: 0x1E0
	[SerializeField]
	private UILabel _petsText; //Field offset: 0x1E8
	[SerializeField]
	private EggsMigrationView _eggsMigrationView; //Field offset: 0x1F0
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x1F8
	private Coroutine 丐丛丛且三上丅业丁; //Field offset: 0x200

	internal static bool 丝万且东三丆丕下丙
	{
		internal get { } //Length: 3
	}

	private static RollbackEggsAndTournamentBannerWindow() { }

	public RollbackEggsAndTournamentBannerWindow() { }

	protected virtual void Awake() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_HidePets() { }

	public void U_HidePetsMigration() { }

	public void U_HideTornament() { }

	protected virtual void 七丝上丄与东世下丝(BannerWindowType 丟专丟丁七七东上丛) { }

	internal static bool 丄万丘上丑丟东丗三() { }

	internal static void 丒丟一与丘丏一丁丆() { }

	[IteratorStateMachine(typeof(三七丑一丝丁丏丕丕))]
	private IEnumerator 丕与七专丗与丝世世() { }

	private static 一丆且东丂丅丈东七 丞丛七世丐丌丝丒丁() { }

}
