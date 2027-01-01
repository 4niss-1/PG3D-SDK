//Type is in global namespace

internal class PlayerBotMovement : VTableHolder
{
	private enum 丁世七且丙丗与世丘
	{
		Once = 0,
		RepeatSingle = 1,
		Walking = 2,
	}

	[CompilerGenerated]
	private sealed class 上一一三丒与丙万丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerBotMovement <>4__this; //Field offset: 0x20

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
		public 上一一三丒与丙万丏(int <>1__state) { }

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
	private sealed class 东丅丆丝丌丒丆丙丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerBotMovement <>4__this; //Field offset: 0x20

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
		public 东丅丆丝丌丒丆丙丘(int <>1__state) { }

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
	private sealed class 丟丄丛丌一业丞业丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NavMeshAgent agent; //Field offset: 0x20
		public PlayerBotMovement <>4__this; //Field offset: 0x28
		private Vector3 <startPos>5__2; //Field offset: 0x30
		private Vector3 <endPos>5__3; //Field offset: 0x3C
		private float <normalizedTime>5__4; //Field offset: 0x48
		private float <heightParabola>5__5; //Field offset: 0x4C
		private float <durationParabola>5__6; //Field offset: 0x50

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
		public 丟丄丛丌一业丞业丝(int <>1__state) { }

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

	internal static float 丁下丗上上丝丏丑丛; //Field offset: 0x0
	private static List<PlayerBotPath> 万丏一丞上世丆丐丆; //Field offset: 0x8
	[SerializeField]
	private PlayerBotController playerBotController; //Field offset: 0x30
	internal FirstPersonControlSharp 不丆丝丛丌丏且丌丌; //Field offset: 0x38
	internal PlayerSynchStream 上三万丁丏丑万丆丞; //Field offset: 0x40
	private 丙上上与丟万丅丝丞 丄与下东丐丈丈丗丙; //Field offset: 0x48
	private 丙上上与丟万丅丝丞 七专三丗丂丝下丛下; //Field offset: 0x50
	private PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x58
	private Vector3 丝丗丒丛丆丏丁丆三; //Field offset: 0x60
	[Header("AutoJumping")]
	[SerializeField]
	private float jumpNeededDeltaHeight; //Field offset: 0x6C
	[SerializeField]
	private float jumpPossibleDeltaHeight; //Field offset: 0x70
	[Range(0, 100)]
	[SerializeField]
	private int jumpWhenPossibleChance; //Field offset: 0x74
	[SerializeField]
	private float jumpNeededAngle; //Field offset: 0x78
	[SerializeField]
	private float jumpSpeed; //Field offset: 0x7C
	[SerializeField]
	private float jumpCheckDistance; //Field offset: 0x80
	private bool 且丗一丗下业丟丝丈; //Field offset: 0x84
	private float 专丂丂世丏世下丈丌; //Field offset: 0x88
	private float 一业丏丅丘三丅与丕; //Field offset: 0x8C
	private float 不丅上丛丙下七丒丗; //Field offset: 0x90
	private bool 三丌丆一上丑丏丘丌; //Field offset: 0x94
	private PlayerBotEntity 丕丄丌且丘丗丞万丞; //Field offset: 0x98
	private bool 丏丙丏下且丕丘丄一; //Field offset: 0xA0
	private bool 三丛丄丒下丕七专丂; //Field offset: 0xA1
	private Vector2 丙丙东业下下丗丐丛; //Field offset: 0xA4
	private bool 丐上丁东丟丙丌丐丛; //Field offset: 0xAC
	private float 丝丁丗一丞丟丑世丒; //Field offset: 0xB0
	private Vector2 丌丅业丘不世丁丈丑; //Field offset: 0xB4
	private float 丟上上且丑专世不专; //Field offset: 0xBC
	private bool 丏上七七七上丌丙丗; //Field offset: 0xC0
	private float 丕七丄三丆上一三丝; //Field offset: 0xC4
	private bool 丘丄东上丆丛丅三七; //Field offset: 0xC8
	[Header("Paths testing")]
	[SerializeField]
	private PlayerBotPath currentPath; //Field offset: 0xD0
	[SerializeField]
	private bool pathsTestingEnabled; //Field offset: 0xD8
	[SerializeField]
	private 丁世七且丙丗与世丘 repeatType; //Field offset: 0xDC
	[SerializeField]
	private float pointReachedDistance; //Field offset: 0xE0
	private bool 丆丆丄下丏丁丁丂下; //Field offset: 0xE4
	private int 七丝丞不丌丂丑下丂; //Field offset: 0xE8
	private float 丄丑与丙丆世丐丌丞; //Field offset: 0xEC
	private PlayerBotPathWayPoint 丐丗丐丛丈丟上丏丈; //Field offset: 0xF0

	private bool 七下丏与丟丞下三下
	{
		 get { } //Length: 95
	}

	internal Vector3 丐丂专丕丂万丟世丘
	{
		 get { } //Length: 371
		 set { } //Length: 234
	}

	private static PlayerBotMovement() { }

	internal PlayerBotMovement() { }

	private void Awake() { }

	private void FixedUpdate() { }

	private void OnMasterClientSwitched(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	private void Update() { }

	internal void 丁七且丌丞上丏丟与(PlayerSynchStream 上三万丁丏丑万丆丞) { }

	private void 丄一专丂丏丁三上丙() { }

	[IteratorStateMachine(typeof(东丅丆丝丌丒丆丙丘))]
	private IEnumerator 万丈且世丝丌丕且且() { }

	private void 万不丕丒与业世丝丙() { }

	internal void 丈且丈世丂世且丅丅(FirstPersonControlSharp 不丆丝丛丌丏且丌丌) { }

	internal void 下丐三与丘丂丐东丌(float 三丙丑丕业丏丈专丛) { }

	internal void 下丙丘三丈丝丘一三(丙上上与丟万丅丝丞 丘丕丏丛丈丏一与丞) { }

	internal void 丌丄丗丙丝丛丈丁七() { }

	private void 丌丕丂东专丄丅丂丅() { }

	private void 丌丘丞丄丙丐丐丝专(object[] 三丅丞丐丗丑丞丙丈) { }

	internal void 丒丑丁与丆丞东丕专() { }

	internal void 专七丒丑万丈东专与() { }

	internal void 丗七三与专丅丂且丄(Vector3 丁丗世下七丒丑丏丒) { }

	private void 且丅世丐丗丛且东七(PlayerBotPath 不专丗一三丕丏三七) { }

	internal void 丕丒七上丘丝丗丞业() { }

	[IteratorStateMachine(typeof(上一一三丒与丙万丏))]
	private IEnumerator 丙丄丅丈下丕丈且丄() { }

	private PlayerBotPath 丛丁世万专一三丆丑(PlayerBotPathWayPoint 东丞丐丙丟丆丛丝业, PlayerBotPathWayPoint 丐丗丐丛丈丟上丏丈) { }

	private void 丛不丂与丁丞丏丒上(NavMeshAgent 东丈丐丕且专丁丗丛) { }

	private void 东丟三丕丝下丑万丑() { }

	[IteratorStateMachine(typeof(丟丄丛丌一业丞业丝))]
	private IEnumerator 丝丏丑丑业丛丞丙专(NavMeshAgent 东丈丐丕且专丁丗丛) { }

	internal Vector3 丞丆丐丐丟专上丛下() { }

	private bool 丟东丟三丄三丗丐且() { }

}
