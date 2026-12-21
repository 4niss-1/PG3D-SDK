//Type is in global namespace

internal class LootBoxRewardsView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 不丆万东丅丗不专七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丌七三丘丁上丞丅丄 provider; //Field offset: 0x20
		private 丛丄下丟丄丛丗丙丘 <>8__1; //Field offset: 0x28
		public LootBoxRewardsView <>4__this; //Field offset: 0x30
		private float <deadline>5__2; //Field offset: 0x38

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
		public 不丆万东丅丗不专七(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丑丟丝丐丆且丁丈三 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丑丟丝丐丆且丁丈三(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丛丄下丟丄丛丗丙丘
	{
		public bool answered; //Field offset: 0x10
		public 不丛一丆丘专丕七丛 openedData; //Field offset: 0x18

		public 丛丄下丟丄丛丗丙丘() { }

		internal void 丈丕世丞丑万丏下丁(string _) { }

		internal void 丝世一丛丄丑三一业(不丛一丆丘专丕七丛 data) { }

	}

	[CompilerGenerated]
	private static Action<丌七三丘丁上丞丅丄> 丒丑丑丁三丈与丛一; //Field offset: 0x0
	internal const float 丄下一三丌上丆上丁; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<丌七三丘丁上丞丅丄> 且丏丕七丝丂下丗丆; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<丌七三丘丁上丞丅丄> 丅下丂七丈丕专业丁; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<丌七三丘丁上丞丅丄> 业且丂专一万丅丅世; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<丌七三丘丁上丞丅丄> 丁丐不与丗丛与不下; //Field offset: 0x20
	protected static long 上丅丁丐世丞与丘丄; //Field offset: 0x28
	protected static long 业丘丑丈三丘一上丌; //Field offset: 0x30
	protected static long 丌丂丒一七东不专业; //Field offset: 0x38
	protected static long 上不专丆东专东丕不; //Field offset: 0x40
	[CompilerGenerated]
	private Action 丗丁丈丌丞且丕丈世; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丙万丌丞丘丝丐下丆; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丘丆世丆丛丌业丆七; //Field offset: 0x60
	[CompilerGenerated]
	private Action 丈世丈丒丛丏一不丛; //Field offset: 0x68
	[CompilerGenerated]
	private Action 上下丗丑丙丒七七丝; //Field offset: 0x70
	[CompilerGenerated]
	private Action 丄丐丏丌三业丌丗三; //Field offset: 0x78
	[CompilerGenerated]
	private Action 万丆东丄丛丟东业丌; //Field offset: 0x80
	[CompilerGenerated]
	private Action 丄上与丝丈丈与丁下; //Field offset: 0x88
	private Coroutine 与丕丝丒丆七七三丕; //Field offset: 0x90
	[SerializeField]
	private List<LootBoxUI_Listener> listeners; //Field offset: 0x98
	private bool 丆丆丕七丅丞丙与下; //Field offset: 0xA0
	[Header("Common Settings")]
	[SerializeField]
	protected ItemLootBoxView lootBoxItemView; //Field offset: 0xA8
	[SerializeField]
	protected MiniPoolMonoBehaviour repeatedRewardViewPool; //Field offset: 0xB0
	[SerializeField]
	protected List<GameObject> allRewardsViewHolder; //Field offset: 0xB8
	[SerializeField]
	protected GuiApplyersGroup guiApplyersGroup; //Field offset: 0xC0
	[SerializeField]
	protected AudioClip onSetupClip; //Field offset: 0xC8
	[SerializeField]
	protected AudioClip onOpenChestClip; //Field offset: 0xD0
	[SerializeField]
	protected AudioClip onAnimationStartClip; //Field offset: 0xD8
	[SerializeField]
	protected AudioClip onAnimationFinishClip; //Field offset: 0xE0
	[SerializeField]
	protected AudioClip onCollectRewardsClip; //Field offset: 0xE8
	protected List<LootBoxRewardView> 万一丏丟丌丐丁丕下; //Field offset: 0xF0
	private 丌七三丘丁上丞丅丄 丏一丙丌下丑丆专与; //Field offset: 0xF8
	[CompilerGenerated]
	private 不丛一丆丘专丕七丛 <丌七丏丑丁丟丞丂上>k__BackingField; //Field offset: 0x100
	private int 丄不丏丐丆丂丗三丂; //Field offset: 0x108
	private bool 丑丂丂丗丂专丗三丂; //Field offset: 0x10C
	private Coroutine 丁业丘丄上世三丒丄; //Field offset: 0x110

	internal static event Action<丌七三丘丁上丞丅丄> 丁丐不与丗丛与不下
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action 丄上与丝丈丈与丁下
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丄丐丏丌三业丌丗三
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action<丌七三丘丁上丞丅丄> 丅下丂七丈丕专业丁
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action 万丆东丄丛丟东业丌
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal event Action 丈世丈丒丛丏一不丛
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 上下丗丑丙丒七七丝
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action<丌七三丘丁上丞丅丄> 丒丑丑丁三丈与丛一
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal event Action 丗丁丈丌丞且丕丈世
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action<丌七三丘丁上丞丅丄> 且丏丕七丝丂下丗丆
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal event Action 丘丆世丆丛丌业丆七
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal event Action 丙万丌丞丘丝丐下丆
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static event Action<丌七三丘丁上丞丅丄> 业且丂专一万丅丅世
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal 不丛一丆丘专丕七丛 丌丌丈丒丆丈丛丝业
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool 丑专丒丝东丈下丞业
	{
		internal get { } //Length: 8
	}

	internal 丌七三丘丁上丞丅丄 丞七万下丟东三丞七
	{
		internal get { } //Length: 8
	}

	public LootBoxRewardsView() { }

	private void Update() { }

	protected override void 丁七丞与且丑三七丞(AudioClip 与下丂丅丛世丒丝丆) { }

	protected static long 丁不且丈业三丐业世(long 丂东与且世丝丁丂丛) { }

	[CompilerGenerated]
	internal void 丂与且专丌一丕丐丂(Action 丒丂丐丘丂三丅丐丕) { }

	protected override void 丂世丆丄与且专丒万() { }

	[CompilerGenerated]
	internal static void 七丛一与丛专丄且丏(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丄丐丞东东上三且与(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丅丏丅丑一丅丐下丞(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丅丒东丞丏丅丈丙丛(不丛一丆丘专丕七丛 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丆七丗七七丌不东丁(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal 不丛一丆丘专丕七丛 丆丆丙世七丅丁丙丁() { }

	[CompilerGenerated]
	internal void 丆与丐丂丞东丐丌丛(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丈丅与丙丑丝丒丛丐(Action 丒丂丐丘丂三丅丐丕) { }

	internal override void 丈丐丘东丝丘丛丆下() { }

	private void 三上与上丐与丄丐上() { }

	[CompilerGenerated]
	internal static void 三丞丒丈丐丗专丕丄(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 下一丒丅丝七丁一丄(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 下丆丘丝丟丏一世东(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丑丟丝丐丆且丁丈三))]
	protected override IEnumerator 下丏七丙丟下丘丏世() { }

	[CompilerGenerated]
	internal void 下丕丈丑三丟三丐丘(Action 丒丂丐丘丂三丅丐丕) { }

	internal override void 丌不丁丏丂丟不丌下() { }

	internal override void 与上丑且三丟丛丏丈() { }

	protected override LootBoxRewardView 与丏丂三丑丈上丁丕(丙业上丌下丐丌下三 丏丛丏丁丂丙丈丗不) { }

	[CompilerGenerated]
	internal static void 与丛丆丝世丁丕东东(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	protected override void 丏丂丝丕丘三业丟丗() { }

	[CompilerGenerated]
	internal static void 丐丈与丟丏丘万丆丅(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丐专一丂三丛不专万(Action 丒丂丐丘丂三丅丐丕) { }

	protected override void 丐丝丙丆丁业丅三丆() { }

	[CompilerGenerated]
	internal void 丒丑丄丕丛丐万丞业(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 专三三丛丈丗丆与丕(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 专丌丘专丐丒不丌万(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 专丌丟丝下丅丅丑丁(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 专世且世丈与丄丏丙(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丗丆世丗丟丈东丞三(Action 丒丂丐丘丂三丅丐丕) { }

	internal bool 且丌且丏东上一上丗() { }

	protected override void 且与丞丒丄东丒丘业() { }

	[CompilerGenerated]
	internal void 世专丘下万丅丛丞丄(Action 丒丂丐丘丂三丅丐丕) { }

	internal override void 丘丄丐丝东丈丈丂上() { }

	internal override void 丘丅业丅不丑丟丗丟(丌七三丘丁上丞丅丄 业丄丞丙丐业丕下世) { }

	[CompilerGenerated]
	internal void 丘丐丐丛丟丝下丈专(Action 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(不丆万东丅丗不专七))]
	private IEnumerator 丙与丅不不丙丗丘丐(丌七三丘丁上丞丅丄 丏下七丛业丘世丐七) { }

	[CompilerGenerated]
	internal void 丙丐丙与丑丑下下丛(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void 丙业丆丙丙万不业不(Action 丒丂丐丘丂三丅丐丕) { }

	internal override void 业世丐丝三丐与丙世() { }

	protected override void 丛丗丐上丒七世丒丆() { }

	[CompilerGenerated]
	internal void 东丌丆业丄不丄丈丕(Action 丒丂丐丘丂三丅丐丕) { }

	protected override void 丝丑丗丕三丕七丈专() { }

	[CompilerGenerated]
	internal static void 丞业与上三丏丅丆万(Action<丌七三丘丁上丞丅丄> 丒丂丐丘丂三丅丐丕) { }

	internal 丌七三丘丁上丞丅丄 丟一丏丐丕丏丌丝丞() { }

}
