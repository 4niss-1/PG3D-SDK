//Type is in global namespace

internal class LootBoxRewardsView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 三三丒上丒丞且万且
	{
		public bool answered; //Field offset: 0x10
		public 下丈丐丘丏七一七东 openedData; //Field offset: 0x18

		public 三三丒上丒丞且万且() { }

		internal void 丛七丞七丆与一七下(string _) { }

		internal void 东与丒不且且丄一丐(下丈丐丘丏七一七东 data) { }

	}

	[CompilerGenerated]
	private sealed class 专丁与三丈上下丌且 : IEnumerator<object>, IEnumerator, IDisposable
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
		public 专丁与三丈上下丌且(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丗丝丝丙丌一丅与丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丗丘专业丞丗丅丕与 provider; //Field offset: 0x20
		private 三三丒上丒丞且万且 <>8__1; //Field offset: 0x28
		public LootBoxRewardsView <>4__this; //Field offset: 0x30
		private float <deadline>5__2; //Field offset: 0x38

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
		public 丗丝丝丙丌一丅与丒(int <>1__state) { }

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

	[CompilerGenerated]
	private static Action<丗丘专业丞丗丅丕与> 丈万下丙东不丐丄丈; //Field offset: 0x0
	internal const float 丘上上上丐丄上丄丟; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<丗丘专业丞丗丅丕与> 丌丐东七丘三与三丞; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<丗丘专业丞丗丅丕与> 丞一丕世业丙业三三; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<丗丘专业丞丗丅丕与> 丅三丁丄丄丅丕丂丙; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<丗丘专业丞丗丅丕与> 三丒丕丑丛不丙下七; //Field offset: 0x20
	protected static long 东下万丟丐丛丏丟丐; //Field offset: 0x28
	protected static long 丑丘丏业专丛三与专; //Field offset: 0x30
	protected static long 七丒专上丛丘丏不丘; //Field offset: 0x38
	protected static long 丅丆丞一丟与丈一丙; //Field offset: 0x40
	[CompilerGenerated]
	private Action 丂七业丝丝不丐三丝; //Field offset: 0x50
	[CompilerGenerated]
	private Action 世丛丛丞丏丏万上七; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丏七丞世丏丂丟丏丆; //Field offset: 0x60
	[CompilerGenerated]
	private Action 万上万丌丂丝丅业丂; //Field offset: 0x68
	[CompilerGenerated]
	private Action 上丈丂世丂丂七下且; //Field offset: 0x70
	[CompilerGenerated]
	private Action 下一丐丑万丞丁一丕; //Field offset: 0x78
	[CompilerGenerated]
	private Action 丆丂丆万丌专丏下丐; //Field offset: 0x80
	[CompilerGenerated]
	private Action 七丘丞丆丕丁丙丆丝; //Field offset: 0x88
	private Coroutine 与丏丟丏丅下东业丏; //Field offset: 0x90
	[SerializeField]
	private List<LootBoxUI_Listener> listeners; //Field offset: 0x98
	private bool 专丁丗丒与一丙丞三; //Field offset: 0xA0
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
	protected List<LootBoxRewardView> 丒专专丟丞丗世下七; //Field offset: 0xF0
	private 丗丘专业丞丗丅丕与 丒丁丕丑丗丄与世丞; //Field offset: 0xF8
	[CompilerGenerated]
	private 下丈丐丘丏七一七东 <丟不丂丏丙丆丙丝丌>k__BackingField; //Field offset: 0x100
	private int 且丒丞丘丐丄丆丞丝; //Field offset: 0x108
	private bool 丝东丆丌丂一且丅三; //Field offset: 0x10C
	private Coroutine 不丁东与丙丞不不业; //Field offset: 0x110

	internal event Action 丂七业丝丝不丐三丝
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action 七丘丞丆丕丁丙丆丝
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action<丗丘专业丞丗丅丕与> 丅三丁丄丄丅丕丂丙
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal event Action 丆丂丆万丌专丏下丐
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event Action 万上万丌丂丝丅业丂
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal static event Action<丗丘专业丞丗丅丕与> 丈万下丙东不丐丄丈
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	internal static event Action<丗丘专业丞丗丅丕与> 三丒丕丑丛不丙下七
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal event Action 上丈丂世丂丂七下且
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action 下一丐丑万丞丁一丕
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal static event Action<丗丘专业丞丗丅丕与> 丌丐东七丘三与三丞
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal event Action 丏七丞世丏丂丟丏丆
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal event Action 世丛丛丞丏丏万上七
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal static event Action<丗丘专业丞丗丅丕与> 丞一丕世业丙业三三
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal bool 丆下丁丌七丏丒上丌
	{
		 get { } //Length: 8
	}

	internal 下丈丐丘丏七一七东 万丕不丏丕丝万与丟
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丗丘专业丞丗丅丕与 万东丘丝三丄业丛丌
	{
		 get { } //Length: 8
	}

	public LootBoxRewardsView() { }

	private void Update() { }

	[CompilerGenerated]
	internal static void 一丘七丑丞丌上下与(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	protected static long 丁一丁七丕下丗丅丅(long 三丙丟丞业不不丐七) { }

	[IteratorStateMachine(typeof(专丁与三丈上下丌且))]
	protected virtual IEnumerator 七丅三丈万丝丑丏且() { }

	[CompilerGenerated]
	internal static void 丅且丞与一万丒丞丄(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal 下丈丐丘丏七一七东 丅丛专一丘丂丅丆丏() { }

	internal virtual void 丅丞与业世七丂万丂(丗丘专业丞丗丅丕与 丌丑丈丁丁一丕七下) { }

	internal virtual void 丆丕丏丟丁与一世丟() { }

	internal virtual void 丆业丆丛且丄东丛丑() { }

	[CompilerGenerated]
	internal void 万丄世丂丁丈丂七丐(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 万上丂世丈丟七丆丞(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 万丌丏丗七且丝丝丏(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 万不丏下丄专丅三上(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丈且丅世丈上丞专上(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丈世丈丏丄丂丈丙丅(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丈丙丒七丁东业丂丌(Action 丁丗世下七丒丑丏丒) { }

	internal bool 三丂丐丄一七丝丂丆() { }

	[CompilerGenerated]
	internal void 三上世丂丄丟丞世丁(Action 丁丗世下七丒丑丏丒) { }

	protected virtual void 上丗丂且与丌丑下丕() { }

	protected virtual void 下不丅万与丒与丟且() { }

	protected virtual void 下丐丏丅上东丕丙丟(AudioClip 丄三丝上且丗万上下) { }

	internal 丗丘专业丞丗丅丕与 下且丁丈丁丕丒与丐() { }

	[CompilerGenerated]
	internal void 丌丈世专丁与丞丞业(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丌业丁丈丁丆丂丈丙(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 不上业且七万七专丝(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 不不丈业丛丟与一不(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丏丈丏丗上丒丝丁丌(下丈丐丘丏七一七东 丁丗世下七丒丑丏丒) { }

	protected virtual LootBoxRewardView 丑丒丒七万东丐丏丁(丈丞丝丐丙一丂丂丙 丞与丟丂丗丛丈丛与) { }

	internal virtual void 丒丗丈丗不丕专专丘() { }

	[CompilerGenerated]
	internal static void 丒且一丑万且丑丈与(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	protected virtual void 丒丝丞丒上上丕丞一() { }

	[CompilerGenerated]
	internal static void 专丑不东七不不万丛(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	protected virtual void 专丙丄丌业七上与万() { }

	[CompilerGenerated]
	internal void 专业万与丗专七不丛(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丗丂丒丝丅万丑丆丁(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丗丈业丆上丟专三丝(Action 丁丗世下七丒丑丏丒) { }

	protected virtual void 丗世下业专世丈丕丆() { }

	private void 且丑不丑不三丝丝且() { }

	internal virtual void 且业丛三下专丝万一() { }

	[CompilerGenerated]
	internal void 丕且丟丏一丁不一下(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 世丈丄丈丗丆世丏不(Action 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丗丝丝丙丌一丅与丒))]
	private IEnumerator 世丙丘丏丗丙丂万丌(丗丘专业丞丗丅丕与 丅丗一丑丗下且丘一) { }

	[CompilerGenerated]
	internal void 丘丄丄不东丂丄与丛(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void 丙丝丌业下且丑丆与(Action 丁丗世下七丒丑丏丒) { }

	internal virtual void 东与不不东丗丄万丞() { }

	[CompilerGenerated]
	internal static void 丞丆丑丟七丂丗丏丆(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

	protected virtual void 丞上丗丟丑丄不丅不() { }

	[CompilerGenerated]
	internal void 丞且丂丈丁不丈万丝(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丞丞丁世丛丞丑丞业(Action<丗丘专业丞丗丅丕与> 丁丗世下七丒丑丏丒) { }

}
