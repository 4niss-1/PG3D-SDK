//Type is in global namespace

internal class PlayerBotMovement : VTableHolder
{
	[CompilerGenerated]
	private sealed class 丏丂万丕且业东世上 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丏丂万丕且业东世上(int <>1__state) { }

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
	private sealed class 且丁丐三丒上专丟三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerBotMovement <>4__this; //Field offset: 0x20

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
		public 且丁丐三丒上专丟三(int <>1__state) { }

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
	private sealed class 世丄丐丗丆万丗一丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerBotMovement <>4__this; //Field offset: 0x20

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
		public 世丄丐丗丆万丗一丘(int <>1__state) { }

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

	private enum 丞三丌丙丈丂丂丗与 : int
	{
		Once = 0,
		RepeatSingle = 1,
		Walking = 2,
	}

	internal static float 丑下丑与与世丏丈丒; //Field offset: 0x0
	private static List<PlayerBotPath> 丒与东三丝丞丛丞丐; //Field offset: 0x8
	[SerializeField]
	private PlayerBotController playerBotController; //Field offset: 0x30
	internal FirstPersonControlSharp 下业丛丑丁下七丑丛; //Field offset: 0x38
	internal PlayerSynchStream 丛丙不丅且万东丛丒; //Field offset: 0x40
	private 丛不丞丟丙丗且丗下 丒丘丑专丌丁与丟世; //Field offset: 0x48
	private 丛不丞丟丙丗且丗下 丛丘专三专世丄丛丈; //Field offset: 0x50
	private PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x58
	private Vector3 与丅丕丟不上丁丙丂; //Field offset: 0x60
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
	private bool 丒丛丞丕万丞丛业丗; //Field offset: 0x84
	private float 丐丂一丘丞专丞丟丁; //Field offset: 0x88
	private float 丟与上丒业且且丄丁; //Field offset: 0x8C
	private float 世七业丙不一丑丘世; //Field offset: 0x90
	private bool 与上丘且丅且上专丏; //Field offset: 0x94
	private PlayerBotEntity 丌丁且三一丏丄丆丞; //Field offset: 0x98
	private bool 丗世丆丅丑下丞丙丂; //Field offset: 0xA0
	private bool 丂丛丝丏丛丈三业上; //Field offset: 0xA1
	private Vector2 上世丄东丁丑世丏上; //Field offset: 0xA4
	private bool 丈世丛丅丏业丛丛丒; //Field offset: 0xAC
	private float 丛丁丅丄丗不丏丛丅; //Field offset: 0xB0
	private Vector2 上且与万丒丐丟一丂; //Field offset: 0xB4
	private float 世丙丂专丙且不三丞; //Field offset: 0xBC
	private bool 丞丝丆丅丌与丗东丗; //Field offset: 0xC0
	private float 丂丏丄丌上三东东不; //Field offset: 0xC4
	private bool 丛世与丙三上且丅一; //Field offset: 0xC8
	[Header("Paths testing")]
	[SerializeField]
	private PlayerBotPath currentPath; //Field offset: 0xD0
	[SerializeField]
	private bool pathsTestingEnabled; //Field offset: 0xD8
	[SerializeField]
	private 丞三丌丙丈丂丂丗与 repeatType; //Field offset: 0xDC
	[SerializeField]
	private float pointReachedDistance; //Field offset: 0xE0
	private bool 丐丒丆丗丛丐专丅世; //Field offset: 0xE4
	private int 下丅下丑下三丞丐丗; //Field offset: 0xE8
	private float 丕丌丅万万丒丄丛丌; //Field offset: 0xEC
	private PlayerBotPathWayPoint 丟丝七世丆丟上丂丁; //Field offset: 0xF0

	internal Vector3 一丑与东东东丘下丁
	{
		internal get { } //Length: 371
		internal set { } //Length: 234
	}

	private bool 丟丙下业丁丌丑东丗
	{
		private get { } //Length: 95
	}

	private static PlayerBotMovement() { }

	internal PlayerBotMovement() { }

	private void Awake() { }

	private void FixedUpdate() { }

	private void OnMasterClientSwitched(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	private void Update() { }

	internal void 丆丁丑丘丗丑丞上丑() { }

	[IteratorStateMachine(typeof(世丄丐丗丆万丗一丘))]
	private IEnumerator 万且丂不七三专东万() { }

	internal void 丈丞丆丂世丏世丄不(FirstPersonControlSharp 下业丛丑丁下七丑丛) { }

	internal void 丌万专东上丟三丈丑(float 丈不一丟丆七且丟丁) { }

	[IteratorStateMachine(typeof(丏丂万丕且业东世上))]
	private IEnumerator 丌丘丙上东丆丏丑丕(NavMeshAgent 不丁丙丘丟丟丏三丌) { }

	private void 不丆丄丈丁三世三且(Object[] 丝丌丌丆专丄丝业丈) { }

	internal Vector3 与世一丕与三三世丙() { }

	internal void 丏丛丌丘专东丞丗三() { }

	internal void 丏丟丒丑丛丈万丁丒() { }

	internal void 专不不丝丘不丞与不(Vector3 丒丂丐丘丂三丅丐丕) { }

	private void 丕世下一丂丌丆业丟() { }

	private bool 丕丝丗三丕丅不丅丂() { }

	private PlayerBotPath 丙丌七丕丒丄丘业丏(PlayerBotPathWayPoint 丛七上丛丌东丗丘丙, PlayerBotPathWayPoint 丟丝七世丆丟上丂丁) { }

	private void 业丁不世七丈丈丑丁(NavMeshAgent 不丁丙丘丟丟丏三丌) { }

	private void 业丙世丘丕且丗业万(PlayerBotPath 丌丁丏丌上丂专丘丟) { }

	internal void 业丞三东丙丂丝丆丒() { }

	private void 丛万与丆丐丗丕丟丗() { }

	internal void 东且上业丗三丞一丒(丛不丞丟丙丗且丗下 三丟世丛世万丒下业) { }

	private void 东丙丒一丁丆丛丘上() { }

	internal void 丞丏丌万丟下丏东三(PlayerSynchStream 丛丙不丅且万东丛丒) { }

	[IteratorStateMachine(typeof(且丁丐三丒上专丟三))]
	private IEnumerator 丟三万专东丙丑丒丏() { }

	private void 丟且丟丌丅一丄且丏() { }

}
