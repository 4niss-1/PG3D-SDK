//Type is in global namespace

internal sealed class PlayerAnimationWrapper : MonoBehaviour
{
	private struct 世专丕七丁丁丁丐上
	{
		internal const string 丏丙丏丘万三且专丟; //Field offset: 0x0
		internal const string 丌丑丆丙丂与丈丝业; //Field offset: 0x0
		internal const string 丟东丒业丏且丛世丏; //Field offset: 0x0
		internal const string 丑一丌不丌七下丟丗; //Field offset: 0x0
		internal const string 不七业一业丏三业七; //Field offset: 0x0
		internal const string 业丞三东丙丂丝丆丒; //Field offset: 0x0
		internal const string 不丈不丌丈与且丌丛; //Field offset: 0x0
		internal const string 且不七东七不丌丑丄; //Field offset: 0x0
		internal const string 一丏丅丌三丏万丅一; //Field offset: 0x0
		internal const string 上一东丗丁丛上下一; //Field offset: 0x0
		internal const string 七丝与七不丁丘上且; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class 业丅下丂丅且丝丆一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerAnimationWrapper <>4__this; //Field offset: 0x20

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
		public 业丅下丂丅且丝丆一(int <>1__state) { }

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

	internal enum 丟丐三与万丒丒丁世 : int
	{
		Walk = 0,
		Crouch = 1,
		Injured = 2,
		InAir = 3,
		Glider = 4,
		FreeFly = 5,
		DineFly = 6,
		Standing_Idle = 7,
		Ladder = 8,
		InVehicleDriver = 9,
		InVehicleNotDriver = 10,
		HitByVehicle = 11,
	}

