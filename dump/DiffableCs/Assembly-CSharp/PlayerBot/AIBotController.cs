namespace PlayerBot;

internal class AIBotController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丆且丝丙专丘与丁丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20
		private float <timerChangeMelee>5__2; //Field offset: 0x28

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
		public 丆且丝丙专丘与丁丌(int <>1__state) { }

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
	private sealed class 且一丙七丝不且丕万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20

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
		public 且一丙七丝不且丕万(int <>1__state) { }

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
	private sealed class 丙丏且丁上丁专丒且 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotController <>4__this; //Field offset: 0x20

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
		public 丙丏且丁上丁专丒且(int <>1__state) { }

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

	[NotNull]
	private static readonly LinkedList<AIBotController> 世丞世丏丆七丟丑且; //Field offset: 0x0
	private static int 丄七万下丐丝世丕丁; //Field offset: 0x8
	[CanBeNull]
	private static AIBotController 且丝丐世丙丄丝丙丈; //Field offset: 0x10
	[Header("Test")]
	[SerializeField]
	internal bool useTestBehavior; //Field offset: 0x20
	private Vector3 丏丞丐丅下丒万业七; //Field offset: 0x24
	[SerializeField]
	[Space(10)]
	private 丛万三丕丈丌七丂丆 _initialBehavior; //Field offset: 0x30
	[SerializeField]
	private NavMeshAgentController _agentController; //Field offset: 0x38
	[SerializeField]
	private AIBotTargetDetector _targetDetector; //Field offset: 0x40
	public PlayerBotController playerBotController; //Field offset: 0x48
	public PlayerBotEntity myPlayerBotEntity; //Field offset: 0x50
	[SerializeField]
	[Space(10)]
	private 丛万三丕丈丌七丂丆 currentBehaviorType; //Field offset: 0x58
	private 丅东丑下与丝丞丏丐 东一与丂丘丒不东丌; //Field offset: 0x60
	private Coroutine 专丁丆世上丈丏丆不; //Field offset: 0x68
	private Coroutine 丁业丂丆丄丟丏东丈; //Field offset: 0x70
	private Coroutine 丅丁专丝丄丄丛丗且; //Field offset: 0x78
	internal bool 一丕丟丄丕东专丅且; //Field offset: 0x80
	private bool 丈丌丈丕一丞丂丄丒; //Field offset: 0x81
	private int 丁丟丒与业丝丞专丂; //Field offset: 0x84
	[Space(10)]
	public float meleeSqrRange; //Field offset: 0x88
	public float cycleTime; //Field offset: 0x8C
	public float shootcCycleTiime; //Field offset: 0x90
	public float rotationSpeedMin; //Field offset: 0x94
	public float rotationSpeedMax; //Field offset: 0x98
	private bool 丙万丒上丛业丒丗丟; //Field offset: 0x9C
	private bool 丕丙丏丝丟丏丈且七; //Field offset: 0x9D
	private float 专业丘业丂丆一丐丌; //Field offset: 0xA0
	private float 七丑丑丐丕不万丑丗; //Field offset: 0xA4
	private float 丙丁上丁三三丛丏丂; //Field offset: 0xA8
	public float timerForChangeWeaponFromMelee; //Field offset: 0xAC
	private float 丄上上业丗与丈丏丂; //Field offset: 0xB0
	private float 一专下丛丂丝丒丏万; //Field offset: 0xB4
	private Vector3 万业丐一丞丁业丝上; //Field offset: 0xB8
	private float 丐丌丅丞丑丏丏丛丌; //Field offset: 0xC4
	[Header("Walking")]
	[Space(10)]
	public float maxMoveDistance; //Field offset: 0xC8
	[Header("Skirmish")]
	public float dodgingTime; //Field offset: 0xCC
	public float dodgingSpeed; //Field offset: 0xD0
	private float 丈丛丌下丑丕上丅下; //Field offset: 0xD4
	private float 万丗一七丑不丒三丕; //Field offset: 0xD8
	private float 丑下万丁专万业丅丂; //Field offset: 0xDC
	private float 东东丐不丛不与专下; //Field offset: 0xE0
	private float 且丁丄丕一世与丗丌; //Field offset: 0xE4
	private Vector3 丈三丐丆丟万三丄丑; //Field offset: 0xE8
	private float 且丒丅丒三且东七丘; //Field offset: 0xF4
	private float 下东下丐万丈丆业丑; //Field offset: 0xF8
	private float 丗与专与丈丏丈丁一; //Field offset: 0xFC
	private float 不一丗丌丆世丄丁万; //Field offset: 0x100
	public float tepmFixPrediction; //Field offset: 0x104
	private float 丕业不丄且丆三丐一; //Field offset: 0x108
	private float 且丆上丄上东丗丈丐; //Field offset: 0x10C
	private float 业不上丙下万丘一万; //Field offset: 0x110
	private List<int> 丌世丕丆且丒丗专七; //Field offset: 0x118

	internal PlayerBotMovement 丁丛世丕且丌东丛专
	{
		 get { } //Length: 27
	}

	public float 七万丒世专丞一丗丈
	{
		 get { } //Length: 166
	}

	public 丛万三丕丈丌七丂丆 丅丛下下丐丈丐丕丏
	{
		 get { } //Length: 4
	}

	internal bool 丆万万丟东上丞丛丘
	{
		 get { } //Length: 3
	}

	private float 三丟丞东丕丞业丏丛
	{
		 get { } //Length: 7
	}

	public 丅东丑下与丝丞丏丐 下上业丁丙丐三不丏
	{
		 get { } //Length: 5
	}

	internal 丄丑一丌三与丏丁丗 下丗丑上丅丂专丁下
	{
		 get { } //Length: 27
	}

	internal Vector3 丏上下丒丂丄丌丏七
	{
		 get { } //Length: 70
	}

	private bool 丏专世丑丙丏不丒丟
	{
		 get { } //Length: 83
	}

	internal 丏丟丂丒丗丌丙丑下 丏丟丂丒丗丌丙丑下
	{
		 get { } //Length: 38
	}

	public float 丒与丟七不丁丌上丞
	{
		 get { } //Length: 167
	}

	internal bool 丗三丌三丙且丟丆丐
	{
		 get { } //Length: 167
	}

	public float 丗业上丛丆丅丈丝专
	{
		 get { } //Length: 7
	}

	private int 丕三丆七下丁丛丏丂
	{
		 get { } //Length: 84
	}

	public float 丘丆三丞东业丗不丗
	{
		 get { } //Length: 7
	}

	internal NavMeshAgentController 丙不丅丞丘一专丞丝
	{
		 get { } //Length: 5
	}

	private bool 丙专丑丁万丏丑丌丏
	{
		 get { } //Length: 7
	}

	private float 丛一丈三七丕丌世与
	{
		 get { } //Length: 7
	}

	private float 丞丁丕丆业丞世世一
	{
		 get { } //Length: 178
	}

	internal int 丞丙与丆丛七丟丆三
	{
		 get { } //Length: 7
		 set { } //Length: 17
	}

	internal bool 丟丟丘丘专三丘一丁
	{
		 get { } //Length: 38
	}

	private static AIBotController() { }

	public AIBotController() { }

	private void Awake() { }

	public void CancelTarget() { }

	public 丅东丑下与丝丞丏丐 get_CurrentBehavior() { }

	public 丛万三丕丈丌七丂丆 get_CurrentBehaviorType() { }

	public float get_maxRandomValueForAim() { }

	public float get_maxTimeInThisState() { }

	public float get_MinRandomValueForAim() { }

	public float get_moveSpeed() { }

	[CanBeNull]
	public AIBotController GetBotToUpdateInCurrentFrame() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void Update() { }

	internal float 丁一丄且与东下丂丗() { }

	private float 丁丅且丈丏丕专七丛() { }

	internal void 丁上丗丗丈万丁一丗(int 丄丞丘丝丁丑丒丕上) { }

	private float 丂七丐世不丗丐丁丂(float 七丁三丆世不东七丂) { }

	[IteratorStateMachine(typeof(丆且丝丙专丘与丁丌))]
	private IEnumerator 丂万一且七业与世业() { }

	internal void 丂丏不下丗丌三丄专(float 不丏丅一丟丄一丟丕) { }

	private 丛万三丕丈丌七丂丆 丂丗世丟丘专万下丕() { }

	private void 丂丝丙丝业一丙丈丗() { }

	internal float 七丏丙丐东丕世业业() { }

	internal Vector3 七丒丄下丌丅丏丄丅() { }

	private Vector3 七丙万丒丝丝丒业丘() { }

	private float 七丛与东且丏业丄丑() { }

	internal int 丄丑丟丂丅丒三不丆() { }

	private void 丄丞丐上丘丌专且丏() { }

	internal void 丅且万丕丐丁三丐丑(float 不丏丅一丟丄一丟丕) { }

	private float 丅丝三丞下丘丏丕丕() { }

	[IteratorStateMachine(typeof(且一丙七丝不且丕万))]
	private IEnumerator 丆七丑七丞丙七丗三() { }

	internal int 丆丆上丙丄专世丁专() { }

	internal void 丆丏丑丘且上丙不丘(float 不丏丅一丟丄一丟丕) { }

	private float 丆丒下丂丆丑丒东丒() { }

	internal bool 丆丕且丝丅不丟丝丐() { }

	internal List<string> 丆业丏不丆丄丆丄丛() { }

	internal 丏丟丂丒丗丌丙丑下 丈一七丙丘丗七专丄() { }

	internal bool 丈七丄下丘丕上东丝() { }

	internal bool 丈丛丅上一丂丙丟丟() { }

	internal void 三丁丟丌丈丌丁丕丘(int 丁丗世下七丒丑丏丒) { }

	internal bool 上丌丌丝丅丁丞丝丏(bool 且丆东丂且丛不丟丘) { }

	internal void 上丐丙丘丙丆世丞世() { }

	[IteratorStateMachine(typeof(丙丏且丁上丁专丒且))]
	private IEnumerator 下丄三丂一丈一三万() { }

	internal bool 下与丈丙丆下不万丕() { }

	internal bool 丌三丝丘丞丂专丛世() { }

	internal void 不一与一一丈丏专丄(float 且丆上丄上东丗丈丐, float 业不上丙下万丘一万) { }

	internal bool 不万丂丝丄且下东下() { }

	private 丛万三丕丈丌七丂丆 不丝丕丟专丙且丙丏() { }

	internal int 与丄丕丐丐丕丁丌一() { }

	internal float 丏丅专丗丞且东丏七() { }

	private 丛万三丕丈丌七丂丆 丑万丟丂不且丄丟专() { }

	internal float 丑上上丕丅丐丕不三() { }

	internal PlayerBotMovement 丒丂丙丛丕丐丞丆丅() { }

	private void 丒三丑丙专丘丌丞丙() { }

	internal void 丒丌丗丒丌与丈与万(丛万三丕丈丌七丂丆 丌三丑七丅丞丕丌专) { }

	internal bool 丒丐丟丗且丌一丄丟() { }

	internal float 丒业一丝业丕丒丑丗() { }

	internal void 专世丗专专万丁丅专(List<int> 丌世丕丆且丒丗专七) { }

	internal bool 专丝下丒且丑丙不万() { }

	internal bool 丗丈丌不与丂丞丅业() { }

	private void 且丆丝丌丌专丗上丌() { }

	internal bool 丕万丅世丙丈丅丌业() { }

	internal bool 丕丘一下下丕丐东丁() { }

	internal void 世七万丛三上且丟丙(丄丑一丌三与丏丁丗 丂丘丒丟丑东丌丟业) { }

	internal 丄丑一丌三与丏丁丗 世丅丈上丄上与下丏() { }

	internal bool 世丐上丑丞丏丗不丙(out 三专与不丞东且丑丒 丆丘下丐丑与丌丅丟) { }

	private bool 丘丈丟专丂专一丙丑() { }

	internal bool 丘专丏丂丟丈世丌丗() { }

	private int 丙专丌且业与丘七丒() { }

	internal void 丙丞且丝世丞丁丒丐() { }

	internal NavMeshAgentController 业万不丌七丙下一丏() { }

	internal float 丛丂不万七业丛与上() { }

	internal float 丛丂丝下丞丒丒世丌() { }

	internal bool 丛七丌丌业丆三丑不() { }

	internal int 丛上丈丞丏且丞丟丞() { }

	internal Vector3 东与东丝丒丆三三专() { }

	internal bool 丝丁丐万专丂丞上一() { }

	private Vector3 丝业七丝东丂七丅丐(Vector3 丝丈丑专业丘丅丞三, float 丐丕丘丘业上与丘丈) { }

	internal bool 丝丝业丅下丄丝业下() { }

	internal bool 丞专东上丝丅丘丘丆() { }

	internal bool 丞丛万丄丛丙丏三一() { }

	internal List<string> 丞丞三世丙丏业丐下() { }

	private bool 丟七丂丑万丒丄下丐() { }

	internal void 丟丘东上丝三丏万且() { }

}
