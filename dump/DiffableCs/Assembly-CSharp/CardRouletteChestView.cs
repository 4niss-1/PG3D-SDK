//Type is in global namespace

internal sealed class CardRouletteChestView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅专东丅丑丟上且丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public CardRouletteChestView <>4__this; //Field offset: 0x20
		private List<int> <soundIndexes>5__2; //Field offset: 0x28
		private Enumerator<CardRouletteChestCellView> <>7__wrap2; //Field offset: 0x30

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
		public 丅专东丅丑丟上且丄(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[SerializeField]
	private MiniPoolMonoBehaviour pool; //Field offset: 0x50
	[SerializeField]
	private UIGrid grid; //Field offset: 0x58
	[SerializeField]
	private Transform cardsPoint; //Field offset: 0x60
	[SerializeField]
	private float moveSpeed; //Field offset: 0x68
	[SerializeField]
	internal List<GameObject> enableIfAnimation; //Field offset: 0x70
	[SerializeField]
	internal List<GameObject> disableIfAnimation; //Field offset: 0x78
	[SerializeField]
	internal PGPlaySound shaffleAnimationSound; //Field offset: 0x80
	[SerializeField]
	private float animationSpeedMultiplier; //Field offset: 0x88
	[SerializeField]
	private UILabel collectedCount; //Field offset: 0x90
	[SerializeField]
	private CardRouletteCollectedRewardsView collectedRewardsView; //Field offset: 0x98
	[SerializeField]
	private GameObject discountHolder; //Field offset: 0xA0
	[SerializeField]
	private UILabel discountLabel; //Field offset: 0xA8
	[SerializeField]
	private List<GameObject> disableOnShow; //Field offset: 0xB0
	[SerializeField]
	private LootBoxDropInfoView lootBoxDropInfoView; //Field offset: 0xB8
	private 丄丅丏上丐丏丛世丛 上丂丝丑且专三丒不; //Field offset: 0xC0
	private bool 世丞丆丝七丌世丅一; //Field offset: 0xC8
	private List<CardRouletteChestCellView> 丗丒丒丈一万东业丈; //Field offset: 0xD0
	private int 丒万丕丈丗丌丏一东; //Field offset: 0xD8
	protected IDisposable 丏上七万与丒丄丂丌; //Field offset: 0xE0
	private Coroutine 万且且专丐丏不与丘; //Field offset: 0xE8

	internal 丄丅丏上丐丏丛世丛 丂丅下丏丞丁且丆丘
	{
		 get { } //Length: 8
	}

	internal bool 上业七丗与世丁且世
	{
		 get { } //Length: 8
	}

	public CardRouletteChestView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void U_HideCollectedRewards() { }

	public void U_ShowCollectedRewards() { }

	private void 一丅且丞丒丒一丛下(丝丄世丏丂丄三丆三 丂上丟三东七世丕与) { }

	internal void 丅丞与业世七丂万丂(丄丅丏上丐丏丛世丛 丁丕丐丕丗丞三丝丁, int 万丞丗丞业丅丌丌业) { }

	private void 丆一专丝丒丗丄世一() { }

	private void 丆业丆丛且丄东丛丑() { }

	private void 三丙丁丟七丘不世丆() { }

	internal bool 丐世七专丙丒上丒东() { }

	private void 丑丁三专丑丈丘丙丝(CardRouletteChestCellView 且与专上丈万一丛丅) { }

	private void 且上丗上丝丙丗丌丆() { }

	private void 世丗一且丅七丆丄东(CardRouletteChestCellView 且与专上丈万一丛丅) { }

	private void 世丛丆与一丞丛丌丈() { }

	private void 丛下七一丝丂丗与丞() { }

	internal 丄丅丏上丐丏丛世丛 东丅三丝下丒丞丂丟() { }

	private void 丟上东不专丞上七丒() { }

	[IteratorStateMachine(typeof(丅专东丅丑丟上且丄))]
	private IEnumerator 丟丟三丝丌丆丕丏丏() { }

}