	internal static readonly float 丈上丒丐世一丏专丝; //Field offset: 0x0
	internal static readonly float 三丛丛丛丝与丅三丆; //Field offset: 0x4
	public Animator animator; //Field offset: 0x20
	[HideInInspector]
	public float lastShootingTime; //Field offset: 0x28
	[SerializeField]
	internal Transform[] spineBones; //Field offset: 0x30
	private bool 专世丒丟专丌丙丈与; //Field offset: 0x38
	[SerializeField]
	private float agressiveRotationCooldown; //Field offset: 0x3C
	private float 丂东世一丛业与丗丐; //Field offset: 0x40
	[SerializeField]
	private 丟丐三与万丒丒丁世 currentState; //Field offset: 0x44
	private Quaternion 丑丂丑丟与业丂丘丑; //Field offset: 0x48
	[SerializeField]
	private float freeRotationReturnSpeed; //Field offset: 0x58
	[SerializeField]
	private Transform headBone; //Field offset: 0x60
	private float 丄丑丄专丐丙与丕丙; //Field offset: 0x68
	[SerializeField]
	private float landingHeadMoveSpeed; //Field offset: 0x6C
	private float 三七丑上下与丞与丟; //Field offset: 0x70
	private Vector2 且且万一丙丞上丗丗; //Field offset: 0x74
	private float 丏丁丗丝三不丑东三; //Field offset: 0x7C
	private float 丕七丒丄下七丞丙丞; //Field offset: 0x80
	private float 丏丑一七丘下丑且丞; //Field offset: 0x84
	private bool 丟一丟丒丘丘丘东丝; //Field offset: 0x88
	private Vector3 下上丆一东丙丆三丕; //Field offset: 0x8C
	private Vector3 丐一丅丟丒上不丐世; //Field offset: 0x98
	private float 三万丘丕丑丛丑丑且; //Field offset: 0xA4
	private float 世一一不丟七丘且丏; //Field offset: 0xA8
	[SerializeField]
	private float maxFreeRotation; //Field offset: 0xAC
	[SerializeField]
	private float maxHeadRotationDown; //Field offset: 0xB0
	[SerializeField]
	private float maxHeadRotationUp; //Field offset: 0xB4
	[SerializeField]
	private float maxLandingHeadMove; //Field offset: 0xB8
	private Coroutine 丗丐丆丅丝世与丒丅; //Field offset: 0xC0
	[SerializeField]
	private PlayerMovementsSoundsController movementsSounds; //Field offset: 0xC8
	private bool 丂丐丁七丁世丛丕丂; //Field offset: 0xD0
	[SerializeField]
	private float movingAnimationsLerpSpeed; //Field offset: 0xD4
	private float 与丅下丝专专东丑丐; //Field offset: 0xD8
	[SerializeField]
	private float networkAnimationsLerpSpeed; //Field offset: 0xDC
	private bool 丆丛丐丏一丏且丟丕; //Field offset: 0xE0
	[SerializeField]
	private float onRealeseJoystickAnimationsLerpSpeed; //Field offset: 0xE4
	private int 丏专不东丕丏丗上丑; //Field offset: 0xE8
	private int 三丅丁丐丄丕丈与上; //Field offset: 0xEC
	private int 下且丑丟七业世丝丆; //Field offset: 0xF0
	private int 三丛一不丞且业丂专; //Field offset: 0xF4
	private int 丑丐专一丄且丈丛丆; //Field offset: 0xF8
	private int 丂丄丄丐丈丟东丑上; //Field offset: 0xFC
	private int 专世丆万丘万丈丛丑; //Field offset: 0x100
	private int 且与丁上业一丝万丟; //Field offset: 0x104
	private int 不不丘且不且丟丏业; //Field offset: 0x108
	private int 下丗丄丒丆丞丗三丟; //Field offset: 0x10C
	[SerializeField]
	private FirstPersonControlSharp playerControl; //Field offset: 0x110
	private 丟丐三与万丒丒丁世 七丏三丘与丈丈丘丅; //Field offset: 0x118
	private bool 丛丐丏丏丁三丕丙七; //Field offset: 0x11C
	[SerializeField]
	private Transform rootBone; //Field offset: 0x120
	[SerializeField]
	private float rotationAnimationsLerpSpeed; //Field offset: 0x128
	[SerializeField]
	private float rotationMoveSpeedModifier; //Field offset: 0x12C
	[SerializeField]
	private float spineRotationDifK; //Field offset: 0x130
	private float 丛不丞丌且业丕丐世; //Field offset: 0x134
	private 丑丞业丌丕丝丁三下 丒丐丏丒与丌丗专丅; //Field offset: 0x138
	[SerializeField]
	private float torsoRotationMultiplier; //Field offset: 0x140
	private int 不丌下丄丙丛丞且丐; //Field offset: 0x144
	private int 丞七不万丘丂且不三; //Field offset: 0x148
	private int 且丏一专丞丆不丝一; //Field offset: 0x14C
	private int 上丕七丝丐丛丕一三; //Field offset: 0x150
	private int 丅丂业丏一业东丗世; //Field offset: 0x154
	[SerializeField]
	private Transform weaponPoint; //Field offset: 0x158
	[SerializeField]
	private Transform weaponPointNotMine; //Field offset: 0x160
	[SerializeField]
	private Transform FPSPlayerGameObjectContainer; //Field offset: 0x168
	[SerializeField]
	private Transform FPSCamContainer; //Field offset: 0x170
	[SerializeField]
	private Transform FPSGameObjectPosContainer; //Field offset: 0x178
	private float 业与且丈丆丆丕且丑; //Field offset: 0x180
	[Header("Weapon walk Animation")]
	[SerializeField]
	private float weaponWalkAnimationDuration; //Field offset: 0x184
	[SerializeField]
	private float weaponLerpToIdleSpeed; //Field offset: 0x188
	[SerializeField]
	private CurveAnimationEntry[] weaponWalkAnimationEntries; //Field offset: 0x190
	private float 丁专丛一不且丈丄世; //Field offset: 0x198
	private Vector3 不下丐下丝一不七业; //Field offset: 0x19C
	private Vector3 业丒丕上且丘丏丏与; //Field offset: 0x1A8
	[Header("Weapon Idle Animation")]
	[SerializeField]
	private float weaponIdleAnimationMinMoving; //Field offset: 0x1B4
	[SerializeField]
	private float weaponIdleAnimationMaxMoving; //Field offset: 0x1B8
	[SerializeField]
	private float weaponIdleAnimationMinRotation; //Field offset: 0x1BC
	[SerializeField]
	private float weaponIdleAnimationMaxRotation; //Field offset: 0x1C0
	[SerializeField]
	private float weaponIdleAnimationRotateSpeed; //Field offset: 0x1C4
	[SerializeField]
	private float weaponIdleAnimationMoveSpeed; //Field offset: 0x1C8
	private float 丂丏下丌七丄万一丗; //Field offset: 0x1CC
	private float 上丈七丅丝丐丘丗丂; //Field offset: 0x1D0
	private float 丁丏丏上丂丟上丁丟; //Field offset: 0x1D4
	private float 丐三丙万丌丗丁上丕; //Field offset: 0x1D8
	[Header("Weapon direction animation")]
	[SerializeField]
	private Transform GameObjectContainer; //Field offset: 0x1E0
	[SerializeField]
	private float weaponDirectionAnimationInertion; //Field offset: 0x1E8
	[SerializeField]
	private float weaponDirectionAnimationLerpSpeed; //Field offset: 0x1EC
	[SerializeField]
	private float weaponDirectionAnimatioMaxAngle; //Field offset: 0x1F0
	private Vector2 三丁丐丗丗丙丕东东; //Field offset: 0x1F4
	public float currentWeaponDirectionRotationZ; //Field offset: 0x1FC
	internal float 业丕万世且与丄丂与; //Field offset: 0x200
	[CompilerGenerated]
	private Vector3 <七丐丛丂三不不专下>k__BackingField; //Field offset: 0x204
	private bool 且丑丂丏丆三丒三丞; //Field offset: 0x210
	private int 丂丁丄丒下丟丌万丏; //Field offset: 0x214
	[CompilerGenerated]
	private float <上丝丘专三丆丆业与>k__BackingField; //Field offset: 0x218
	public RuntimeAnimatorController defaultAnimatorController; //Field offset: 0x220

