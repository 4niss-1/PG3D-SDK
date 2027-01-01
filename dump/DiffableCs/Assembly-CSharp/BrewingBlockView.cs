//Type is in global namespace

internal sealed class BrewingBlockView : BaseProgressView
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丞业业丒万丕丂不丆, string> <>9__48_0; //Field offset: 0x8
		public static Func<ParticleSystem, bool> <>9__68_0; //Field offset: 0x10
		public static Func<Animation, bool> <>9__68_1; //Field offset: 0x18
		public static Func<ParticleSystem, bool> <>9__68_2; //Field offset: 0x20
		public static Func<Transform, bool> <>9__68_3; //Field offset: 0x28
		public static Func<UITweener, bool> <>9__75_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool 七七丝丞丏与万丌丈(ParticleSystem x) { }

		internal bool 万七丂万丏丂丆三专(Animation x) { }

		internal bool 丏丈丝上与业丛丟七(UITweener tweener) { }

		internal bool 丒万与一丂丗世丝丝(ParticleSystem x) { }

		internal string 专业业三七丏三不丐(丞业业丒万丕丂不丆 ingredient) { }

		internal bool 且下丗丒业七丂且丆(Transform x) { }

	}

	internal sealed class FlyRefs
	{
		[SerializeField]
		internal GameObject root; //Field offset: 0x10
		[SerializeField]
		internal UITexture texture; //Field offset: 0x18
		[SerializeField]
		internal TweenPosition position; //Field offset: 0x20

		public FlyRefs() { }

	}

	internal sealed class IngredientChipRefs
	{
		[SerializeField]
		internal GameObject root; //Field offset: 0x10
		[SerializeField]
		internal InventoryItemView item; //Field offset: 0x18
		[SerializeField]
		internal UILabel countLabel; //Field offset: 0x20
		[SerializeField]
		internal GameObject frameMissing; //Field offset: 0x28

		public IngredientChipRefs() { }

	}

	internal sealed class RecipeSlotRefs
	{
		[SerializeField]
		internal GameObject root; //Field offset: 0x10
		[SerializeField]
		internal InventoryItemView item; //Field offset: 0x18
		[SerializeField]
		internal UITexture icon; //Field offset: 0x20
		[SerializeField]
		internal UILabel countLabel; //Field offset: 0x28
		[SerializeField]
		internal UIBasicSprite countBar; //Field offset: 0x30
		[SerializeField]
		internal GameObject check; //Field offset: 0x38

		public RecipeSlotRefs() { }

	}

	private struct 一丒丟不丂丐丒丅业
	{
		internal Vector3 专丂下不三丛专七上; //Field offset: 0x0
		internal Texture 丛丟东世丈三不上丘; //Field offset: 0x10

	}

	[CompilerGenerated]
	private sealed class 七且丝不东三丝专业
	{
		public int group; //Field offset: 0x10
		public BrewingBlockView <>4__this; //Field offset: 0x18
		public Func<UITweener, float> <>9__2; //Field offset: 0x20

		public 七且丝不东三丝专业() { }

		internal bool 丏丛丒丒丘东丐丝上(UITweener tweener) { }

		internal float 丑丁丈丟万与七丅丅(UITweener tweener) { }

		internal float 丝万七丐上丌专丟丘(UITweener tweener) { }

	}

	[CompilerGenerated]
	private sealed class 下且丙丛丂丝丅丗丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BrewingBlockView <>4__this; //Field offset: 0x20
		public List<一丒丟不丂丐丒丅业> flight; //Field offset: 0x28
		private float <duration>5__2; //Field offset: 0x30
		private float <dropDelay>5__3; //Field offset: 0x34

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
		public 下且丙丛丂丝丅丗丄(int <>1__state) { }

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
	private sealed class 丌东与丕丌丝丏丟丁
	{
		public int index; //Field offset: 0x10

		public 丌东与丕丌丝丏丟丁() { }

		internal bool 丂丗丆且丄丗丞下丌(丞业业丒万丕丂不丆 ingredient) { }

	}

	[CompilerGenerated]
	private sealed class 与三丌丗三丞业丟丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float duration; //Field offset: 0x20
		public BrewingBlockView <>4__this; //Field offset: 0x28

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
		public 与三丌丗三丞业丟丈(int <>1__state) { }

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

	internal const int 丗不丁丞三三丈不丙; //Field offset: 0x0
	internal const string 一丂上丙丄东丏丕不; //Field offset: 0x0
	internal const string 一一丛与业丛丐丒丞; //Field offset: 0x0
	internal const string 丆上丟上丂丐丕丅世; //Field offset: 0x0
	internal const float 丛丞七丝丅丄丕丙专; //Field offset: 0x0
	internal const float 丏东丆专丟丈业丁且; //Field offset: 0x0
	internal const int 不丝东丐丘且丝丐丁; //Field offset: 0x0
	internal const int 七丄世丟丌世丒丝丛; //Field offset: 0x0
	internal const float 业丘且不丒丆丁丒且; //Field offset: 0x0
	internal const float 上业七业专东丂与丌; //Field offset: 0x0
	internal const float 丒丅丐上一万下万一; //Field offset: 0x0
	internal const float 一丄丆东丞丗丕一丒; //Field offset: 0x0
	internal const float 丆丌专丂东万丌世丌; //Field offset: 0x0
	internal const float 丝业丛万丑丁世丟七; //Field offset: 0x0
	internal const int 万与丆丄丄丛且一业; //Field offset: 0x0
	[SerializeField]
	private UIWidget recipeBubble; //Field offset: 0x138
	[SerializeField]
	private UIGrid recipeGrid; //Field offset: 0x140
	[SerializeField]
	private RecipeSlotRefs[] recipeSlots; //Field offset: 0x148
	[SerializeField]
	private IngredientChipRefs[] ingredientChips; //Field offset: 0x150
	[SerializeField]
	private FlyRefs[] flies; //Field offset: 0x158
	[SerializeField]
	private UITweener[] cauldronTweens; //Field offset: 0x160
	[SerializeField]
	private UIKitButton brewButton; //Field offset: 0x168
	[SerializeField]
	private List<GameObject> enableIfRecipeCollected; //Field offset: 0x170
	[SerializeField]
	private Color enoughColor; //Field offset: 0x178
	[SerializeField]
	private Color missingColor; //Field offset: 0x188
	[SerializeField]
	private Color emptyColor; //Field offset: 0x198
	[SerializeField]
	private float emptyIconAlpha; //Field offset: 0x1A8
	private readonly Dictionary<UITweener, float> 一与丌下且东上且丟; //Field offset: 0x1B0
	private readonly Dictionary<UILabel, Color> 丆下丛万丌专丞不下; //Field offset: 0x1B8
	private 丗世一上丄一丗丅专 三丌且业丑丑丗丘上; //Field offset: 0x1C0
	private List<一丒丟不丂丐丒丅业> 一丁丙丙丂一不七丄; //Field offset: 0x1C8
	private List<丅万丟丂丆丙且一丂> 丂与且丝丅丘丞一不; //Field offset: 0x1D0
	private Coroutine 丈上与丄丟丝一世丈; //Field offset: 0x1D8
	private Coroutine 丒东丑丆下与且丆丆; //Field offset: 0x1E0
	private float 且丆上丑三专下专丞; //Field offset: 0x1E8
	private string 世丙万丕丁一丑上不; //Field offset: 0x1F0
	private Animation 丘丄丂丒丆专不丄七; //Field offset: 0x1F8
	private ParticleSystem[] 丌丄专丐丒丑下丘丑; //Field offset: 0x200

	internal 丗世一上丄一丗丅专 下丏丂丁丁不下丝一
	{
		 get { } //Length: 8
	}

	public BrewingBlockView() { }

	private void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	private void 一与丑丗且丆丕不丕() { }

	private void 丁丙上丁丘丄世丅丗() { }

	private void 丂丝业丂三东丆丁丌(丗世一上丄一丗丅专 丝业丙丁丗丄丕丄丏, List<丞业业丒万丕丂不丆> 丄丝丆丂丝丏专丂丒) { }

	private static void 七丂丏东丑丘丅三东(List<丅万丟丂丆丙且一丂> 下丘世丝丝丄且丁丁) { }

	internal static bool 丄与丘丘且与丆丕丘(丞业业丒万丕丂不丆 丗丈丅上丙一丞不业) { }

	internal override void 丅丞与业世七丂万丂(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	internal override void 丆一专丝丒丗丄世一() { }

	private void 万丑丑三万专丂丐丞(专丟七世丞丙丈不丐 丛东不丘丆丘丛丒丑) { }

	private void 丈丐丅七下不丏丛丏(List<丞业业丒万丕丂不丆> 丑一上丅七丝丑丛丆, int 丅丅丅丟丙丐丘丕丂) { }

	private void 三丁丒上丝万丌丝丌(丗世一上丄一丗丅专 世丛专丟丆丑与与丄) { }

	private void 三丅丄丌下丙丈丝丐(RecipeSlotRefs 丝丄丅丏丕七丏丙与) { }

	private float 下丅丐丑上丗丗丘上(UITweener[] 丛万丟一丕丏丒丏三, int 丘东丆丐丐与三业丗, int 世世七丄丑丛丂与专, float 一一业上业丗丗世丟) { }

	private void 下丝丈丒丂丞丟业丒(float 不丅七丞与丕丘丙丐) { }

	internal static float 丌下七业丛丂丞丗丝(float 不丅七丞与丕丘丙丐, float 不丁七丅丅丒丙万七) { }

	private List<一丒丟不丂丐丒丅业> 丌丌丂丗丛丘万下丛() { }

	internal static float 与业丆下不上三丙专(int 丅丅丅丟丙丐丘丕丂) { }

	private void 与丟上丒丕丝世不丞() { }

	[IteratorStateMachine(typeof(下且丙丛丂丝丅丗丄))]
	private IEnumerator 丐一东一丄丞东丝七(List<一丒丟不丂丐丒丅业> 万万丌丑专丑丁且丏) { }

	private void 丐丅丅与世上东丅丄() { }

	private void 丐下丕丗丄丐上与丌(丟丙且丝丘丘丆下不 不丈丘丙丐丆丅一丆) { }

	internal static string 丐世丑丅丟业上业丘(List<丞业业丒万丕丂不丆> 丑一上丅七丝丑丛丆) { }

	internal static int 丑丗且与丛丅丒丂丕(丗世一上丄一丗丅专 世丛专丟丆丑与与丄, int 丈不丂丑丕丘丙丒上) { }

	private void 专万丂三丈丐丈与丕(List<丞业业丒万丕丂不丆> 丑一上丅七丝丑丛丆) { }

	private void 专丙丟丝丟丌丏三丙() { }

	private float 丕丐丒东丌丞三丛丑(int 丘丙丝与专丆东丞丘) { }

	private void 世丁丈万丄丄丒上丈(与下丂三丝不七丌丈 丆业丛丏丂丕丆三丌) { }

	internal static float 世与世丛丙丘丆丐丄(int 世世七丄丑丛丂与专, float 一一业上业丗丗世丟, float 丄丛丙丐丁与丙专万) { }

	private void 丛丁丛三万上业万丆() { }

	private void 丛丒丞丛丏东丄丂七() { }

	internal 丗世一上丄一丗丅专 丛丗丄丒且丈丟丘一() { }

	private void 东万丟丟丕丞丌不丗() { }

	private void 东不丑丕丝丄丙下下(RecipeSlotRefs 丝丄丅丏丕七丏丙与, 丞业业丒万丕丂不丆 丗丈丅上丙一丞不业) { }

	internal static int 东专丘丟丁专丗丂与(int 丅丅丅丟丙丐丘丕丂) { }

	private void 丝丑不七丙下丟三万(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

	private float 丝世东与丄丐丙且丁(List<一丒丟不丂丐丒丅业> 万万丌丑专丑丁且丏) { }

	[IteratorStateMachine(typeof(与三丌丗三丞业丟丈))]
	private IEnumerator 丞一丂丕东丘丐业专(float 不丅七丞与丕丘丙丐) { }

	[CompilerGenerated]
	private float 丟丙业丆丘丗东丛万(UITweener 七丕丄业丄丙丟丟丁) { }

}
