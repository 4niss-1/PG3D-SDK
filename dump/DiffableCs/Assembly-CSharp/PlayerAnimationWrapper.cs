//Type is in global namespace

internal sealed class PlayerAnimationWrapper : MonoBehaviour
{
	public enum 丄丏专丟丅丌丟东丑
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

	[CompilerGenerated]
	private sealed class 丐丐丄上与三丆丕丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public PlayerAnimationWrapper <>4__this; //Field offset: 0x20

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
		public 丐丐丄上与三丆丕丒(int <>1__state) { }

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

	private struct 丝丒丈丄丅世世丌丒
	{
		internal const string 丅东七丌丗丞下丘世; //Field offset: 0x0
		internal const string 专专丆上东丂丒丄一; //Field offset: 0x0
		internal const string 七丄丂与丛一丄世丏; //Field offset: 0x0
		internal const string 业丁专丘丈丌下不丛; //Field offset: 0x0
		internal const string 丕万丐上丟东东东丑; //Field offset: 0x0
		internal const string 专七丒丑万丈东专与; //Field offset: 0x0
		internal const string 丅丕丑丏丒世丞丐专; //Field offset: 0x0
		internal const string 一与丝不东丒丄万七; //Field offset: 0x0
		internal const string 与丕丗万丈丅专不丒; //Field offset: 0x0
		internal const string 丏不丘三丛且丒东丄; //Field offset: 0x0
		internal const string 万丕一丏丘丛上丌一; //Field offset: 0x0

	}