	internal float 丂丒丞丑下丘丘不丂
	{
		internal get { } //Length: 34
	}

	private Animation 三丐业东不丏万丁丘
	{
		private get { } //Length: 266
	}

	internal bool 丏且丐丙与丑丌丙丌
	{
		internal get { } //Length: 225
	}

	internal float 丑与丐三丛丛不丁七
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal bool 且丑丐丝万万丗七且
	{
		internal get { } //Length: 5
		internal set { } //Length: 225
	}

	internal bool 世三专丗丝上专丘丅
	{
		internal get { } //Length: 8
	}

	internal Vector3 丛丅丐一不丄丛专与
	{
		[CompilerGenerated]
		internal get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	internal 丟丐三与万丒丒丁世 丝世丁丌丘下丙丁丈
	{
		internal get { } //Length: 4
		internal set { } //Length: 1343
	}

	private static PlayerAnimationWrapper() { }

	public PlayerAnimationWrapper() { }

	private void Awake() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public void OnLanding() { }

	public void PlayGetHit() { }

	public void ResetCurrentLadderDelta() { }

	public void ResetFreeRotation() { }

	public void SetLastOnLadder() { }

	private void Start() { }

	private void 七丅万丙丑与三丐丕() { }

	internal 丟丐三与万丒丒丁世 丄且丏世丞丛丗一丒() { }

	[IteratorStateMachine(typeof(业丅下丂丅且丝丆一))]
	private IEnumerator 丄业万丝一丛丝丐丆() { }

	internal 丟丐三与万丒丒丁世 丅丄丑万丟丘东丘丅() { }

	private void 丆丁上丒东丆专丏丆(Vector2 丌与东与七丝丆丈上) { }

	internal void 丆丐丞丂丛丑七丞丆() { }

	private void 三丑且丈业专丗丈丕() { }

	internal bool 上丑万丈丗丞业上世() { }

	[CompilerGenerated]
	internal Vector3 下七万一丛七世丝下() { }

	private Animation 下丈丌上东丛丑七丂() { }

	internal void 丌业三上丈业下万丈(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 不一与东丂三丅丒业() { }

	private void 不丞丟丁七且业三丁() { }

	internal float 丐丝业业东丁丁丈与() { }

	internal bool 丑世丐丑业世七丅丞() { }

	[CompilerGenerated]
	internal float 丒丞一东丂丗丂上丄() { }

	internal float 丕万丐丟且一丅丞下(丟丐三与万丒丒丁世 丕丅丆丘东丘万丙丑) { }

	private void 丘丅三丕丙一下东不(bool 一丅业世丏丕一万丏) { }

	internal void 丘丞丒一丏上丛丄上(Quaternion 业且丑丑丟业丝世丁, bool 上丒丅丐东丛丗东丛 = false) { }

	internal bool 丙丌丈一丄丂专专丙() { }

	[CompilerGenerated]
	private void 业丑三丁业业丁丅丝(Vector3 丒丂丐丘丂三丅丐丕) { }

	internal void 业东丗下不专上丟丕(丟丐三与万丒丒丁世 丒丂丐丘丂三丅丐丕) { }

	private void 丛下丅不东丟丛丘且() { }

	[CompilerGenerated]
	private void 丞丂丆且丝丗丒丁丒(float 丒丂丐丘丂三丅丐丕) { }

	internal void 丟上丈丌丐三丒一丁(bool 下下世丁丙下丈丝丐, int 丈丘丅七上丒世上丆) { }

	private void 丟且下世与丐丙丛丁() { }

	internal void 丟丞与业且下丌七丞() { }

}
