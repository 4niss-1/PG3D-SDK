//Type is in global namespace

public class ShopShootingController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CharacterInterfaceV2> <>9__52_0; //Field offset: 0x8
		public static Action<Transform> <>9__64_0; //Field offset: 0x10
		public static Func<GameObject> <>9__78_0; //Field offset: 0x18
		public static Action <>9__78_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void 三丒丈丌丝丟丏丙专(Transform t) { }

		internal void 丌丙丑三一丒丘丘丆() { }

		internal CharacterInterfaceV2 与业丌专丑丑专丄丁() { }

		internal GameObject 丐与丟丘上丞丘一不() { }

	}

	private class 丂丁丂丌丟万不丙专
	{
		public GameObject 丒丑丈丞丐丗丁不不; //Field offset: 0x10
		public float 东丒丟丙上丞丌三上; //Field offset: 0x18
		public float 且丂与丂上丞丏丕丙; //Field offset: 0x1C

		public 丂丁丂丌丟万不丙专() { }

	}

	[CompilerGenerated]
	private sealed class 丄丛丐丞下丟丟丛下 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShopShootingController <>4__this; //Field offset: 0x20
		public int gunIndex; //Field offset: 0x28
		public float delay; //Field offset: 0x2C
		public float chargeScale; //Field offset: 0x30
		public float fangAngle; //Field offset: 0x34
		public int shotsCount; //Field offset: 0x38
		public float delayPerShots; //Field offset: 0x3C
		private WaitForSeconds <delayWait>5__2; //Field offset: 0x40
		private WaitForSeconds <wait>5__3; //Field offset: 0x48
		private int <i>5__4; //Field offset: 0x50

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
		public 丄丛丐丞下丟丟丛下(int <>1__state) { }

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

	internal enum 下丟丛丅业不丙丗丟 : int
	{
		none = 0,
		startIdle = 1,
		charging = 2,
		startShooting = 3,
		shooting = 4,
		waitShotEnd = 5,
		lastShell = 6,
		reloadind = 7,
		endIdle = 8,
	}

	[CompilerGenerated]
	private sealed class 丕三丝丛东丒业丐不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public ShopShootingController <>4__this; //Field offset: 0x28
		public string effectName; //Field offset: 0x30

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
		public 丕三丝丛东丒业丐不(int <>1__state) { }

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
	private sealed class 丙丞三丏一且丑丄丅
	{
		public ShopShootingController <>4__this; //Field offset: 0x10
		public Animation weaponAnimation; //Field offset: 0x18

		public 丙丞三丏一且丑丄丅() { }

		internal void 丒且丙丂丌丞下丞丞(AnimationClip profileClip) { }

	}

	[CompilerGenerated]
	private sealed class 业丁上一世丄丟丏丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShopShootingController <>4__this; //Field offset: 0x20
		public int gunIndex; //Field offset: 0x28
		public int shotsCount; //Field offset: 0x2C
		public float delayPerShots; //Field offset: 0x30
		private WaitForSeconds <wait>5__2; //Field offset: 0x38
		private int <i>5__3; //Field offset: 0x40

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
		public 业丁上一世丄丟丏丌(int <>1__state) { }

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
	private sealed class 丞丗丒丐丒丛丑丐丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ShopShootingController <>4__this; //Field offset: 0x20
		public int gunIndex; //Field offset: 0x28
		public float fangAngle; //Field offset: 0x2C
		public float chargeScale; //Field offset: 0x30
		private GameObject <_rocket>5__2; //Field offset: 0x38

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
		public 丞丗丒丐丒丛丑丐丗(int <>1__state) { }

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

	private const string 与三丝丘丑万与丒丌; //Field offset: 0x0
	public static ShopShootingController shopInstance; //Field offset: 0x0
	public static ShopShootingController eventInstance; //Field offset: 0x8
	[SerializeField]
	private string Layer; //Field offset: 0x20
	[SerializeField]
	private float shotStubSpeed; //Field offset: 0x28
	private bool 丗丑丂万下丆专且丆; //Field offset: 0x2C
	private AudioSource 丅且丁一丗下丟丈丏; //Field offset: 0x30
	private int 丗丆丟丏丏丗丅丘丅; //Field offset: 0x38
	private float 丅丈丐丕且三丐下世; //Field offset: 0x3C
	internal Func<CharacterInterfaceV2> 丘丆丛丄丌一不丌丌; //Field offset: 0x40
	private float 丗丕丁专丙丄东丒世; //Field offset: 0x48
	public int currentWeaponAmmo; //Field offset: 0x4C
	private Animation 丒丌丙丐一与丗丁万; //Field offset: 0x50
	private float 丏丌七丐丄丛丑东丈; //Field offset: 0x58
	private FlashFire[] 丁丑丄丝丟丆丏七上; //Field offset: 0x60
	public Func<GameObject> CurrentWeaponObjectGetter; //Field offset: 0x68
	internal Action 下丆丙丄丑丈丝丞丄; //Field offset: 0x70
	private Vector3[] 不丘东丐丐一业与丗; //Field offset: 0x78
	public WeaponSounds currentWeaponSounds; //Field offset: 0x80
	[SerializeField]
	private float endIdleCrossFadeTimeout; //Field offset: 0x88
	private int 丛世专丙丗丒丁下丒; //Field offset: 0x8C
	private float 下丄丞丑与丒丑丙丞; //Field offset: 0x90
	public 下丟丛丅业不丙丗丟 imitatingState; //Field offset: 0x94
	[SerializeField]
	private GameObject invisibleParticle; //Field offset: 0x98
	private float 丂丙丛丌万丆丁万世; //Field offset: 0xA0
	private string 丑丂丙万丙下世丒丒; //Field offset: 0xA8
	private int 万不丞丏丈丛丗丘丟; //Field offset: 0xB0
	[SerializeField]
	private Transform onGroundEffectPoint; //Field offset: 0xB8
	private Coroutine 且丅丗丟丘丌丗丘丏; //Field offset: 0xC0
	private GameObject 下丂上丗丏三丌七不; //Field offset: 0xC8
	public bool PlayIdleSound; //Field offset: 0xD0
	private 丂丁丂丌丟万不丙专[] 丐丞丈专万丛丈且丙; //Field offset: 0xD8
	[SerializeField]
	private float rocketLifeTime; //Field offset: 0xE0
	private Coroutine 丗与一七丐丞丘丂丅; //Field offset: 0xE8
	private Coroutine 专丙专丗丏丛丕上三; //Field offset: 0xF0
	[SerializeField]
	private ShopShootButtonController shootButton; //Field offset: 0xF8
	[SerializeField]
	private bool noProfileAnim; //Field offset: 0x100
	[SerializeField]
	private float startIdleCrossFadeTimeout; //Field offset: 0x104
	private int 丏丞丘丆丄不丗丐东; //Field offset: 0x108
	private int 东七丅丛上专丁丂世; //Field offset: 0x10C
	private Animation 丅丑丝丐丈丟下丁丘; //Field offset: 0x110

	internal ShopShootButtonController 七丑丁丄七丏丛万丂
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal bool 七丕七万不上丄丆世
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal Transform 三丒丛丙丛一丈丂丆
	{
		internal get { } //Length: 8
	}

	public int 丑丁丆东丒业丞丝世
	{
		 get { } //Length: 185
	}

	public static ShopShootingController 丗丁世丄丏世上丄丐
	{
		 get { } //Length: 135
	}

	private bool 且丛丝万丆万且丈上
	{
		private get { } //Length: 5
		private set { } //Length: 433
	}

	public ShopShootingController() { }

	private void Awake() { }

	public int get_ammoToReload() { }

	public static ShopShootingController get_MainInstance() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	internal void Reset() { }

	private void Start() { }

	private void Update() { }

	internal ShopShootButtonController 七丏不丟世世丂丆与() { }

	private void 丆丄七丏且三三丒丒() { }

	private void 万丒业丌丑东丙丛丐(int 丂丝丁丂下万三三丐, bool 业丝丌丕三丐丏下下 = false) { }

	private bool 丈万与七七不丏丕丆() { }

	[IteratorStateMachine(typeof(丄丛丐丞下丟丟丛下))]
	private IEnumerator 三丄一丂世万三丗丈(int 丂丝丁丂下万三三丐, float 世专丏丘丌下业与丄, int 七丅丟七一丆丈专丈, float 世丁且且丅专丟不与, float 丗丞且丞丞东且丂不, float 丒东丅业专丒丄上丏) { }

	private void 三丝丝丅丑丐丝专丒(bool 丒丂丐丘丂三丅丐丕) { }

	private bool 上七下且丐丁丁丅丌() { }

	private void 上丆丙丒上三丗丙下(GameObject 业丛丁下丌丐丂上世) { }

	private void 上业丄万世丝丂丂丗() { }

	private void 丌丁丟丞丂丛丞上丛(下丟丛丅业不丙丗丟 且专丆丑与丂丟不与) { }

	private void 不丅与不丈一不专丟() { }

	private void 不专不丂丂业一三丐(int 丈丘丅七上丒世上丆) { }

	private void 丏丌专丛丈丑且丐上() { }

	internal Transform 丏丗丞三专丂丆丏丂() { }

	internal bool 丐万万东丅下丐且丕() { }

	[IteratorStateMachine(typeof(丕三丝丛东丒业丐不))]
	private IEnumerator 丑上万丘丄丒丕三丁(float 世专丏丘丌下业与丄, string 东丄世丛丆业丟业丏) { }

	[IteratorStateMachine(typeof(丞丗丒丐丒丛丑丐丗))]
	private IEnumerator 丒丅丆丅且不丈丁丟(int 丂丝丁丂下万三三丐, float 丗丞且丞丞东且丂不, float 丒东丅业专丒丄上丏 = 0) { }

	private GameObject 丒丝丐世丆与东丞丂(string 丆万丘丑七专丆七且) { }

	private void 专丁业下丛丗丟专万(AudioClip 与下丂丅丛世丒丝丆, bool 一不丁三丁丈丑丒丗 = false, float 丁丄下专一且下丕上 = 1) { }

	private float 专丕丄东丏七丒丏丝() { }

	private void 丗专世丗丕不业三万(string 丛不丙丏丄丌下丂丑, int 丌世丏丅世丈丒丑丂, Vector3 东七丛丐丈与东丂东, Quaternion 且丏上丌东一三丝一) { }

	private void 丗丝一与丆上三丙与(float 世专丏丘丌下业与丄, string 东丄世丛丆业丟业丏) { }

	[IteratorStateMachine(typeof(业丁上一世丄丟丏丌))]
	private IEnumerator 业丕三三丒丝丒世且(int 丂丝丁丂下万三三丐, int 七丅丟七一丆丈专丈, float 世丁且且丅专丟不与) { }

	internal void 业丘三三三丐丂丌七(bool 丒丂丐丘丂三丅丐丕) { }

	private void 业丞丛与东丞丅丁七() { }

	private Vector3 丛丘丙万下丆丕丞丟(int 丆丆东丗丐专一丆专) { }

	private void 东一丕七丂丙丆与业() { }

	private void 丝三与丗丕丁上丄丙() { }

	internal void 丞丁丌丅丘不丟丂丗(ShopShootButtonController 丒丂丐丘丂三丅丐丕) { }

	private bool 丟丕丏七下且丅丟上(string 丆万丘丑七专丆七且) { }

}
