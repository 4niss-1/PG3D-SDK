namespace PlayerBot;

internal class AIBotController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丁七专且丏丗东丗下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20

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
		public 丁七专且丏丗东丗下(int <>1__state) { }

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
	private sealed class 丑上三东丐丙不丛丁 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20
		private float <timerChangeMelee>5__2; //Field offset: 0x28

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
		public 丑上三东丐丙不丛丁(int <>1__state) { }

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
	private sealed class 丙丈丏丛丂丁丌丂丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20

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
		public 丙丈丏丛丂丁丌丂丈(int <>1__state) { }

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

	[NotNull]
	private static readonly LinkedList<AIBotController> 丈万丂世丛不与丘丐; //Field offset: 0x0
	private static int 上丗万丄七丙东丞专; //Field offset: 0x8
	[CanBeNull]
	private static AIBotController 丁丐世丁一丒业丘丁; //Field offset: 0x10
	[Header("Test")]
	[SerializeField]
	internal bool useTestBehavior; //Field offset: 0x20
	private Vector3 丐世丙丂丞丙丙东丄; //Field offset: 0x24
	[SerializeField]
	[Space(10)]
	private 万丒丒丐丈丅一上丝 _initialBehavior; //Field offset: 0x30
	[SerializeField]
	private NavMeshAgentController _agentController; //Field offset: 0x38
	[SerializeField]
	private AIBotTargetDetector _targetDetector; //Field offset: 0x40
	public PlayerBotController playerBotController; //Field offset: 0x48
	public PlayerBotEntity myPlayerBotEntity; //Field offset: 0x50
	[SerializeField]
	[Space(10)]
	private 万丒丒丐丈丅一上丝 currentBehaviorType; //Field offset: 0x58
	private 丞万一丝丞丏丕丕丑 且上丈万丑丛业万丐; //Field offset: 0x60
	private Coroutine 丑丘丐丅三丐丌丅三; //Field offset: 0x68
	private Coroutine 万万丈丟丝且丁且丗; //Field offset: 0x70
	private Coroutine 丐下丐丁三丘业丑丂; //Field offset: 0x78
	internal bool 丙丅丕丅丄丌丁丂不; //Field offset: 0x80
	private bool 专万万丗丞丟丝丂丏; //Field offset: 0x81
	private int 东世七丙丈且丈丟三; //Field offset: 0x84
	[Space(10)]
	public float meleeSqrRange; //Field offset: 0x88
	public float cycleTime; //Field offset: 0x8C
	public float shootcCycleTiime; //Field offset: 0x90
	public float rotationSpeedMin; //Field offset: 0x94
	public float rotationSpeedMax; //Field offset: 0x98
	private bool 丗丙东不下丌丏丌下; //Field offset: 0x9C
	private bool 七丘丑七丌丞丅七东; //Field offset: 0x9D
	private float 世不丕与丝且不丘丛; //Field offset: 0xA0
	private float 丛且丛业丏丛不丈丙; //Field offset: 0xA4
	private float 丘与丗不上世下专丆; //Field offset: 0xA8
	public float timerForChangeWeaponFromMelee; //Field offset: 0xAC
	private float 上与丑一丘上世丕与; //Field offset: 0xB0
	private float 丕丌丛丆丄丝与丕丒; //Field offset: 0xB4
	private Vector3 丗丟丒丝丕丑丄丑丌; //Field offset: 0xB8
	private float 丐丛丄丘不丂丅丟万; //Field offset: 0xC4
	[Header("Walking")]
	[Space(10)]
	public float maxMoveDistance; //Field offset: 0xC8
	[Header("Skirmish")]
	public float dodgingTime; //Field offset: 0xCC
	public float dodgingSpeed; //Field offset: 0xD0
	private float 丒丝丅丈世丕专丌丅; //Field offset: 0xD4
	private float 丒丝丂丁丟丞丘丅七; //Field offset: 0xD8
	private float 丒一上一丟丒丞丗业; //Field offset: 0xDC
	private float 丈丙丐丘丞丕业业不; //Field offset: 0xE0
	private float 世上东三丏且三丈丁; //Field offset: 0xE4
	private Vector3 东丏丈且丛世丝丘专; //Field offset: 0xE8
	private float 且丟专东丆七一丗上; //Field offset: 0xF4
	private float 丒丛与丕丛业丝丞丝; //Field offset: 0xF8
	private float 丁丌丐丟丟丛丟丅丒; //Field offset: 0xFC
	private float 丟七丟丄丄丘丂三丗; //Field offset: 0x100
	public float tepmFixPrediction; //Field offset: 0x104
	private float 丝七上丝七业丂丗丅; //Field offset: 0x108
	private float 丈丅且丄丄丌丟下与; //Field offset: 0x10C
	private float 丟七丘丙七万不丂丑; //Field offset: 0x110
	private List<Int32> 丆不三一东丌且东业; //Field offset: 0x118

	internal NavMeshAgentController 一丘丏丏丅不不丑丆
	{
		internal get { } //Length: 5
	}

	public 万丒丒丐丈丅一上丝 丁丆世上丟丐不一丛
	{
		 get { } //Length: 4
	}

	internal 业不且丄上丆且丑丒 丄万丆万丝丛丅丂丐
	{
		internal get { } //Length: 27
	}

	internal bool 上丑丙丁丑世丕丗丅
	{
		internal get { } //Length: 167
	}

	private float 丌丁丐丄丆丒丞丘丒
	{
		private get { } //Length: 7
	}

	private float 不丆丒且丙业丁丈三
	{
		private get { } //Length: 7
	}

	public float 与东丛丝丕一丒丄丌
	{
		 get { } //Length: 7
	}

	public 丞万一丝丞丏丕丕丑 丏世三不丐丟丅且三
	{
		 get { } //Length: 5
	}

	internal 丑丟丞上丕丗丁丄丑 丑丟丞上丕丗丁丄丑
	{
		internal get { } //Length: 38
	}

	internal bool 专一下七丄丆丙不丟
	{
		internal get { } //Length: 3
	}

	internal int 专丅丈且丈且万丗下
	{
		internal get { } //Length: 7
		internal set { } //Length: 17
	}

	private float 专与丐丝丙七且丅丕
	{
		private get { } //Length: 178
	}

	internal bool 专丗丆丈丏三丆丝丏
	{
		internal get { } //Length: 38
	}

	private bool 丗丕丐丟业世专业丆
	{
		private get { } //Length: 83
	}

	public float 且丟丒业丝与专万丕
	{
		 get { } //Length: 166
	}

	internal PlayerBotMovement 丘专丕丆丛丘丑丙丌
	{
		internal get { } //Length: 27
	}

	public float 丘丝下上七与丈丝七
	{
		 get { } //Length: 167
	}

	private int 丙三世上丈丈丞丙丄
	{
		private get { } //Length: 84
	}

	private bool 丝三丄丅丅丂东世万
	{
		private get { } //Length: 7
	}

	public float 丝丘与不且一丗丛下
	{
		 get { } //Length: 7
	}

	internal Vector3 丟丁丁专丄万丆丛业
	{
		internal get { } //Length: 70
	}

	private static AIBotController() { }

	public AIBotController() { }

	private void Awake() { }

	public void CancelTarget() { }

	public 丞万一丝丞丏丕丕丑 get_CurrentBehavior() { }

	public 万丒丒丐丈丅一上丝 get_CurrentBehaviorType() { }

	public float get_maxRandomValueForAim() { }

	public float get_maxTimeInThisState() { }

	public float get_MinRandomValueForAim() { }

	public float get_moveSpeed() { }

	[CanBeNull]
	public AIBotController GetBotToUpdateInCurrentFrame() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void Update() { }

	private float 一一三丗三一丝丛丌() { }

	internal float 一丅丂丙上下丙丅丘() { }

	internal int 一丝丅与与万上丁丗() { }

	private void 丂下丁且东业丄丅东() { }

	internal float 丂丐丁丘不丑世三丒() { }

	internal bool 丂业一丞与丁丈下不() { }

	internal bool 七下上丐丘丗丆丄三() { }

	internal bool 丄丁万丒丞丈与丟丒() { }

	internal void 丄七丗七丌七且万与(业不且丄上丆且丑丒 丅丈丒丕丏一丞万丞) { }

	private void 丄丅丈丅与丞丞一丆() { }

	private Vector3 丄丟丘七上丕三丑三() { }

	internal bool 丆丆丑业丆丕丁丅丂() { }

	internal void 丆上不世一丙丝丛下(float 三上丞丁丆丅一丘丌) { }

	internal int 丆下万丐世丄丞丐三() { }

	private 万丒丒丐丈丅一上丝 丆不世专丝世世丂一() { }

	internal void 丆丏世丙业丆丛丒东(float 三上丞丁丆丅一丘丌) { }

	[IteratorStateMachine(typeof(丁七专且丏丗东丗下))]
	private IEnumerator 万丆不丌丑丂与丁七() { }

	private bool 丈丁丝一丞丈丅七丆() { }

	private float 丈且下上业下丐三七() { }

	internal bool 丈东丑丒丝东万丝丆() { }

	internal 丑丟丞上丕丗丁丄丑 下丏丅业丈丄与丟七() { }

	private int 下世且不丐丒万丌丛() { }

	private float 下世东丈且丄丝丘业(float 一丘丄一丆三丛丝丏) { }

	internal float 下世东丕世丙东东丙() { }

	internal bool 下丙下丗丈下一丞丆() { }

	internal void 丌丄丑丁七七且丕上(float 三上丞丁丆丅一丘丌) { }

	internal List<String> 丌丌专与丕专丗七不() { }

	private float 丌业七丏丐一一丒丙() { }

	internal void 丌业下丆世丗三丞七() { }

	internal List<String> 不丌丅一丑下丆与丑() { }

	internal void 不与下丝丌丝丙三丛() { }

	private float 与丆丞丞不丒丒东上() { }

	internal void 与不丄丙上一丄三七(int 丒丂丐丘丂三丅丐丕) { }

	internal Vector3 与丒丆丕不且丑丝丈() { }

	internal void 丏丌业丙丁丘丁下东() { }

	internal bool 丏且七且东丂与丂丝() { }

	private void 丐丕丈丏一万丑丅丘() { }

	internal int 丑丌业丈丕丏丞下不() { }

	internal float 丑不丘三丘三专且下() { }

	internal void 丑丕丂丂丄丝丙丒丁(List<Int32> 丆不三一东丌且东业) { }

	internal bool 丒下丝三丐丈丞与不() { }

	internal float 丒丕七且与丅丐丈与() { }

	internal bool 丒丛丕万丈丄业丕七() { }

	private bool 专一上丗东丆丘丙丝() { }

	internal 业不且丄上丆且丑丒 专丁丁丌丙丄与丆专() { }

	internal PlayerBotMovement 专丁丞丞丗丙且丅丗() { }

	internal bool 专丄丂丞丟丌丅七丂() { }

	internal bool 专丝丟丕丏丁丑不丐() { }

	[IteratorStateMachine(typeof(丑上三东丐丙不丛丁))]
	private IEnumerator 丗丄丝上丆丙丕丁一() { }

	internal bool 丗丒世不丛万上丁丈() { }

	internal bool 且丆丘与万世丒丑不(bool 丘三万丒丞丂丗东丘) { }

	internal bool 且丈世世一丝业丑丆() { }

	private void 且丐三专上丄专专下() { }

	internal void 且丐世东七丆丆七下(float 丈丅且丄丄丌丟下与, float 丟七丘丙七万不丂丑) { }

	internal float 丕下丟丁丌丄世丈丗() { }

	private 万丒丒丐丈丅一上丝 世与且丐业丂丆丗丒() { }

	internal bool 世丛丗丏丌丕丈下丅() { }

	internal void 丘万丘丂丘万且丒丕(万丒丒丐丈丅一上丝 丏丌丂丑世丆丞丆不) { }

	internal float 丘丈丟丏专丙业丑下() { }

	internal bool 丘专万三丘七丝丞且() { }

	private Vector3 丘世丕丏世丏上丛下(Vector3 丑丗丞且丈丆且丁丑, float 三下丑不东东丘东丑) { }

	internal bool 丙丗丕业丗世与丏丁() { }

	internal void 业东丙一业业与丑丒(int 与丏世丙丗上下世丗) { }

	internal bool 丛下与一丝世丈丆丘(out 丆一专丅丏一丂丞丒 丏丏专且丆七与丁丈) { }

	[IteratorStateMachine(typeof(丙丈丏丛丂丁丌丂丈))]
	private IEnumerator 东与上丏业专万不万() { }

	internal Vector3 东且专丘丄且丙业业() { }

	internal NavMeshAgentController 东丛丏丑丟专丆丐丌() { }

	internal int 丝七丗丕下丐上且一() { }

	internal bool 丝万丈丕丞丕丙丙上() { }

	private 万丒丒丐丈丅一上丝 丟三丝丙万丗丄丄丟() { }

}
