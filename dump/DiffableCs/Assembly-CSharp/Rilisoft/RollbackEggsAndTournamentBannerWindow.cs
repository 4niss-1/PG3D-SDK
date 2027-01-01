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

		internal void 丛万东与丄丘丌业世() { }

	}

	[CompilerGenerated]
	private sealed class 不专丑丏丌丆丌丁丙 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 不专丑丏丌丆丌丁丙(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum 丏丈世丘上丕丄丛上
	{
		Unknown = 0,
		BeforeNursery = 10,
		Nursery = 20,
		Other = 30,
	}

	private static RollbackEggsAndTournamentBannerWindow 丙丞三东丐丈下丛丝; //Field offset: 0x0
	private static 丌业丘业丌丐丏丙东 下丈丆专东世丙万业; //Field offset: 0x8
	private static 丏丈世丘上丕丄丛上 下丐丈丗丝七丏七下; //Field offset: 0x10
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
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x1F8
	private Coroutine 七万丟下东下丞丏丛; //Field offset: 0x200

	internal static bool 东下东且世专东不丂
	{
		 get { } //Length: 3
	}

	private static RollbackEggsAndTournamentBannerWindow() { }

	public RollbackEggsAndTournamentBannerWindow() { }

	protected override void Awake() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void Show() { }

	public void U_HidePets() { }

	public void U_HidePetsMigration() { }

	public void U_HideTornament() { }

	[IteratorStateMachine(typeof(不专丑丏丌丆丌丁丙))]
	private IEnumerator 丁丗丏丒丏丞与丁丝() { }

	protected override void 丆丂丁不不丂丟丈东(BannerWindowType 丈业下不世丗丗丑丂) { }

	internal static void 丆丒丒丅万丝业七丑() { }

	internal static bool 上丘七与丗东丂世丆() { }

	private static 丏丈世丘上丕丄丛上 丞业丟丁且丂下三丄() { }

}
