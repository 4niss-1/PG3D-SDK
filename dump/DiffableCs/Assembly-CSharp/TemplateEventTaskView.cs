//Type is in global namespace

internal sealed class TemplateEventTaskView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丆一世丁丘丗丙一丟 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TemplateEventTaskView <>4__this; //Field offset: 0x20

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
		public 丆一世丁丘丗丙一丟(int <>1__state) { }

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

	[SerializeField]
	private GameTaskView taskView; //Field offset: 0x50
	[SerializeField]
	private GameObject taskDevUI; //Field offset: 0x58
	[SerializeField]
	private RewardParticlesSource particlesSource; //Field offset: 0x60
	[SerializeField]
	private bool showUniversalRewardView; //Field offset: 0x68
	[SerializeField]
	private UISprite taskSprite; //Field offset: 0x70
	[SerializeField]
	private UILabel refreshTimer; //Field offset: 0x78
	[SerializeField]
	private GameObject taskContentHolder; //Field offset: 0x80
	[SerializeField]
	private GameObject state_Empty; //Field offset: 0x88
	[SerializeField]
	private GameObject state_LockedByProgress; //Field offset: 0x90
	[SerializeField]
	private GameObject state_LockedByPremium; //Field offset: 0x98
	[SerializeField]
	private GameObject state_LockedByPremiumAndProgress; //Field offset: 0xA0
	[SerializeField]
	private GameObject state_CanGiveReward; //Field offset: 0xA8
	[SerializeField]
	private GameObject state_Rewarded; //Field offset: 0xB0
	[SerializeField]
	private GameObject state_Cooldown; //Field offset: 0xB8
	[SerializeField]
	private List<GameObject> enableIfDefault; //Field offset: 0xC0
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0xC8
	[SerializeField]
	private TemplateEventViewComponentRefreshTasksByGroup _taskRefresher; //Field offset: 0xD0
	[SerializeField]
	private bool isLunarEvent; //Field offset: 0xD8
	internal ItemFromInventoryAnimatedUI 七丌丈且丐丄下丘丑; //Field offset: 0xE0
	internal RewardParticlesReceiver 丅丞业世丁与丞且丕; //Field offset: 0xE8
	internal Settings 丐一丄丞一东不与丁; //Field offset: 0xF0
	private 三丙三世丆七丟丛丕 丞丅上丈丘丅丗丑万; //Field offset: 0xF8
	internal bool 丒一七丈下东丛丟丞; //Field offset: 0x100
	private Action<三丙三世丆七丟丛丕> 丂丁丅丛丄一不一业; //Field offset: 0x108
	private bool 丙丒且丅丏丏丝丝丈; //Field offset: 0x110
	private bool 丞七专业丐丅丞一丅; //Field offset: 0x111
	private string 丈丟丐与三丕丈万七; //Field offset: 0x118
	private Coroutine 世万丑丐丗丈万上丙; //Field offset: 0x120

	internal 三丙三世丆七丟丛丕 与东业丘丗丅不且业
	{
		 get { } //Length: 8
	}

	public TemplateEventTaskView() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_OnClck() { }

	public void U_SetCompleteTask() { }

	public void U_Transition() { }

	private void 一丈丘一丛丆且下丄(三丙三世丆七丟丛丕 世丝丐丌丄三不丌丁) { }

	private void 丁上不万万丝七丏丏(RewardParticlesSource 丟三东七丐丆东丄一) { }

	private void 丁与不丌丞东丆丅丏(三丙三世丆七丟丛丕 世丝丐丌丄三不丌丁) { }

	internal 三丙三世丆七丟丛丕 丂世世且丐不丒丟与() { }

	private void 丂丙丌下下不丏与丟(RewardParticlesSource 丟三东七丐丆东丄一) { }

	private void 七丞且不丐一上一万(三丙三世丆七丟丛丕 世丝丐丌丄三不丌丁) { }

	internal void 丅丞与业世七丂万丂(三丙三世丆七丟丛丕 世丝丐丌丄三不丌丁, Action<三丙三世丆七丟丛丕> 丌丄丅丕万世下丟丒 = null) { }

	internal void 丆一专丝丒丗丄世一() { }

	private void 丆丟丛七三与丕丙万(RewardParticlesSource 丟三东七丐丆东丄一) { }

	private void 丟丂不丞丁丒三丗丌(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙) { }

	[IteratorStateMachine(typeof(丆一世丁丘丗丙一丟))]
	private IEnumerator 丟不下丆丐三丙丆丗() { }

}