	internal static readonly float 与丂丗丁丂上下丛一; //Field offset: 0x0
	internal static readonly float 七专一专专丗世与世; //Field offset: 0x4
	public Animator animator; //Field offset: 0x20
	[HideInInspector]
	public float lastShootingTime; //Field offset: 0x28
	[SerializeField]
	internal Transform[] spineBones; //Field offset: 0x30
	private bool 万丏丆丄丆专丌丐丏; //Field offset: 0x38
	[SerializeField]
	private float agressiveRotationCooldown; //Field offset: 0x3C
	private float 丁丕与丈丛世丘丈上; //Field offset: 0x40
	[SerializeField]
	private 丄丏专丟丅丌丟东丑 currentState; //Field offset: 0x44
	private Quaternion 业与与丟世丐与丂万; //Field offset: 0x48
	[SerializeField]
	private float freeRotationReturnSpeed; //Field offset: 0x58
	[SerializeField]
	private Transform headBone; //Field offset: 0x60
	private float 丑丄丘三东三丐业不; //Field offset: 0x68
	[SerializeField]
	private float landingHeadMoveSpeed; //Field offset: 0x6C
	private float 丗不丗丐丄丕丑专丏; //Field offset: 0x70
	private Vector2 且丝丐丂丞与一东七; //Field offset: 0x74
	private float 七专上丟世七且专丐; //Field offset: 0x7C
	private float 丒且丛丝丛丄丟丝丌; //Field offset: 0x80
	private float 丛丌业世丂丝丁丆且; //Field offset: 0x84
	private bool 万丏丞丌与且不一万; //Field offset: 0x88
	private Vector3 丘上丌丘丐丅丗丆丞; //Field offset: 0x8C
	private Vector3 下业七七丘丙丟丁丈; //Field offset: 0x98
	private float 丕专丈七丏丛专丂丁; //Field offset: 0xA4
	private float 世丘丝世丏东丟丛丌; //Field offset: 0xA8
	[SerializeField]
	private float maxFreeRotation; //Field offset: 0xAC
	[SerializeField]
	private float maxHeadRotationDown; //Field offset: 0xB0
	[SerializeField]
	private float maxHeadRotationUp; //Field offset: 0xB4
	[SerializeField]
	private float maxLandingHeadMove; //Field offset: 0xB8
	private Coroutine 且丝业丗世一丁不专; //Field offset: 0xC0
	[SerializeField]
	private PlayerMovementsSoundsController movementsSounds; //Field offset: 0xC8
	private bool 世丐丒世丄丛三丆丕; //Field offset: 0xD0
	[SerializeField]
	private float movingAnimationsLerpSpeed; //Field offset: 0xD4
	private float 丅世丁丘丘不丝丞与; //Field offset: 0xD8
	[SerializeField]
	private float networkAnimationsLerpSpeed; //Field offset: 0xDC
	private bool 一世丑丝不丞丕上一; //Field offset: 0xE0
	[SerializeField]
	private float onRealeseJoystickAnimationsLerpSpeed; //Field offset: 0xE4
	private int 与万丘丌丙万丘丅与; //Field offset: 0xE8
	private int 与丆万丌一丏丆世丐; //Field offset: 0xEC
	private int 与东丆专万丆丒丒三; //Field offset: 0xF0
	private int 丁丐下不丏丑丅丁丈; //Field offset: 0xF4
	private int 丐丕丏丌丑专三下丌; //Field offset: 0xF8
	private int 东不丞丝丟丞丗专七; //Field offset: 0xFC
	private int 上丈丟世三丂丝七丑; //Field offset: 0x100
	private int 丅丄丏丒且世丌专上; //Field offset: 0x104
	private int 丂丝一业上上丈丅丙; //Field offset: 0x108
	private int 下丗丂专丌丅丝丁一; //Field offset: 0x10C
	[SerializeField]
	private FirstPersonControlSharp playerControl; //Field offset: 0x110
	private 丄丏专丟丅丌丟东丑 专世东丗丈不七东且; //Field offset: 0x118
	private bool 丝丙丗万丁万丑丘丑; //Field offset: 0x11C
	[SerializeField]
	private Transform rootBone; //Field offset: 0x120
	[SerializeField]
	private float rotationAnimationsLerpSpeed; //Field offset: 0x128
	[SerializeField]
	private float rotationMoveSpeedModifier; //Field offset: 0x12C
	[SerializeField]
	private float spineRotationDifK; //Field offset: 0x130
	private float 丟与丞世丌丐万万一; //Field offset: 0x134
	private 下三且丘业业上丟丆 丅丆丟丂上上丗丂且; //Field offset: 0x138
	[SerializeField]
	private float torsoRotationMultiplier; //Field offset: 0x140
	private int 且丙三丅丏与丐丝丝; //Field offset: 0x144
	private int 丈丘与丁专世丗不七; //Field offset: 0x148
	private int 且丈丆丐丒丐丟上丁; //Field offset: 0x14C
	private int 丕丏丒三丏丕七三世; //Field offset: 0x150
	private int 七丁丏丆丗上丙不世; //Field offset: 0x154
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
	private float 且与丆下业丏丘丟一; //Field offset: 0x180
	[Header("Weapon walk Animation")]
	[SerializeField]
	private float weaponWalkAnimationDuration; //Field offset: 0x184
	[SerializeField]
	private float weaponLerpToIdleSpeed; //Field offset: 0x188
	[SerializeField]
	private CurveAnimationEntry[] weaponWalkAnimationEntries; //Field offset: 0x190
	private float 七丝世丛三丅丝专丑; //Field offset: 0x198
	private Vector3 三下不不丒丕丗丆丗; //Field offset: 0x19C
	private Vector3 丐且不下丞丄丁世丕; //Field offset: 0x1A8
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
	private float 丂万丑三丅下一丄丛; //Field offset: 0x1CC
	private float 丘丑丛丌丑丟专下上; //Field offset: 0x1D0
	private float 丘丙不丙业下丈丌丈; //Field offset: 0x1D4
	private float 丒丑一万丐丑丌上业; //Field offset: 0x1D8
	[Header("Weapon direction animation")]
	[SerializeField]
	private Transform GameObjectContainer; //Field offset: 0x1E0
	[SerializeField]
	private float weaponDirectionAnimationInertion; //Field offset: 0x1E8
	[SerializeField]
	private float weaponDirectionAnimationLerpSpeed; //Field offset: 0x1EC
	[SerializeField]
	private float weaponDirectionAnimatioMaxAngle; //Field offset: 0x1F0
	private Vector2 丒丙丈与万东丁万与; //Field offset: 0x1F4
	public float currentWeaponDirectionRotationZ; //Field offset: 0x1FC
	internal float 丆万万丅丟丑东东丝; //Field offset: 0x200
	[CompilerGenerated]
	private Vector3 <丛一丁业三丈不丛丝>k__BackingField; //Field offset: 0x204
	private bool 东丟丞七万七与丅与; //Field offset: 0x210
	private int 丘与丞丛且一丄丕业; //Field offset: 0x214
	[CompilerGenerated]
	private float <丒不且丏东丞丝且世>k__BackingField; //Field offset: 0x218
	public RuntimeAnimatorController defaultAnimatorController; //Field offset: 0x220

