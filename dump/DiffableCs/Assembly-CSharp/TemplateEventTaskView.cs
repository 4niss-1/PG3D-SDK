//Type is in global namespace

internal sealed class TemplateEventTaskView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 世丘丅七丒丆东丛七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TemplateEventTaskView <>4__this; //Field offset: 0x20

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
		public 世丘丅七丒丆东丛七(int <>1__state) { }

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
	internal ItemFromInventoryAnimatedUI 丌丝且与丅丄东丈丘; //Field offset: 0xE0
	internal RewardParticlesReceiver 下丈丆万丟专丝且丏; //Field offset: 0xE8
	internal Settings 丕业丘丝丅上丌丕七; //Field offset: 0xF0
	private 且不丒丕与丙上丆丙 三且万丝万丐上丘丞; //Field offset: 0xF8
	internal bool 世与丟丘业一丝丆丙; //Field offset: 0x100
	private Action<且不丒丕与丙上丆丙> 世万丏东丑专丌业世; //Field offset: 0x108
	private bool 丕且丑丂与业丂丙丕; //Field offset: 0x110
	private bool 三不丂丌丙丄丅世丒; //Field offset: 0x111
	private string 一且丂业丕万且丆与; //Field offset: 0x118
	private Coroutine 丁下万三丒与丌世不; //Field offset: 0x120

	internal 且不丒丕与丙上丆丙 丐万专三丂专丆业与
	{
		internal get { } //Length: 8
	}

	public TemplateEventTaskView() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_OnClck() { }

	public void U_SetCompleteTask() { }

	public void U_Transition() { }

	private void 丁业上七丙业丁丘丌(RewardParticlesSource 丘业丕丟东专世丝丗) { }

	private void 七七丞一丆丞丐不丐(且不丒丕与丙上丆丙 丗三丞丑丐业与丄丐) { }

	private void 七万丌七一丝丆丝丟(RewardParticlesSource 丘业丕丟东专世丝丗) { }

	private void 丄七丂丝万上万丈业(且不丒丕与丙上丆丙 丗三丞丑丐业与丄丐) { }

	private void 丄丆丝七且丄丏丌丅(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专) { }

	[IteratorStateMachine(typeof(世丘丅七丒丆东丛七))]
	private IEnumerator 丄业丆上且丈业一业() { }

	private void 上下丞东丆丒丒丄三(且不丒丕与丙上丆丙 丗三丞丑丐业与丄丐) { }

	internal void 丒丝专下专丐丛丛专() { }

	internal void 丘丅业丅不丑丟丗丟(且不丒丕与丙上丆丙 丗三丞丑丐业与丄丐, Action<且不丒丕与丙上丆丙> 丌丏丛丕与且一丅丑 = null) { }

	internal 且不丒丕与丙上丆丙 丛三丅丙丂丞丛丒三() { }

	private void 丞万丕与丕丞丐丂且(RewardParticlesSource 丘业丕丟东专世丝丗) { }

}