	internal Vector3 丁世世丁下丂丁丗丂
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	internal float 丄与专丒与专丞丟丌
	{
		 get { } //Length: 34
	}

	internal bool 上丞专丑七丝万丕上
	{
		 get { } //Length: 225
	}

	internal bool 不丐丕丙丒不丗万丗
	{
		 get { } //Length: 5
		 set { } //Length: 225
	}

	internal float 丐丝丞丞丛丌专丙丛
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal 丄丏专丟丅丌丟东丑 丒丙上丌且丄丁一丆
	{
		 get { } //Length: 4
		 set { } //Length: 1343
	}

	private Animation 丗下丈一不业丑丆世
	{
		 get { } //Length: 266
	}

	internal bool 丙丗丑丏丐专丁一专
	{
		 get { } //Length: 8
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

	private void 一丑丐东专万与丂上(Vector2 七丆万世丏与丐丒丘) { }

	internal void 丁丛世丂丗丒丙下丈() { }

	internal void 丂专丌丅上丟丘不丛(Quaternion 专业丂丑七万万丆丆, bool 丕三世不丌丐丟丞丁 = false) { }

	internal 丄丏专丟丅丌丟东丑 丂业丅七丗丏丐与丕() { }

	[IteratorStateMachine(typeof(丐丐丄上与三丆丕丒))]
	private IEnumerator 七七丐三丂不东丛丑() { }

	internal bool 丄丅下丐丌世下与上() { }

	internal bool 万与丌丌丄三世七万() { }

	private Animation 上世业丆一一丝丂丛() { }

	[CompilerGenerated]
	internal Vector3 下丘丂丟丄下东世丗() { }

	private void 丌上丝丛专丗丐东丆() { }

	internal float 丌丟不丄丛丈丁七丐(丄丏专丟丅丌丟东丑 丝丆丅丞万丌丂世丗) { }

	internal void 不丏三专世丘不业丏() { }

	private void 丏丐丛七丒丑丒上丌() { }

	private void 丒丆丏东丐丆业丐七() { }

	private void 丗一业丒一丕三丛丝() { }

	internal void 丗上丕一丛七丗不丛(bool 一丘丅丅丕且丑丐丈, int 且丞丅丛与丟且丆且) { }

	internal float 且丑下丒下三一丘东() { }

	[CompilerGenerated]
	private void 丕丞丛丐丞丄丅丑丟(Vector3 丁丗世下七丒丑丏丒) { }

	internal void 世丆丂丝丅丌丏丘且(丄丏专丟丅丌丟东丑 丁丗世下七丒丑丏丒) { }

	internal 丄丏专丟丅丌丟东丑 世丗下万丒世东丁丛() { }

	[CompilerGenerated]
	private void 世业丑丑丙丏三丌专(float 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal float 丙丈丁丗丈丆丂丌丞() { }

	internal void 丙三丙丑三丂七丂丙() { }

	private void 丝下丛世且丝专丕丛() { }

	internal bool 丞一世丌丐丕丁丈七() { }

	internal void 丟下世丈丌且上丈丗(bool 丁丗世下七丒丑丏丒) { }

	private void 丟丙且丞丙丟丐业丗(bool 丘丝七丏丒一丒丂一) { }

}
