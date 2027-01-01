//Type is in global namespace

internal sealed class Player_move_c : VTableHolder, 业丐丌专七丞丙丘丌, 丄丑一丌三与丏丁丗, 业丘一丏下丏业丞丘, 丂与一丂丁丟丘丏丈
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Material> <>9__1150_2; //Field offset: 0x8
		public static Action<bool> <>9__1960_0; //Field offset: 0x10
		public static Comparison<RaycastHit> <>9__2114_0; //Field offset: 0x18
		public static Comparison<RaycastHit> <>9__2119_0; //Field offset: 0x20
		public static Action<Transform> <>9__2218_0; //Field offset: 0x28
		public static Action<Transform> <>9__2218_1; //Field offset: 0x30
		public static Action<Transform> <>9__2219_0; //Field offset: 0x38
		public static Action<Transform> <>9__2219_1; //Field offset: 0x40
		public static Action<Transform> <>9__2220_0; //Field offset: 0x48
		public static Action<Transform> <>9__2220_1; //Field offset: 0x50
		public static Comparison<RaycastHit> <>9__2221_0; //Field offset: 0x58

		private static <>c() { }

		public <>c() { }

		internal void 丅丆丒丗丁一丁丈丆(Transform t) { }

		internal void 丆三丌丕下专专丄东(Transform t) { }

		internal int 丆丌丙东丁丐丒丕丌(RaycastHit a, RaycastHit b) { }

		internal bool 三丆东丌上不七丆丐(三一丛丁专与丙丏丌 maker) { }

		internal void 上丁丘丑丈业下专万(Transform t) { }

		internal void 上不丆不丕专丌上丌(Transform t) { }

		internal int 下丆丅上丗专且丐专(RaycastHit a, RaycastHit b) { }

		internal void 丏世丁下丌丕专不下(Transform t) { }

		internal int 丙丌丞丙丏七三丕专(RaycastHit a, RaycastHit b) { }

		internal void 丛丅东丞丈丛丈丆丁(Transform t) { }

		internal void 丞丑丌业丒丑丒丂下(bool success) { }

		internal void 丟世专丌丟丞丄上丘(Material m) { }

	}

	internal class BonusAttackAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal BonusAttackAdditionalOptions(float 丒三丗三丛与下下不, float 丐业丁丞不丕且与七) { }

	}

	internal class BonusSpeedAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal BonusSpeedAdditionalOptions(float 丒三丗三丛与下下不, float 丐业丁丞不丕且与七) { }

	}

	internal class EffectAdditionalOptions
	{
		[SerializeField]
		internal int SenderPixelID; //Field offset: 0x10
		[SerializeField]
		internal float Time; //Field offset: 0x14

		public EffectAdditionalOptions() { }

		internal string 丒丌专丈丁不丁七下() { }

	}

	internal class ElectricShockAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal ElectricShockAdditionalOptions(float 丒三丗三丛与下下不, float 丐业丁丞不丕且与七) { }

	}

	internal class MultiplierEffectAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float multiplier; //Field offset: 0x18

		internal MultiplierEffectAdditionalOptions(float 丅丝丘东丕丆东与下, float 丐业丁丞不丕且与七, int 下丈丙丐上世专专下) { }

	}

	[CompilerGenerated]
	private sealed class 一丂七东一下且丑专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float curseTimer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float <normalizedTime>5__2; //Field offset: 0x30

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
		public 一丂七东一下且丑专(int <>1__state) { }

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

	private enum 一丂丛丂丙三丆丏丘
	{
		None = -1,
		NotActivated = 0,
		WaitingForAttack = 1,
		Attacking = 2,
	}

	[CompilerGenerated]
	private sealed class 一上丕专世丐丕丛业 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private WeaponSounds <weapon>5__2; //Field offset: 0x28
		private int <time>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x34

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
		public 一上丕专世丐丕丛业(int <>1__state) { }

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
	private sealed class 一专上丞丝丆丄丏万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 一专上丞丝丆丄丏万(int <>1__state) { }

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
	private sealed class 一丕专丕丕三丑下丐 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <delay>5__2; //Field offset: 0x28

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
		public 一丕专丕丕三丑下丐(int <>1__state) { }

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

	internal enum 一丘丙三七丗丝丆丒
	{
		None = 0,
		DefaultType = 1,
		AltType = 2,
	}

	internal struct 一丞不与丟三万专丛
	{
		internal 且丝世丝丑丄下东丑 一与业世东丙万丐丐; //Field offset: 0x0
		internal float 世且丞七丁丌丝丐丂; //Field offset: 0x4
		internal float 三七下世世丂世丗丈; //Field offset: 0x8
		internal int 丒业丁丆丝丆丂丟且; //Field offset: 0xC
		internal string 东与丑三丅丘业世东; //Field offset: 0x10
		internal 丈且丙丄下世丄世七 丆业东丄丈下不丝丅; //Field offset: 0x18
		internal bool 丌专丙不丙不东丁一; //Field offset: 0x1C

		internal 一丞不与丟三万专丛(且丝世丝丑丄下东丑 一与业世东丙万丐丐, float 丄业丛丟丝七与丐且, float 不东丗丏丌七丌丂丅, float 三七下世世丂世丗丈, int 丒业丁丆丝丆丂丟且, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, bool 丌专丙不丙不东丁一) { }

		internal 一丞不与丟三万专丛(float 不东丗丏丌七丌丂丅, WeaponContainer 三三东专与丗丏丁丝) { }

		internal 一丞不与丟三万专丛(float 不东丗丏丌七丌丂丅, WeaponSounds 丁三丞丂丞与丝丞丝) { }

		internal 一丞不与丟三万专丛(float 不东丗丏丌七丌丂丅, WeaponInfoForPoison 丁三丞丂丞与丝丞丝) { }

	}

	internal enum 丁丗丗丒丝且东丞丅
	{
		reflector = 0,
		mech = 1,
		invisible = 2,
		jetpack = 3,
		demon = 4,
		disabler = 5,
		drumSupport = 6,
		petAdrenaline = 7,
		protectionAmulet = 8,
		samurai = 9,
		distanceDmgImmunity = 10,
		turtleShell = 11,
		explosionImmunity = 12,
		xRay = 13,
		stasisImplant = 14,
		superMagnet = 15,
		rocketMech = 16,
		denied = 17,
		monsterHunterMech = 18,
		walkBoost = 19,
		royalGua = 20,
		partyBoosterMech = 21,
	}

	[CompilerGenerated]
	private sealed class 丂丂丞下丂丏下丅丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public int iconIndex; //Field offset: 0x28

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
		public 丂丂丞下丂丏下丅丅(int <>1__state) { }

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
	private sealed class 丂万丌一且丝丝与丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float timer; //Field offset: 0x28
		private float <normalizedTime>5__2; //Field offset: 0x2C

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
		public 丂万丌一且丝丝与丝(int <>1__state) { }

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
	private sealed class 丂与业专丑且专专上 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28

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
		public 丂与业专丑且专专上(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丂丙丝丑且三丙丘丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丂丙丝丑且三丙丘丆(int <>1__state) { }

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
	private sealed class 丂业业丘一三丁业丑 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float tm; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		public string name; //Field offset: 0x30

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
		public 丂业业丘一三丁业丑(int <>1__state) { }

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
	private sealed class 七丁七丏丟丝丏丂丕 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float cooldown; //Field offset: 0x30
		public float <>3__cooldown; //Field offset: 0x34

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
		public 七丁七丏丟丝丏丂丕(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 七丅丑世丟七丏专丕 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float t; //Field offset: 0x28
		private WeaponSounds <w>5__2; //Field offset: 0x30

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
		public 七丅丑世丟七丏专丕(int <>1__state) { }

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
	private sealed class 七丐丟丄丄世丆七丕
	{
		public float stencil; //Field offset: 0x10

		public 七丐丟丄丄世丆七丕() { }

		internal void 丅丒丂世且丌丄丗下(Material m) { }

		internal void 丘丝万丘丆万三丛丞(Material m) { }

		internal void 丘丟丙丆不业不丆上(Material m) { }

	}

	internal enum 七丙丗专丂丆丙专丗
	{
		none = 0,
		himself = 1,
		headshot = 2,
		explosion = 3,
		zoomingshot = 4,
		flag = 5,
		grenade = 6,
		grenade_hell = 7,
		turret = 8,
		killTurret = 9,
		mech = 10,
		like = 11,
		poison = 12,
		reflector = 13,
		burning = 14,
		pet = 15,
		mob = 16,
		bleeding = 17,
		critical = 18,
		explosionBarrel = 19,
		fortObject = 20,
		headshotCritical = 21,
		zoneHit = 22,
		vehicle = 23,
		weapon = 24,
		gadgetDenied = 25,
		effectReflection = 26,
		effectReload = 27,
	}

	[CompilerGenerated]
	private sealed class 丄丁不丂丘万丞下丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float t; //Field offset: 0x28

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
		public 丄丁不丂丘万丞下丈(int <>1__state) { }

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
	private sealed class 丄与丗东不丑丒丂七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丄与丗东不丑丒丂七(int <>1__state) { }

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
	private sealed class 丄丒丝丄东丂专一丐 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float standartFov; //Field offset: 0x28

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
		public 丄丒丝丄东丂专一丐(int <>1__state) { }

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
	private sealed class 丄专丂丁丗丆丞丈世 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丄专丂丁丗丆丞丈世(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丄专下丞丂丅丝丐与 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20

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
		public 丄专下丞丂丅丝丐与(int <>1__state) { }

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
	private sealed class 丅丄不不三丟三一与 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丅丄不不三丟三一与(int <>1__state) { }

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
	private sealed class 丆丁丘与世一丅丗丘
	{
		public int weaponIndex; //Field offset: 0x10

		public 丆丁丘与世一丅丗丘() { }

		internal bool 丁丑丆丒丛丈丑丒一(丄丗且丘丞东三上丝 ww) { }

	}

	internal enum 丆丏丙与业上专与丒
	{
		none = 0,
		burning = 1,
		fireMushroom = 2,
		disabler = 3,
		blackMark = 4,
		dragon = 5,
		lightningEnemies = 6,
		disablerEffect = 7,
		resurrection = 8,
		attrackPlayer = 9,
		timeTravel = 10,
		lightningSelf = 11,
		rocketFly = 12,
		clearPoisons = 13,
		charm = 14,
		voodooSnowman = 15,
		sniperTeleport = 16,
		bigHead = 17,
		gadgetDenied = 18,
		ultimateAbilityOn = 19,
		ultimateAbilityOff = 20,
		damageBoost = 21,
		weakness = 22,
		blindBrownSand = 23,
		lightningEffect = 24,
		setMechPlayer = 25,
		blindWhiteNoise = 26,
		resetMechPlayer = 27,
		blindSnow = 28,
		lightningGroundEffect = 29,
		blindBrownLoki = 30,
		blindCyberCat = 31,
		blindRainbow = 32,
		blindFlashLight = 33,
		blindSmoke = 34,
		blindCartoonStars = 35,
		blindBlots = 36,
		BlindVeteranSniper = 37,
		ammoSteal = 38,
		blindDance = 39,
		blindMummyAndPerfume = 40,
		blindMummySun = 41,
		blindRadiation = 42,
		blindRobotInterference = 43,
		blindAntidote = 44,
		blindFairytale = 45,
		blindFullMoon = 46,
		heal = 47,
		blindStormCloud = 48,
		electricShock = 49,
		blindCrystalDivision = 50,
		consumableAid = 51,
		consumableArmorPlate = 52,
		blindEventHorizon = 53,
		blindSun = 54,
		blindMadColorer = 55,
		BlindRobotInterferenceViolet = 56,
		blindSharingan = 57,
		blindStars = 58,
		blindFirework = 59,
		PortalGrenade = 60,
		blindGhostEpee = 61,
		blindNavigationGlitch = 62,
		blindNavigationUnderwater = 63,
		blindDreamsWarden = 64,
		blindWinterCurse = 65,
		blindLightDevorer = 66,
		blindNumbers = 67,
		blindUnderwaterOverseer = 68,
		BlindPathLighter = 69,
		blindChromium = 70,
		blindScribbles = 71,
		BlindRGB = 72,
		BlindFrozen = 73,
		MobCurse = 74,
		BlindLeaves = 75,
		BlindStainedGlass = 76,
		BlindRadiationPink = 77,
		BlindDigitalNoise = 78,
		BlindFeather = 79,
		BlindDandelion = 80,
		BlindBlueLeaves = 81,
		BlindCultEye = 82,
		BlindBlackFriday = 83,
		BonusSpeed = 84,
		BonusAttack = 85,
		BlindEclipseHardbringer = 86,
		BlindSongDiStreets = 87,
		BlindSandstorm = 88,
		BlindHourglass = 89,
		BlindСlarification = 90,
		BlindLaserBurning = 91,
		BlindSignalTraser = 92,
		BlindThawingRapier = 93,
		BlindSimple = 94,
		BlindRec = 95,
		BlindDebugger = 96,
		BlindDragonScream = 97,
		BlindBlueBurning = 98,
		BlindNationalHero = 99,
		BlindKitsune = 100,
		BlindDisco = 101,
		BlindGrass = 102,
		BlindRetrograde = 103,
		BlindGradeGrinder = 104,
	}

	[CompilerGenerated]
	private sealed class 丆丏东丈上丟丛丈七 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float time; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丆丏东丈上丟丛丈七(int <>1__state) { }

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
	private sealed class 丆专丌三一丗业下丆 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丆专丌三一丗业下丆(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丆世七丕丗丏丑下且 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丆世七丕丗丏丑下且(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 万一一七丒丆丞丙丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 万一一七丒丆丞丙丄(int <>1__state) { }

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
	private sealed class 万一七七上且丌丒丌 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private WeaponSounds weapon; //Field offset: 0x30
		public WeaponSounds <>3__weapon; //Field offset: 0x38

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
		public 万一七七上且丌丒丌(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 万丂七丅丂下丈丅丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 万丂七丅丂下丈丅丄(int <>1__state) { }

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
	private sealed class 万不丘丗一丈丗丕丝
	{
		public string weaponName; //Field offset: 0x10

		public 万不丘丗一丈丗丕丝() { }

		internal bool 与丐丁七不丏丑一丑(丄丗且丘丞东三上丝 x) { }

	}

	[CompilerGenerated]
	private sealed class 三七丏下业业丞丝丘 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30
		private Rocket _rocket; //Field offset: 0x38
		public Rocket <>3___rocket; //Field offset: 0x40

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
		public 三七丏下业业丞丝丘(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 三世丄东丒丂丈下三 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 三世丄东丒丂丈下三(int <>1__state) { }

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
	private sealed class 三丙不且丑且东丏丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 三丙不且丑且东丏丂(int <>1__state) { }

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
	private sealed class 上不不丆七万与丕丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float fireFlashTime; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 上不不丆七万与丕丛(int <>1__state) { }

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
	private sealed class 上丘不世丕丟万丂丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int rayNum; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private string <markerName>5__2; //Field offset: 0x30
		private ResourceRequest <request>5__3; //Field offset: 0x38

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
		public 上丘不世丕丟万丂丂(int <>1__state) { }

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
	private sealed class 上丘丒丆与丝丅业丙 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float delay; //Field offset: 0x30
		public float <>3__delay; //Field offset: 0x34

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
		public 上丘丒丆与丝丅业丙(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 下不丑丂上三丏一上 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 下不丑丂上三丏一上(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丌一丁丂下丅丞丕丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private 丑丗世与丁丆世丄丒 <request>5__2; //Field offset: 0x28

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
		public 丌一丁丂下丅丞丕丒(int <>1__state) { }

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

	internal enum 丌丂东丑上丏丈丌丕
	{
		Health = 0,
		Armor = 1,
	}

	[CompilerGenerated]
	private sealed class 丌丅丝业一世且丗丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丌丅丝业一世且丗丛(int <>1__state) { }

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
	private sealed class 丌三下丄专且丅东丄 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丌三下丄专且丅东丄(int <>1__state) { }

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
	private sealed class 丌专下丅丑世丛丅丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丁丏丙且丘东上且世 activeEffectType; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private PlayerEffectSettings <settings>5__2; //Field offset: 0x30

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
		public 丌专下丅丑世丛丅丌(int <>1__state) { }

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

	internal struct 不丌丄丙丒丝业丟丝
	{
		internal Vector3 丘丘丒下且七下丄丁; //Field offset: 0x0
		internal string 东与丑三丅丘业世东; //Field offset: 0x10

	}

	[CompilerGenerated]
	private sealed class 不丙丞万丐不东与丑 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 不丙丞万丐不东与丑(int <>1__state) { }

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
	private sealed class 与丄丒业万丝丛业丕 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public bool isFinished; //Field offset: 0x28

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
		public 与丄丒业万丝丛业丕(int <>1__state) { }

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

	internal enum 与三丞丑一下丆不不
	{
		None = 0,
		Health = 1,
		Armor = 2,
		Injured = 3,
		Mech = 4,
	}

	[CompilerGenerated]
	private sealed class 与东下且丅专下上丙 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public bool showUncharge; //Field offset: 0x28
		public float unchargeDelay; //Field offset: 0x2C
		public float chargeVal; //Field offset: 0x30
		public float delay; //Field offset: 0x34
		private float <delayTimer>5__2; //Field offset: 0x38
		private float <chargedValue>5__3; //Field offset: 0x3C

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
		public 与东下且丅专下上丙(int <>1__state) { }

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
	private sealed class 丏万丌一不丒丞丒丏 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丏万丌一不丒丞丒丏(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丏丏丐业一七丙丝万 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float _lengthAnimShootDown; //Field offset: 0x24
		public float <>3___lengthAnimShootDown; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30
		private CancellationToken token; //Field offset: 0x38
		public CancellationToken <>3__token; //Field offset: 0x40
		private float <lengthAnimShoot>5__2; //Field offset: 0x48
		private WaitForSeconds <waitForSeconds>5__3; //Field offset: 0x50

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
		public 丏丏丐业一七丙丝万(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丏丑丅丟丝上不下万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丏丑丅丟丝上不下万(int <>1__state) { }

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

	internal delegate 丏丑不丙东丙专丆丌
	{

		public 丏丑不丙东丙专丆丌(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke() { }

	}

	[CompilerGenerated]
	private sealed class 丏世丏丘东且不丛专 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28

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
		public 丏世丏丘东且不丛专(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal struct 丐丑丆丕丗丆一一丐
	{
		internal string 丒丌丂业丘东丅丏丟; //Field offset: 0x0
		internal string 丞丕丘丕丙丞不上万; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丑丆与万丝丞丞丏丁
	{
		public 且与且丌丅专专不丕 effect; //Field offset: 0x10

		public 丑丆与万丝丞丞丏丁() { }

		internal bool 丟丕七丕丒丝万丙丘(EffectSound x) { }

	}

	[CompilerGenerated]
	private sealed class 丑丏丅东丆丞三丛不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c targetPlayer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		public float timeToMark; //Field offset: 0x30
		private float <normalizedTime>5__2; //Field offset: 0x34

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
		public 丑丏丅东丆丞三丛不(int <>1__state) { }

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
	private sealed class 丒万丞不丈上丄丂下
	{
		public ItemRecord record; //Field offset: 0x10

		public 丒万丞不丈上丄丂下() { }

		internal bool 丏三丆丕丗一不丅丘(丄丗且丘丞东三上丝 x) { }

	}

	[CompilerGenerated]
	private sealed class 丒丐三东丛丟且专丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float delay; //Field offset: 0x28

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
		public 丒丐三东丛丟且专丆(int <>1__state) { }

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
	private sealed class 丒丑丙上三丞丝丅丂 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string gliderName; //Field offset: 0x28
		public string <>3__gliderName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<七丒下丕丟丌下丗不> <request>5__2; //Field offset: 0x40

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
		public 丒丑丙上三丞丝丅丂(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丒丘一专万丆专丘上 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丒丘一专万丆专丘上(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal enum 丒丘丘丗丕丐丘万丄
	{
		None = 0,
		Health = 1,
		Injured = 2,
		Mech = 3,
	}

	[CompilerGenerated]
	private sealed class 专丄且丘且丈丕业三 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private string weaponName; //Field offset: 0x30
		public string <>3__weaponName; //Field offset: 0x38
		private int[] modulesTypes; //Field offset: 0x40
		public int[] <>3__modulesTypes; //Field offset: 0x48
		private float[] modulesModifiers; //Field offset: 0x50
		public float[] <>3__modulesModifiers; //Field offset: 0x58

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
		public 专丄且丘且丈丕业三(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 专丆上丟东世业丙业 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public bool poison; //Field offset: 0x28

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
		public 专丆上丟东世业丙业(int <>1__state) { }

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
	private sealed class 丗丆业丟丄不丂丐丅
	{
		public bool survivalDeathInMutation; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18

		public 丗丆业丟丄不丂丐丅() { }

		internal void 专丈与三上丝世专丂() { }

	}

	[CompilerGenerated]
	private sealed class 丗丏丑丞丛丗丒三丈 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private Animation <anim>5__2; //Field offset: 0x28
		private int <punchesCount>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x34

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
		public 丗丏丑丞丛丗丒三丈(int <>1__state) { }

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
	private sealed class 丗业七且丕丌丗东丐 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private int skinIndex; //Field offset: 0x30
		public int <>3__skinIndex; //Field offset: 0x34
		private string _name; //Field offset: 0x38
		public string <>3___name; //Field offset: 0x40
		private string _altName; //Field offset: 0x48
		public string <>3___altName; //Field offset: 0x50
		private bool <prevWeaponUseLowBody>5__2; //Field offset: 0x58
		private 丑丘东丒世丑丑下丗 <skin>5__3; //Field offset: 0x60
		private string <prefabPath>5__4; //Field offset: 0x68
		private 丑丗世与丁丆世丄丒 <weaponRequest>5__5; //Field offset: 0x70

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
		public 丗业七且丕丌丗东丐(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丗东丑世丁上丑上丆 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds boom; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x30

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
		public 丗东丑世丁上丑上丆(int <>1__state) { }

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
	private sealed class 丗丞丛丐丌丌丁且下 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private string <thisMethod>5__2; //Field offset: 0x28
		private IEnumerator <startSteps>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x38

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
		public 丗丞丛丐丌丌丁且下(int <>1__state) { }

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

	internal struct 且三丆丙七丐丝丝且
	{
		internal List<RaycastHit> 丁业丈万世东且三丝; //Field offset: 0x0
		internal bool 丙三七丐丁丆丌上丐; //Field offset: 0x8
		internal float 上丕丌专丑丅下丁丐; //Field offset: 0xC
		internal Ray 丟丘东且与世丘丌万; //Field offset: 0x10
		internal Vector3 丙丘丅丌与七世与七; //Field offset: 0x28

	}

	[CompilerGenerated]
	private sealed class 且丑与东丝丒专丝万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public WeaponContainer weaponContainer; //Field offset: 0x28
		public bool isUltimateNow; //Field offset: 0x30
		private int <seriesGunFlashIdx>5__2; //Field offset: 0x34
		private WeaponSounds <_curWeaponSounds>5__3; //Field offset: 0x38
		private int <i>5__4; //Field offset: 0x40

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
		public 且丑与东丝丒专丝万(int <>1__state) { }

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
	private sealed class 丕丅一七七丒丛与下 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public WeaponSounds wpnSounds; //Field offset: 0x28
		private float <timeMaxWaiting>5__2; //Field offset: 0x30
		private Animation <weaponAnim>5__3; //Field offset: 0x38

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
		public 丕丅一七七丒丛与下(int <>1__state) { }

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
	private sealed class 丕下业与东七丘下东 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丕下业与东七丘下东(int <>1__state) { }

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
	private sealed class 丕且三一东万丂丈丗 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <timeToInvise>5__2; //Field offset: 0x28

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
		public 丕且三一东万丂丈丗(int <>1__state) { }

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
	private sealed class 丕丝丁丐东不三与丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds weapon; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丕丝丁丐东不三与丏(int <>1__state) { }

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
	private sealed class 世丅丄丘丕三专丆万 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string trailName; //Field offset: 0x28
		public string <>3__trailName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<七丒下丕丟丌下丗不> <request>5__2; //Field offset: 0x40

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
		public 世丅丄丘丕三专丆万(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal enum 世东下丟三丈丛丆丞
	{
		Equip = 0,
		Regeneration = 1,
		Bonus = 2,
		InjuryHeal = 3,
		Weapon = 4,
	}

	[CompilerGenerated]
	private sealed class 丙一丘丕丄丄丑七下 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Vector3 dropPosition; //Field offset: 0x24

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
		public 丙一丘丕丄丄丑七下(int <>1__state) { }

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
	private sealed class 丙丂东业丙专丑丒丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丙丂东业丙专丑丒丂(int <>1__state) { }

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
	private sealed class 丙丌丁七丐丂与东丆 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private WeaponSounds weapon; //Field offset: 0x28
		public WeaponSounds <>3__weapon; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private int <punchesCount>5__2; //Field offset: 0x40
		private int <i>5__3; //Field offset: 0x44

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
		public 丙丌丁七丐丂与东丆(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丙丑三丛丘业万丄东 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float _delay; //Field offset: 0x24
		public float <>3___delay; //Field offset: 0x28
		private Vector3 _origin; //Field offset: 0x2C
		public Vector3 <>3___origin; //Field offset: 0x38
		private Vector3 _direction; //Field offset: 0x44
		public Vector3 <>3___direction; //Field offset: 0x50
		private string _railName; //Field offset: 0x60
		public string <>3___railName; //Field offset: 0x68
		private float _len; //Field offset: 0x70
		public float <>3___len; //Field offset: 0x74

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
		public 丙丑三丛丘业万丄东(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丙丙丐东三丄丄丟专 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private 丒万丞不丈上丄丂下 <>8__1; //Field offset: 0x30
		private float <armRaceChangeWeaponTime>5__2; //Field offset: 0x38
		private float <armRaceWaitTime>5__3; //Field offset: 0x3C
		private string <prefabPath>5__4; //Field offset: 0x40
		private 丑丗世与丁丆世丄丒 <weaponRequest>5__5; //Field offset: 0x48
		private float <weaponUpSpeed>5__6; //Field offset: 0x50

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
		public 丙丙丐东三丄丄丟专(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丙业丆且丅丁世万三 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private bool <checkPassed>5__2; //Field offset: 0x28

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
		public 丙业丆且丅丁世万三(int <>1__state) { }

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

	public enum 丙丛丏七一丟且丘丙
	{
		Default = 0,
		Red = 1,
		MarineOps = 2,
		Green = 3,
	}

	[CompilerGenerated]
	private sealed class 丙丟且丌上丞丗丆丒 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <lerpTime>5__2; //Field offset: 0x28
		private float <currentTime>5__3; //Field offset: 0x2C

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
		public 丙丟且丌上丞丗丆丒(int <>1__state) { }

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
	private sealed class 业丏与下丂丁丗且丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private 丑丗世与丁丆世丄丒 <request>5__2; //Field offset: 0x28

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
		public 业丏与下丂丁丗且丌(int <>1__state) { }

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

	internal struct 业丐丕丛丗七丛与丗
	{
		internal 丆丏丙与业上专与丒 丛丂七东且丏丐世丞; //Field offset: 0x0
		internal float 丑世上万七七丐世丐; //Field offset: 0x4
		internal Player_move_c 丄世下七丄丏丟下丗; //Field offset: 0x8
		internal EffectAdditionalOptions 下丘丂丒丒与丟七丁; //Field offset: 0x10

		internal 业丐丕丛丗七丛与丗(丆丏丙与业上专与丒 丛丂七东且丏丐世丞, float 丐业丁丞不丕且与七, int 丄世下七丄丏丟下丗 = -1, EffectAdditionalOptions 丞且丙丂且丈一且下 = null) { }

		internal 业丐丕丛丗七丛与丗 不丕丗丝丝丄下丅丆(float 丐业丁丞不丕且与七) { }

		internal 业丐丕丛丗七丛与丗 不丕丗丝丝丄下丅丆(float 丐业丁丞不丕且与七, int 丄世下七丄丏丟下丗) { }

	}

	[CompilerGenerated]
	private sealed class 业丒丑丝丝丆丈丅不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 业丒丑丝丝丆丈丅不(int <>1__state) { }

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
	private sealed class 业业丈三丁上丕丆丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds wpnSounds; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private Animation <weaponAnim>5__2; //Field offset: 0x30
		private float <timeMaxWaiting>5__3; //Field offset: 0x38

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
		public 业业丈三丁上丕丆丅(int <>1__state) { }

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

	internal struct 丛丏丂丞丐东一丟丁
	{
		internal 丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞; //Field offset: 0x0
		internal string 一丝丅一万丈丛丄与; //Field offset: 0x8
		internal int 丑丒丁丁丛丂专上丁; //Field offset: 0x10

		internal 丛丏丂丞丐东一丟丁(丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞, string 一丝丅一万丈丛丄与, int 丑丒丁丁丛丂专上丁) { }

	}

	[CompilerGenerated]
	private sealed class 丛丐且万一三丁丛丆 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private WeaponSounds hand; //Field offset: 0x30
		public WeaponSounds <>3__hand; //Field offset: 0x38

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
		public 丛丐且万一三丁丛丆(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丛专丏丐丝丘专丆且 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丛专丏丐丝丘专丆且(int <>1__state) { }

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
	private sealed class 丛丕三丝丐丒专丂丝 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private bool enable; //Field offset: 0x30
		public bool <>3__enable; //Field offset: 0x31
		private bool withEffect; //Field offset: 0x32
		public bool <>3__withEffect; //Field offset: 0x33
		private bool <xrayActive>5__2; //Field offset: 0x34
		private Vector3 <destWeaponPosition>5__3; //Field offset: 0x38
		private float <changeFovSpeed>5__4; //Field offset: 0x44
		private float <zoomSpeed>5__5; //Field offset: 0x48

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
		public 丛丕三丝丐丒专丂丝(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丛世东丘丆业业丁下 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丛世东丘丆业业丁下(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丛丛丅丙丂丒业丘丏 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丛丛丅丙丂丒业丘丏(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 东丁丟丐一丁丌丗下 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public string weaponName; //Field offset: 0x28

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
		public 东丁丟丐一丁丌丗下(int <>1__state) { }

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

	internal enum 东丂丁丏丌专七专丟
	{
		Ammo = 0,
		Health = 1,
		Armor = 2,
		Grenade = 3,
	}

	[CompilerGenerated]
	private sealed class 东丈丟专丄丛丞一丘 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private GameObject trailEffectObject; //Field offset: 0x28
		public GameObject <>3__trailEffectObject; //Field offset: 0x30
		private float showDelay; //Field offset: 0x38
		public float <>3__showDelay; //Field offset: 0x3C
		private float showDuration; //Field offset: 0x40
		public float <>3__showDuration; //Field offset: 0x44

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
		public 东丈丟专丄丛丞一丘(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 东丏丄丞上丕丒业七
	{
		public bool active; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18
		public Color xrayColor; //Field offset: 0x20

		public 东丏丄丞上丕丒业七() { }

		internal void 丏一丈万丟丌丛丑丁(Material m) { }

		internal void 且丝业世丂一丞丕丁(Material m) { }

		internal void 世与丁丂丄世上且丟(Material m) { }

		internal void 丘丁丗丅三丆丝下丕(Material m) { }

		internal void 丘丟且丑下下丗丛世(Material m) { }

	}

	private class 东且世上业不下丑丕
	{
		internal 丙丁丒丆万丕丝丕丞 世丐不世不东万丘丈; //Field offset: 0x10
		private int 丞不下七丁丒丙丁丕; //Field offset: 0x18
		internal float 丟不丛丟丆丒丞上丝; //Field offset: 0x1C
		internal 一丞不与丟三万专丛 且丗丘丟世丅丘丘业; //Field offset: 0x20
		internal bool 且不与专丈下不世丆; //Field offset: 0x40

		internal int 丗与专不丆丆丟丈丑
		{
			 get { } //Length: 4
			 set { } //Length: 11
		}

		internal 东且世上业不下丑丕(丙丁丒丆万丕丝丕丞 世丐不世不东万丘丈, 一丞不与丟三万专丛 不丕一丏丁不丗东不) { }

		internal int 不丆丈丛专丄丂专丙() { }

		internal void 世下丞不丅丈下丄丄(一丞不与丟三万专丛 不丕一丏丁不丗东不) { }

		internal void 丞七丙与丈丂丗上与(int 丁丗世下七丒丑丏丒) { }

	}

	internal enum 丝丅丌业上丆一丛东
	{
		Medkit = 0,
		Weapon = 1,
		Pet = 2,
		MedStation = 3,
		Bonus = 4,
		Regeneration = 5,
		HealCollider = 6,
		All = 7,
	}

	internal enum 丝丝丁丕丁丗丌东且
	{
		XRay = 0,
		IRay = 1,
	}

	[CompilerGenerated]
	private sealed class 丝丝丆丁丐丝下丄丆
	{
		public ItemRecord rec; //Field offset: 0x10

		public 丝丝丆丁丐丝下丄丆() { }

		internal bool 且东与东丗东丑丟业(丄丗且丘丞东三上丝 w) { }

	}

	[CompilerGenerated]
	private sealed class 丝丞丝丐丛万业丆不 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丝丞丝丐丛万业丆不(int <>1__state) { }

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
	private sealed class 丞一丑丗上万丅万丅
	{
		public Texture damageTexture; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18

		public 丞一丑丗上万丅万丅() { }

		internal void 丈与一丌丈丙业丆丘(Material m) { }

		internal void 下下一世丑一丞丏丈(Material m) { }

		internal void 不三丘丁丒丆丙丁丁(Material m) { }

		internal void 世上丂丙东万业丅业(Material m) { }

		internal void 丘丑且万丐下丕万三(Material m) { }

	}

	[CompilerGenerated]
	private sealed class 丞丂业丐三丁丟丘丅 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string avatarName; //Field offset: 0x28
		public string <>3__avatarName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<七丒下丕丟丌下丗不> <request>5__2; //Field offset: 0x40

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
		public 丞丂业丐三丁丟丘丅(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丞丒业与丟下丈不丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameObject currentObject; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丞丒业与丟下丈不丛(int <>1__state) { }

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

	internal struct 丞专三且下丅丞与丕
	{
		internal string 丄七丏丝万万丈三且; //Field offset: 0x0
		internal float 丐业丁丞不丕且与七; //Field offset: 0x8
		internal int 丏丅上丄东与业上丟; //Field offset: 0xC
		internal int 丛丅丕丝丞丑一丈丛; //Field offset: 0x10
		internal bool 且丌丁一业丆丐与丘; //Field offset: 0x14
		internal Texture 东且丐丆不丞丗丁丕; //Field offset: 0x18
		internal string 丄上丞丆世上丈丑丑; //Field offset: 0x20
		internal string 丌丘丞三与丛世丟丟; //Field offset: 0x28
		internal string 丂业东业丘丅丂丝东; //Field offset: 0x30

	}

	internal struct 丟七丑丏丟丌丑丌丝
	{
		internal string 丕丆三东丑丅丄丆与; //Field offset: 0x0
		internal int 东丙丛东与丐丈东丗; //Field offset: 0x8
		internal string 专丘丂丕丟丌丁丁丙; //Field offset: 0x10
		internal string 丄不丘丏丛七丗丏上; //Field offset: 0x18
		internal int 业丘丙丗丘与丅丐丈; //Field offset: 0x20
		internal string 世业东丏三七丂丂丈; //Field offset: 0x28
		internal Color 七丟且万丄丅丅万七; //Field offset: 0x30

		internal 丟七丑丏丟丌丑丌丝(string 丕丆三东丑丅丄丆与, int 东下丂专丈万三下七, string 专丘丂丕丟丌丁丁丙, string 丄不丘丏丛七丗丏上, int 丟丗丛丂上丁丏丐丟, string 世业东丏三七丂丂丈, Color 七丟且万丄丅丅万七) { }

	}

	[CompilerGenerated]
	private sealed class 丟下丂丐丐三丏丄丘 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丟下丂丐丐三丏丄丘(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丟东上丏东且丆万丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public 丄丗且丘丞东三上丝 currentWeapon; //Field offset: 0x28
		public Animation currentWeaponAnimation; //Field offset: 0x30
		public int shootsCount; //Field offset: 0x38
		private int <i>5__2; //Field offset: 0x3C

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
		public 丟东上丏东且丆万丛(int <>1__state) { }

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
	private sealed class 丟丟上丛丈丆丝丞丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float <endWaitTime>5__2; //Field offset: 0x30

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
		public 丟丟上丛丈丆丝丞丞(int <>1__state) { }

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

	private const float 丙丂丆万不丌丟丄丌; //Field offset: 0x0
	private const float 丕丑丟与丙丄丐且丅; //Field offset: 0x0
	private const float 世丞丑丂丕丑丟丒丐; //Field offset: 0x0
	private const float 丕东一三丐丘丛专丛; //Field offset: 0x0
	internal const int 丈且且且七丙丘不丝; //Field offset: 0x0
	private const string 丙丝丂丛丌七丌丐三; //Field offset: 0x0
	private static int 且一丛丟丙丆丐三一; //Field offset: 0x0
	private const string 丙丏上万丙与丁丑丆; //Field offset: 0x0
	private const string 丈万专下世丌丂与丄; //Field offset: 0x0
	private const string 丁世丝丌丅世丘丝丟; //Field offset: 0x0
	private const float 下专丑世丙丘丑丕丌; //Field offset: 0x0
	private const float 丈丈丟丑丌丈万丞丗; //Field offset: 0x0
	internal const int 业世万丅不一丙且且; //Field offset: 0x0
	private const float 丈万丞丅丗业七丟丏; //Field offset: 0x0
	private const string 丐业丏丐不不丐上专; //Field offset: 0x0
	private const float 下丂三丗下七丟丁丁; //Field offset: 0x0
	private const string 丆丒东万上丛丗与丁; //Field offset: 0x0
	private const float 丆且丑七东不万不专; //Field offset: 0x0
	internal const int 不丈万丄不丙丄丐丄; //Field offset: 0x0
	private const byte 丗世丟一一丐下丈丏; //Field offset: 0x0
	private static int 七丒不丆丛丌丒丆不; //Field offset: 0x4
	[CompilerGenerated]
	private static Action<PetInfo> 专丑丂丅丛丛丐丁丘; //Field offset: 0x8
	internal static float 丐下丗丗丞丙丒丏丒; //Field offset: 0x10
	private static readonly string 丅上专业丝丛丆丝丗; //Field offset: 0x18
	private static readonly string 丐且丌丅七丆三丁丟; //Field offset: 0x20
	private static readonly string 一不一上丘丑业丁丏; //Field offset: 0x28
	private static readonly string 世与丏丈丆丆丝丙丂; //Field offset: 0x30
	private static readonly string 专业丛万且丛丞丑且; //Field offset: 0x38
	private static readonly string 丄丛东上与丒丆世丒; //Field offset: 0x40
	private static readonly string 丂丛七万万世丙丂丗; //Field offset: 0x48
	private static readonly string 丞丒专且丙万下丛与; //Field offset: 0x50
	private static readonly string 丌丈丒丗丁丒丝世丕; //Field offset: 0x58
	private static readonly string 三业丗丌一丒万丐丅; //Field offset: 0x60
	private static readonly string 丞万上下丄丟丂丂万; //Field offset: 0x68
	private static readonly string 丟丄丁三丐下东不世; //Field offset: 0x70
	private static readonly string 东丞东丑业丏丗丅丝; //Field offset: 0x78
	private static readonly string 三丞丁东东丞专上丏; //Field offset: 0x80
	private static readonly string 丏丆丆世万丌丂东丛; //Field offset: 0x88
	private static readonly string 东三三东业丕丌三丏; //Field offset: 0x90
	private static readonly string 丂丙丝世万丈上丗丞; //Field offset: 0x98
	private static readonly string 下丙丂丟丆三丆三丈; //Field offset: 0xA0
	private static readonly string 丁丙丞丈丙丘世不丅; //Field offset: 0xA8
	private static readonly string 世万不上万丂专下丅; //Field offset: 0xB0
	private static readonly string 丆丛丟下丂丛丈丅与; //Field offset: 0xB8
	private static readonly string 东世丏专下上丂丁丗; //Field offset: 0xC0
	private static readonly string 且丙丈丝不上七丐丄; //Field offset: 0xC8
	private static readonly string 丆上专世东丞丘丘专; //Field offset: 0xD0
	private static readonly string 东丙与万且丙东丐丟; //Field offset: 0xD8
	private static readonly string 丞东丄丛丟丁业丅丈; //Field offset: 0xE0
	private static readonly string 丝丘上丛一丒丂丈丅; //Field offset: 0xE8
	private static readonly string 丏上丂三丝丄丐丗丞; //Field offset: 0xF0
	private static readonly string 丌丟丗不丒三丞丈东; //Field offset: 0xF8
	private static readonly string 万三上东东丆丞丙丆; //Field offset: 0x100
	private static readonly string 丏七丒万丝世丒丂丑; //Field offset: 0x108
	private static KeyValuePair<int, string> 与三丆丛丒丛与丁丞; //Field offset: 0x110
	private static readonly StringBuilder 丕且丑丒万丞丂丞丘; //Field offset: 0x120
	private static bool 丛丝丆下丞丙丞丄丟; //Field offset: 0x128
	private static string 万丈一且丕丂与一丄; //Field offset: 0x130
	private static string 丏七丘丑万丝丝丄丐; //Field offset: 0x138
	private static string 丗丛下且上丌万万丗; //Field offset: 0x140
	private static Shader 万丒丄三世世万丏不; //Field offset: 0x148
	internal static readonly Vector3 丏七世三丛七世世世; //Field offset: 0x150
	internal static readonly Vector3 丗丞丙丂丟不丟丈丛; //Field offset: 0x15C
	[CompilerGenerated]
	private static bool <万且丕万世世丐丗七>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private static bool <七七东与丒丒万不丗>k__BackingField; //Field offset: 0x169
	[CompilerGenerated]
	private static Action 不丏丗丆丁丒丒丁丛; //Field offset: 0x170
	[CompilerGenerated]
	private static Action<float> 丕丒丐丕丞丁三丐丗; //Field offset: 0x178
	[CompilerGenerated]
	private static Action<Player_move_c> 东丕业丕丘丘丘与丐; //Field offset: 0x180
	[CompilerGenerated]
	private static Action 不丘丞三万丁丆丅丝; //Field offset: 0x188
	internal static string 丐下七丛丙下东丟丛; //Field offset: 0x190
	private static readonly int 丂丌丙丈上丁专东七; //Field offset: 0x198
	[CompilerGenerated]
	private static Action<Player_move_c> 丘上上丗且丅丞丑与; //Field offset: 0x1A0
	private static readonly Predicate<三一丛丁专与丙丏丌> 与不下丙世丂丛丌万; //Field offset: 0x1A8
	private static readonly ProfilerMarker 专丈丗丞丕丘丅丑丏; //Field offset: 0x1B0
	private static bool 丐世丑丟丑丆丛丛且; //Field offset: 0x1B8
	[CompilerGenerated]
	private static Action<丐丑丆丕丗丆一一丐> 丈丁丅丘丒丛七丁丄; //Field offset: 0x1C0
	internal static float 丏七丄丞丗三丝东丐; //Field offset: 0x1C8
	internal static float 丕东丁不一世与丑丙; //Field offset: 0x1CC
	[CompilerGenerated]
	private static Action 丙与世丘上丈七不丆; //Field offset: 0x1D0
	internal static 丝且世丝丐业丏丂丟 业丌且丆业不丞丂世; //Field offset: 0x1D8
	internal static 丝且世丝丐业丏丂丟 丏七丏上不一下东专; //Field offset: 0x1E0
	internal static 丝且世丝丐业丏丂丟 丝丏下丅七丆丈上且; //Field offset: 0x1E8
	[CompilerGenerated]
	private static Action 且丗专丄丒世丂一业; //Field offset: 0x1F0
	[CompilerGenerated]
	private static Action<int> 丈丕丈丌世丄且世丙; //Field offset: 0x1F8
	internal static Dictionary<string, float> 丕上丁下丂下丒且丟; //Field offset: 0x200
	internal static Dictionary<string, float> 丝万世丝三不上丝丒; //Field offset: 0x208
	[CompilerGenerated]
	private static Action<bool> 丛丁丂与丆世上丒一; //Field offset: 0x210
	private static float 丕丌丑丛丝业七丂丌; //Field offset: 0x218
	private static float 丏丟丏与丝一专丕丛; //Field offset: 0x21C
	private static float 丑丗世业上丒丒丈不; //Field offset: 0x220
	private static float 丘专丅丟业三三丐丁; //Field offset: 0x224
	public static float detectAimRayLength; //Field offset: 0x228
	private static List<丙丁丒丆万丕丝丕丞> 丕丛一不丙丅丏丝丒; //Field offset: 0x230
	private static string 丕丏业世丁丅丝业万; //Field offset: 0x238
	private static string 万专丌丙丟丕与万丛; //Field offset: 0x240
	internal static string 东丕丛丄丁不丗丈丐; //Field offset: 0x248
	internal static string 万上丞丄丅上不丘丝; //Field offset: 0x250
	internal static string 丛丘专丁丟且上下丙; //Field offset: 0x258
	private static string 丅丕一丙丈与丙丂丆; //Field offset: 0x260
	private static string 且下业丂一丗且一丞; //Field offset: 0x268
	private 丞丛丂丅万三丐丄七 丛上不业丆一且丆上; //Field offset: 0x30
	[SerializeField]
	internal bool useNewWeaponSystem; //Field offset: 0x38
	private 丅上丈三丆专丒丆丄 业丅丒三三丄丅丘万; //Field offset: 0x40
	private 丞丈东与丌丏万万世 且一丆丅丁丝丄丟与; //Field offset: 0x48
	internal GameObject 丙丟丕丌丟万且东丕; //Field offset: 0x50
	internal float 丛丈丆业丅丅丝丐丟; //Field offset: 0x58
	internal string 丞丂丏丕丏丂与丁七; //Field offset: 0x60
	[CompilerGenerated]
	private GliderSettings <丑丐丒丒与丛丅一丗>k__BackingField; //Field offset: 0x68
	internal string 丗下业专世世丕东丌; //Field offset: 0x70
	private string 三丄东丐丝东丙丒专; //Field offset: 0x78
	private RoyaleAvatar 丏丅丟且且东丏丟且; //Field offset: 0x80
	public List<GameObject> currentRoyaleAvatarBackElements; //Field offset: 0x88
	private bool 丒丆丛且与丛不七业; //Field offset: 0x90
	internal GameObject 丏专丕丟丐东业丛丒; //Field offset: 0x98
	internal bool 不丈上不东与丆丈丏; //Field offset: 0xA0
	internal GameObject 丘丙三丐丄世三专上; //Field offset: 0xA8
	private float 丈专丑东丈业丝丄丂; //Field offset: 0xB0
	private float 不丆丄东丛丒丕丘万; //Field offset: 0xB4
	private Mesh 业丁一上丅丘丌一丛; //Field offset: 0xB8
	private Mesh 丆丌万丑丞一三专业; //Field offset: 0xC0
	private Mesh 丈丝上不丕丝丅万与; //Field offset: 0xC8
	private Transform[] 丝丁丏万丂丙专丞丄; //Field offset: 0xD0
	private Transform[] 丝丒丌一丕丏与丗丆; //Field offset: 0xD8
	private Transform[] 万丆丙专丂东业丞世; //Field offset: 0xE0
	[SerializeField]
	private SkinnedMeshRenderer defaultArmsMeshRenderer; //Field offset: 0xE8
	private Coroutine 丕业丝丒丟下丌丘丈; //Field offset: 0xF0
	private Coroutine 丘丞与丐丐丞且专业; //Field offset: 0xF8
	public RuntimeAnimatorController defaultAnimatorController; //Field offset: 0x100
	private bool 丒丌丅万下与上丘丘; //Field offset: 0x108
	private Coroutine 三丗且丛丛丞丐不丘; //Field offset: 0x110
	private bool 与丐一丏丕专丟业丕; //Field offset: 0x118
	private Transform 丞丑丂且三丞七丛丌; //Field offset: 0x120
	private Coroutine 与丐丅丛不丆丐丝丝; //Field offset: 0x128
	private KeyValuePair<int, string> 专东丕上专丞丛丂专; //Field offset: 0x130
	private int 业东丄丞东一丘丏与; //Field offset: 0x140
	private readonly Dictionary<string, int> 丕丆丒丐丟丘且丄丞; //Field offset: 0x148
	private readonly Dictionary<string, int> 与专丁丐丞专万丑丘; //Field offset: 0x150
	[CompilerGenerated]
	private int <与业不丂世一丐丂丕>k__BackingField; //Field offset: 0x158
	private Dictionary<string, PlayerMechBody> 丈丈丕丘丝下丝丑丘; //Field offset: 0x160
	public EmojiChat battleEmojiHolder; //Field offset: 0x168
	private readonly Vector3 丂世万且丟丗丒丕丞; //Field offset: 0x170
	private readonly Vector3 下不上丅丈丟世丅专; //Field offset: 0x17C
	public BoxCollider headCollider; //Field offset: 0x188
	public Transform headColliderPivot; //Field offset: 0x190
	public AudioClip healthUpSounds; //Field offset: 0x198
	public AudioClip ammoUpSound; //Field offset: 0x1A0
	[SerializeField]
	private GameObject[] royalePlayerBodyObjects; //Field offset: 0x1A8
	public Collider _aimCollider; //Field offset: 0x1B0
	public Collider _bodyAimCollider; //Field offset: 0x1B8
	public Collider _headAimCollider; //Field offset: 0x1C0
	internal 业丘一丏下丏业丞丘 一丛丟丘丅上丕东丈; //Field offset: 0x1C8
	public PlayerArrowToPortalController playerArrowToPortalController; //Field offset: 0x1D0
	public GameObject armorPoint; //Field offset: 0x1D8
	public CameraFacingBilloard arrowToPortalPoint; //Field offset: 0x1E0
	[SerializeField]
	private OutlineEffectComponent enemyOutlineEffect; //Field offset: 0x1E8
	[SerializeField]
	private OutlineEffectComponent allyOutlineEffect; //Field offset: 0x1F0
	[SerializeField]
	private CharacterDepthPrepassComponent outlineDepthPrepass; //Field offset: 0x1F8
	[SerializeField]
	private bool alwaysShowAllyOutline; //Field offset: 0x200
	[SerializeField]
	private CameraFacingBilloard enemyBacklight; //Field offset: 0x208
	[SerializeField]
	private CameraFacingBilloard allyBaclight; //Field offset: 0x210
	private readonly List<Renderer> 七一丘丕业丘丆东专; //Field offset: 0x218
	private readonly HashSet<Renderer> 与丐丘丒丛专下丝三; //Field offset: 0x220
	private float 一丌七丙丅七丙丛丛; //Field offset: 0x228
	private float 万东且不专一万万丐; //Field offset: 0x22C
	private bool 一下丁丙丒万万世丝; //Field offset: 0x230
	private bool 丅丄丕丁三东专丘丐; //Field offset: 0x231
	private bool 丙丐丑与七丒丛七丌; //Field offset: 0x232
	private bool 丁万丙丛丄丂丅与丏; //Field offset: 0x233
	private Color 且丁丟专上丌丟丟丗; //Field offset: 0x234
	private Color 丌东丈三与丆丒下丕; //Field offset: 0x244
	public GameObject blackMark; //Field offset: 0x258
	public CapsuleCollider bodyCollayder; //Field offset: 0x260
	public ParticleBonuse[] bonusesParticles; //Field offset: 0x268
	public GameObject bootsPoint; //Field offset: 0x270
	public GameObject bulletPrefab; //Field offset: 0x278
	public GameObject bulletPrefabFor252; //Field offset: 0x280
	public GameObject bulletPrefabRed; //Field offset: 0x288
	public GameObject capesPoint; //Field offset: 0x290
	public AudioClip ChangeGrenadeClip; //Field offset: 0x298
	public AudioClip ChangeWeaponClip; //Field offset: 0x2A0
	public AudioClip ChangeWeaponClip_Backup; //Field offset: 0x2A8
	public AudioClip ChangeWeaponClip_Primary; //Field offset: 0x2B0
	public AudioClip ChangeWeaponClip_Melee; //Field offset: 0x2B8
	public AudioClip ChangeWeaponClip_Special; //Field offset: 0x2C0
	public AudioClip ChangeWeaponClip_Sniper; //Field offset: 0x2C8
	public AudioClip ChangeWeaponClip_Heavy; //Field offset: 0x2D0
	public GameObject chatViewer; //Field offset: 0x2D8
	public AudioClip clickShop; //Field offset: 0x2E0
	public AudioClip damageArmorPlayerSound; //Field offset: 0x2E8
	public AudioClip damageBattleRoyalZoneSound; //Field offset: 0x2F0
	public AudioClip damagePlayerSound; //Field offset: 0x2F8
	public AudioClip deadPlayerSound; //Field offset: 0x300
	public ColliderCollisions dronePoint; //Field offset: 0x308
	public GameObject exoskeletonPoint; //Field offset: 0x310
	public AudioClip fallPlayerSound; //Field offset: 0x318
	public AudioClip flagCaptureClip; //Field offset: 0x320
	public AudioClip flagGetClip; //Field offset: 0x328
	public AudioClip flagLostClip; //Field offset: 0x330
	public GameObject flagPoint; //Field offset: 0x338
	public AudioClip flagPointClip; //Field offset: 0x340
	public AudioClip flagScoreEnemyClip; //Field offset: 0x348
	public AudioClip flagScoreMyCommandClip; //Field offset: 0x350
	public GameObject fpsPlayerBody; //Field offset: 0x358
	public AudioClip getWeaponBonusSound; //Field offset: 0x360
	public Camera gunCamera; //Field offset: 0x368
	public GameObject hatsPoint; //Field offset: 0x370
	public GameObject headShotParticle; //Field offset: 0x378
	public AudioClip headShotSound; //Field offset: 0x380
	public GameObject healthParticle; //Field offset: 0x388
	public Texture hitTexture; //Field offset: 0x390
	public AudioClip invisibleActivSound; //Field offset: 0x398
	public AudioClip invisibleDeactivSound; //Field offset: 0x3A0
	public AudioClip jetpackActivSound; //Field offset: 0x3A8
	public GameObject jetPackSound; //Field offset: 0x3B0
	public 不与一不丛一丗东一 WeaponShieldEffect; //Field offset: 0x3B8
	public GameObject likePrefab; //Field offset: 0x3C0
	public GameObject teammateDamageBuffParticles; //Field offset: 0x3C8
	private bool 三与东丁丌丒东丈丆; //Field offset: 0x3D0
	public PlayerConsumables consumables; //Field offset: 0x3D8
	internal string 丄丐下七世东下丘上; //Field offset: 0x3E0
	private GameObject 丁丌东世七丌丛丂丄; //Field offset: 0x3E8
	[CompilerGenerated]
	private GameObject <丑丆丞丈万丟一丏丘>k__BackingField; //Field offset: 0x3F0
	private Coroutine 丘专丟丈丑三丛丘丘; //Field offset: 0x3F8
	public bool isHideInHideFromMonster; //Field offset: 0x400
	private TimedVisualEffect 丏丄丘上丂且丏丅丐; //Field offset: 0x408
	private ParticleSystem[] 东万万上丐丒东丆且; //Field offset: 0x410
	private List<ParticleSystem[]> 与七丞丙丈丗丗与东; //Field offset: 0x418
	private Animation 东东上丑不丛丝且丈; //Field offset: 0x420
	public Transform wingsPonint; //Field offset: 0x428
	private GameObject 丘丛丕三丌丄丒丆七; //Field offset: 0x430
	private List<ParticleSystem> 一丙与专丐专丒丞丈; //Field offset: 0x438
	public Transform jetPackPoint; //Field offset: 0x440
	private GameObject 丕丄且且丗七丄业丈; //Field offset: 0x448
	internal Stopwatch 丌东丆上万与万丕丁; //Field offset: 0x450
	private GameObject 三万一东丞丐东丘丂; //Field offset: 0x458
	private BearMechBody 丙且万七且东七业下; //Field offset: 0x460
	public GameObject mechBearPoint; //Field offset: 0x468
	public AudioSource mechBearExplosionSound; //Field offset: 0x470
	public Transform myCameraContainer; //Field offset: 0x478
	public PlayerSynchStream myPersonNetwork; //Field offset: 0x480
	public Transform myPlayerTransform; //Field offset: 0x488
	public Transform myWeaponTransform; //Field offset: 0x490
	public PlayerScoreController myScoreController; //Field offset: 0x498
	public GameObject nickLabelContainer; //Field offset: 0x4A0
	public TextMesh nickLabel; //Field offset: 0x4A8
	private TextMeshBounds 丆业丗丄丐丞不丕丏; //Field offset: 0x4B0
	[SerializeField]
	internal BadNetworkBlinkingController badConnectionIcon; //Field offset: 0x4B8
	public ColliderCollisions[] petPointsFlying; //Field offset: 0x4C0
	public ColliderCollisions[] petPointsGround; //Field offset: 0x4C8
	public PhotonView photonView; //Field offset: 0x4D0
	public PhotonView photonViewGroup0; //Field offset: 0x4D8
	public PixelView pixelView; //Field offset: 0x4E0
	public GameObject placemarkerMark; //Field offset: 0x4E8
	public List<GameObject> cursedMark; //Field offset: 0x4F0
	public GameObject armRaceCrown; //Field offset: 0x4F8
	public ClassIconController classIcon; //Field offset: 0x500
	public PumpkinHuntingPlayerCounter pumpkinCounter; //Field offset: 0x508
	public StatusIconHolder statusIconHolder; //Field offset: 0x510
	public SkinnedMeshRenderer playerBodyRenderer; //Field offset: 0x518
	public SkinnedMeshRenderer playerHeadRenderer; //Field offset: 0x520
	public SkinnedMeshRenderer playerArmsRenderer; //Field offset: 0x528
	public SkinnedMeshRenderer playerLegsRenderer; //Field offset: 0x530
	public GameObject playerDeadPrefab; //Field offset: 0x538
	public Transform PlayerHeadTransform; //Field offset: 0x540
	public AudioClip killerInvisActivSound; //Field offset: 0x548
	public AudioClip portalSound; //Field offset: 0x550
	public AudioClip potionSound; //Field offset: 0x558
	[SerializeField]
	public float shoulderZoomFovForScope; //Field offset: 0x560
	public GameObject turretPoint; //Field offset: 0x568
	public GameObject turretPrefab; //Field offset: 0x570
	public AudioClip WeaponBonusClip; //Field offset: 0x578
	public AudioSource wingsSound; //Field offset: 0x580
	internal Material[] 丒丒丘不丁丕下下七; //Field offset: 0x588
	internal Material[] 丄万丞世三世下丟丄; //Field offset: 0x590
	internal Material[] 丘万丛丛且上丑丘三; //Field offset: 0x598
	internal Material[] 丟丑丗丞三万丌丈丂; //Field offset: 0x5A0
	internal Shader[] 丂专且丕世东丙丁丆; //Field offset: 0x5A8
	internal int[] 专一丝丄丙且丌丙丘; //Field offset: 0x5B0
	internal Material[] 丂与丕七丅丒丏业丅; //Field offset: 0x5B8
	internal Shader[] 丕专万丟丗丝上上丟; //Field offset: 0x5C0
	internal int[] 与专世七七世下丏丘; //Field offset: 0x5C8
	internal Material[] 丑上下专三上专丕丌; //Field offset: 0x5D0
	internal Material[] 丐丒丈丅三丛丘丘与; //Field offset: 0x5D8
	internal Material[] 丕上下丕万且丙丛七; //Field offset: 0x5E0
	internal GameObject 丝丑丟上丏下丒丞一; //Field offset: 0x5E8
	internal float 丝丈丙丑丑丙丈丒东; //Field offset: 0x5F0
	internal bool 丘且且专丁业丘丝丘; //Field offset: 0x5F4
	internal bool 业业丛世丌三丌世三; //Field offset: 0x5F5
	internal StoreKitEventListener 与丁专丑丂七丄万丐; //Field offset: 0x5F8
	[CompilerGenerated]
	private Action<string> 丒丞不丅丟三与丈丅; //Field offset: 0x600
	internal GameObject 不丒世丂东丈丑上丟; //Field offset: 0x608
	internal Texture 且与丆丕丑世丕七专; //Field offset: 0x610
	internal int 东业业丘丄世下下上; //Field offset: 0x618
	internal int 七丏丘上丅丂丝业与; //Field offset: 0x61C
	internal int 与丝丞丙丄丈丟专丁; //Field offset: 0x620
	internal int 东专丘丂三且与丈丞; //Field offset: 0x624
	internal int 三丂七丒且丌丈丆且; //Field offset: 0x628
	internal Vector3 七万丟丗丑专专丄下; //Field offset: 0x62C
	internal float 三万丒丞丑万丛业不; //Field offset: 0x638
	internal float 丘上专丄丟不丙丐丕; //Field offset: 0x63C
	internal int 丁丂不不丛丑丌专丐; //Field offset: 0x640
	internal GameObject 不丑三丑丕业丝丝与; //Field offset: 0x648
	internal int 一七万三世丗丄丛丂; //Field offset: 0x650
	private string 业下丁万下与一丐万; //Field offset: 0x658
	internal int 丟丙丈丈世丑丗七业; //Field offset: 0x660
	internal float 丒与丄丒上与下三与; //Field offset: 0x664
	internal FlagController 丙一东东专丈丒丁丘; //Field offset: 0x668
	internal FlagController 丛万与下丒一且丟丂; //Field offset: 0x670
	internal FlagController 丗且丘丁丕万与且上; //Field offset: 0x678
	internal List<WeaponBonusItem> 丁不不丗下丑上丙丛; //Field offset: 0x680
	[SerializeField]
	internal List<EffectBones> effectObjects; //Field offset: 0x688
	internal List<int> 丁丏业与丅一七丏丑; //Field offset: 0x690
	internal HashSet<PickUpObject> 下丅丛万丏万丆世丕; //Field offset: 0x698
	internal List<ChestBatleRoyale> 丕丝三丟七丝上丅丁; //Field offset: 0x6A0
	internal Transform 丁丈丆丕世丝丘丙丗; //Field offset: 0x6A8
	internal InGameGUI 丕丙丅丂丛丌丟丄三; //Field offset: 0x6B0
	public float delayForHideChargeBar; //Field offset: 0x6B8
	internal float 一丐丅丞下丁丟丆丝; //Field offset: 0x6BC
	internal bool 丑下丅丅丑东丅丞世; //Field offset: 0x6C0
	internal bool 丞业上上丞丞丞三万; //Field offset: 0x6C1
	internal bool 世丏业下丟丞东丆丟; //Field offset: 0x6C2
	private bool 丟丕专与丝丆业东丞; //Field offset: 0x6C3
	internal bool 丙与丘丐丆丁丏丄丆; //Field offset: 0x6C4
	internal bool 丒丑丌专丏丘不丕丄; //Field offset: 0x6C5
	internal bool 上丁丄丕与丘丅丈丕; //Field offset: 0x6C6
	internal bool 丒丞丂万丆丌丙七丅; //Field offset: 0x6C7
	internal bool 丒万丒丂丟且一丄丐; //Field offset: 0x6C8
	[CompilerGenerated]
	private float <丒丅丕丝且丆丑丙丗>k__BackingField; //Field offset: 0x6CC
	private bool 不丒丘丁上丐上丄丘; //Field offset: 0x6D0
	internal bool 不丗丂东不丆万丐东; //Field offset: 0x6D1
	internal bool 丑业丐丙丐丒丏丄丞; //Field offset: 0x6D2
	internal bool 与丝与与万丑丙一丂; //Field offset: 0x6D3
	internal bool 丏丗专丈丛丝丂丕丒; //Field offset: 0x6D4
	internal bool 丘丅丂上丈丙丏丑一; //Field offset: 0x6D5
	internal bool 丕下且丌丕三丕且丂; //Field offset: 0x6D6
	private bool 丂且丛专丕丞丌丞丐; //Field offset: 0x6D7
	internal bool 丅世丄丒丐丞丛丂丂; //Field offset: 0x6D8
	private bool 三丟上丌上专丝丗不; //Field offset: 0x6D9
	private bool 不丛丑丁丄上丕丙不; //Field offset: 0x6DA
	internal bool 丙上丒丝世丏丝且且; //Field offset: 0x6DB
	internal bool 丘七丄世丆丑丈丆三; //Field offset: 0x6DC
	internal bool 下下丑万丆丌不丑世; //Field offset: 0x6DD
	internal bool 丏且一丏丕一业丞丒; //Field offset: 0x6DE
	internal bool 世丙丐丈且七丒万上; //Field offset: 0x6DF
	internal bool 丗丂丁业丏七丗丁丐; //Field offset: 0x6E0
	internal bool 丞三下不与东丑丏丄; //Field offset: 0x6E1
	internal bool 与丛且丅丁丟与丌一; //Field offset: 0x6E2
	internal bool 下万且与世三丆丟丁; //Field offset: 0x6E3
	internal bool 丂下与丐与专专业东; //Field offset: 0x6E4
	internal bool 丐丄一丑丑丐专丁丝; //Field offset: 0x6E5
	private bool 丞丄丁不丅下业丆七; //Field offset: 0x6E6
	internal bool 丞专丐丛丝专丁丘丒; //Field offset: 0x6E7
	internal 丟七丑丏丟丌丑丌丝[] 丕丘与丈三与丕三丁; //Field offset: 0x6E8
	internal float 世世丐丌丄丞三丟丘; //Field offset: 0x6F0
	[HideInInspector]
	internal Vector3 丟业上丐丏三丞丙丞; //Field offset: 0x6F4
	[HideInInspector]
	internal bool 丏丌丁丐丟丟一世丄; //Field offset: 0x700
	[HideInInspector]
	internal Quaternion 丕丞丟东专丐丂丏与; //Field offset: 0x704
	internal float 万业丆且丁丆丟上万; //Field offset: 0x714
	internal 丝且世丝丐业丏丂丟 业丅丕世丑万丐丝丂; //Field offset: 0x718
	internal List<丞专三且下丅丞与丕> 丝一丌下世丈专七丈; //Field offset: 0x720
	internal int 三丙丕东丛东丑丘丐; //Field offset: 0x728
	internal Transform 三不丄丂下不一东业; //Field offset: 0x730
	internal GameObject 丒丕业业丟丌七丈不; //Field offset: 0x738
	private bool 丛东丈世丝丞丈世业; //Field offset: 0x740
	private WeaponContainer 一丆丁一丙丈专丄不; //Field offset: 0x748
	private WeaponSounds 与与万丄丆丝丞丗下; //Field offset: 0x750
	internal 丐万丌丕丒丆丌丛下 上下且三丗丂丟万七; //Field offset: 0x758
	internal 丈丛与三上一丏不上 上丂业丟与专丙不丆; //Field offset: 0x760
	internal 东三专丂与与丂丅丞 与与丐丁丈丏丛东丅; //Field offset: 0x768
	[CompilerGenerated]
	private int <丒丏下万下上不世丄>k__BackingField; //Field offset: 0x770
	internal PlayerDamageable 上丟业丆丟丟丒丕上; //Field offset: 0x778
	internal FlagController 丑丘丁丁丝上专丅且; //Field offset: 0x780
	internal string 专且丗一丆丌丝丆专; //Field offset: 0x788
	internal NetworkStartTable 业不业丞专下丟丞丟; //Field offset: 0x790
	internal int 丆丁世丞专丁丂三丈; //Field offset: 0x798
	[SerializeField]
	internal SkinName mySkinName; //Field offset: 0x7A0
	internal GameObject 东七不丏丙不与下一; //Field offset: 0x7A8
	internal string 不丑丐丑一丕丙丄丆; //Field offset: 0x7B0
	internal NetworkStartTableNGUIController 丗七丑丙丈丘丑丘万; //Field offset: 0x7B8
	internal string 丐下东丟一一上丐丟; //Field offset: 0x7C0
	internal Player_move_c 丝丝不丛丛丁下丕下; //Field offset: 0x7C8
	internal Texture 丈丌世丟丘丆不万七; //Field offset: 0x7D0
	internal Player_move_c 万业丁丆丆上丏万业; //Field offset: 0x7D8
	internal GameObject 丂七丁丙且世专丈与; //Field offset: 0x7E0
	internal int 东丆丐丟专丌与丐丈; //Field offset: 0x7E8
	internal int 丌且且丘丙丛丕万丈; //Field offset: 0x7EC
	internal int 丄七丛专丝丌与三东; //Field offset: 0x7F0
	internal bool 丄丈丐业丛一丗丂丞; //Field offset: 0x7F4
	internal bool 一七丛业丏丞不丄丐; //Field offset: 0x7F5
	internal bool 丁丅丙丝东丞上丄丘; //Field offset: 0x7F6
	internal float 且丟丛丆丈丕丑丄东; //Field offset: 0x7F8
	internal bool 专一丈且丗丈不丌丘; //Field offset: 0x7FC
	internal bool 丝万丐丏丏丂七丏万; //Field offset: 0x7FD
	internal int 不丙丘丛丒丄丗且丕; //Field offset: 0x800
	internal int 下上一不与丄丆丌丞; //Field offset: 0x804
	internal PixelView 丁且丗下业与丄丅专; //Field offset: 0x808
	internal float 东丌丐丞一世丞世且; //Field offset: 0x810
	internal float 丆丆丝丐丟丝一业东; //Field offset: 0x814
	internal string 万丅且丈不七专丞丂; //Field offset: 0x818
	internal bool 丁下丅下下东丆专丂; //Field offset: 0x820
	internal float[] 丝丘丙丗丆世丝一下; //Field offset: 0x828
	internal float 不丂丗丞丕丐丈丂丞; //Field offset: 0x830
	internal float 丝丒丏丞丆且丐且业; //Field offset: 0x834
	internal float 丑与东不丐世三三世; //Field offset: 0x838
	internal float 丕丛丛丐丑丞丈丌丝; //Field offset: 0x83C
	internal TrainingController 业东丌丐且业丑丁丆; //Field offset: 0x840
	internal string 丝丏专丝丙丘丄丏丞; //Field offset: 0x848
	internal int 万丂一三上业丂一丒; //Field offset: 0x850
	internal visibleObjPhoton 丄专丘丈丄丝且丑丌; //Field offset: 0x858
	internal bool 丑不下丙丑丙丅三七; //Field offset: 0x860
	internal ZombiManager 丘下与万专丘丙丟丘; //Field offset: 0x868
	internal GameObject[] 丝专东世丄一丄业丝; //Field offset: 0x870
	internal List<SetPosInArmor> 万专世丁丌丏丄丙世; //Field offset: 0x878
	private WeaponManager 丛丄丏丗上且万丄七; //Field offset: 0x880
	private IDisposable 丆丟丄丗丌东业不上; //Field offset: 0x888
	private bool 万丛丙丑世丒丙丆一; //Field offset: 0x890
	private float[] 丒三下丑丒丕丐三丗; //Field offset: 0x898
	private float 上丟与丁丆三丐丂丛; //Field offset: 0x8A0
	private float[] 丑丞丒丗与丑丘丏丌; //Field offset: 0x8A8
	private Coroutine 丞丑丘三东与丑丟丁; //Field offset: 0x8B0
	private bool 丁业丄丈七专一万世; //Field offset: 0x8B8
	private bool 一丒七丈三东下专世; //Field offset: 0x8B9
	private GameObject 丏丆丛万丘丈丗不下; //Field offset: 0x8C0
	private PortalForPlayerController 下丄业且丕丆丑丏且; //Field offset: 0x8C8
	private bool 下丕不且万丂丏东丆; //Field offset: 0x8D0
	private bool 丆丗万万世丗与丈专; //Field offset: 0x8D1
	private 丝且世丝丐业丏丂丟 一丘丕东丕丗丁丌丆; //Field offset: 0x8D4
	private 丝且世丝丐业丏丂丟 丝丙与丈丐丛丌丈一; //Field offset: 0x8DC
	private readonly 东丟一丝丝三丛万丈 一丘丏世丂丙丑丈七; //Field offset: 0x8E8
	private float 丑万丑东七上下丈丝; //Field offset: 0x8F0
	private int 丗专且万上丑万丗世; //Field offset: 0x8F4
	private int 丅丒与东三丞丙丘与; //Field offset: 0x8F8
	private bool 丝不下丈不东一丛丑; //Field offset: 0x8FC
	private Pauser 东丌丏丛一丐丄一七; //Field offset: 0x900
	private List<ParticleSystem[]> 丙丛上丞丐丌下三丌; //Field offset: 0x908
	private float 丙丄且丏上丆丆丕上; //Field offset: 0x910
	private string 丂丒不丗专丞丂丈与; //Field offset: 0x918
	private string 丏丄下丞丂丈世丌丘; //Field offset: 0x920
	private float 上不世丐丒丙专世不; //Field offset: 0x928
	private float 丌丐不丏丅一丂丟丘; //Field offset: 0x92C
	private float 丟三不万丄丕且丟丗; //Field offset: 0x930
	private GameObject 万丗三丌万一上丁丌; //Field offset: 0x938
	private GameObject 丘丂业一上丝东万业; //Field offset: 0x940
	private GameObject 丏丈世丐业不丅丌丛; //Field offset: 0x948
	private string 不东与东丂专业三丂; //Field offset: 0x950
	private string 丑丄丄丅丗丝专上丑; //Field offset: 0x958
	private Vector3 丏丗不万丐业丌丞丛; //Field offset: 0x960
	private Quaternion 万与业丒万丅丞丞丛; //Field offset: 0x96C
	private bool 丄丈丆丐丐丟万丘丅; //Field offset: 0x97C
	private string 丕东东丐三丄丙丑丕; //Field offset: 0x980
	private string 丁丝丌下丒七丂东丟; //Field offset: 0x988
	private int 丗丈丅下丌丏丛下且; //Field offset: 0x990
	private int[] 七丕三丛丌丌丝与丘; //Field offset: 0x998
	public Dictionary<string, int> counterSerialsWeapons; //Field offset: 0x9A0
	public Dictionary<string, int> counterHeadshotsSerialsWeapons; //Field offset: 0x9A8
	private int 丁丑七丕丑七东东丘; //Field offset: 0x9B0
	private int 与与丙丅不丙丙世专; //Field offset: 0x9B4
	private 七丏万丂丝丘丆丝与 丆丅且上下专丄且专; //Field offset: 0x9B8
	private string 且丙丝丏七丘与三丙; //Field offset: 0x9C0
	private int 丛万七与三丈与丌丐; //Field offset: 0x9C8
	private 丄丗且丘丞东三上丝 丒丌专丐丌七丏丝丝; //Field offset: 0x9D0
	private GameObject 丙丑丆七丏丝业丄丟; //Field offset: 0x9D8
	private ExperienceController 丂丘丒丗上丄七丛不; //Field offset: 0x9E0
	internal int 丏丅下丒丏三丕丝丛; //Field offset: 0x9E8
	private int 万丑丟七丁丒丄丅丟; //Field offset: 0x9EC
	private readonly string[] 上丑专丙上丏丑丏下; //Field offset: 0x9F0
	private bool 丙丁上丘丁丁丄业丘; //Field offset: 0x9F8
	private 丝且世丝丐业丏丂丟 与万丑七丏丙丅丆业; //Field offset: 0x9FC
	[SerializeField]
	private ImpactReceiver _impactReceiver; //Field offset: 0xA08
	private float 丐世丂且丒丄丞丁丅; //Field offset: 0xA10
	private string 丝丘不业丗专丗上丞; //Field offset: 0xA18
	private string 不丒丙万丛丞与丘丐; //Field offset: 0xA20
	private string 丌丛丅世丒不与丂七; //Field offset: 0xA28
	private string 丞三专丅丌丝丝丅专; //Field offset: 0xA30
	private string 业三丟丛丟丕丂且丏; //Field offset: 0xA38
	private string 丞业丐业东丐万丂丕; //Field offset: 0xA40
	private bool 丆丐下丏丛一丙专一; //Field offset: 0xA48
	private bool 专业且丞丘丘丕丒世; //Field offset: 0xA49
	private bool 丘丒丐丗不丄上丁丐; //Field offset: 0xA4A
	private bool 丐与一丟丁东且下世; //Field offset: 0xA4B
	private bool 丙专丗丄七丛万丁丝; //Field offset: 0xA4C
	private bool 丙丐与丟业丙业丞七; //Field offset: 0xA4D
	private bool 丄不丛丙丛丛三丆三; //Field offset: 0xA4E
	private bool 丕丒丟一不丆丐丑丈; //Field offset: 0xA4F
	private bool 丕上一上丂一丞三丙; //Field offset: 0xA50
	private bool 下万万一专丛七丘万; //Field offset: 0xA51
	private bool 不一世上不丟丈下东; //Field offset: 0xA52
	private bool 专世丐上三丛不业丌; //Field offset: 0xA53
	private Vector3 世丞丄丅丛丞专下丗; //Field offset: 0xA54
	private float 丄丁丟丑业丅不丞七; //Field offset: 0xA60
	private NJGMapItem 丁业丙丗且丆七业丒; //Field offset: 0xA68
	private bool 丌丆专丂丒不万丐丁; //Field offset: 0xA70
	private GameObject 专与丙丛且丝丂丞三; //Field offset: 0xA78
	private float 丅丒上丕丄丝不丘专; //Field offset: 0xA80
	private 丝且世丝丐业丏丂丟 丈丂且万万丘且世七; //Field offset: 0xA84
	private 丝且世丝丐业丏丂丟 丁丙七万且丑不丛丁; //Field offset: 0xA8C
	private int 万丏丁上丈丙丕丟丏; //Field offset: 0xA94
	private float 丈三丝上丁万世丅丟; //Field offset: 0xA98
	private float 丆丙世上东专一丅下; //Field offset: 0xA9C
	private Color[] 丅丏丑丁业丘业世丈; //Field offset: 0xAA0
	private int 丁丛世丗丑丆东丂与; //Field offset: 0xAA8
	private Shader[] 丂丗丒丈丗丙丒丂一; //Field offset: 0xAB0
	private Material 丅丐一丌丅丐世丌丑; //Field offset: 0xAB8
	private Material[][] 丁丛业丏丁万丑与专; //Field offset: 0xAC0
	private MinMaxGradient[] 丟万丏丁东丟丒丅丟; //Field offset: 0xAC8
	private List<MinMaxGradient[]> 丟专丁不丈丙业三万; //Field offset: 0xAD0
	private int 丆丌与丞丌世一丛丑; //Field offset: 0xAD8
	private List<业丐丕丛丗七丛与丗> 丝东丏且丁专丗丏丛; //Field offset: 0xAE0
	internal List<GameObject> 丆丁丆丁东丐丒丛丕; //Field offset: 0xAE8
	internal string 丛丐丘丕丐业丒丘丏; //Field offset: 0xAF0
	private Coroutine 丛丏万丘与万丏丌丘; //Field offset: 0xAF8
	private Coroutine 一丏丞丐万丁丘三丁; //Field offset: 0xB00
	private int 丑与上丙丘业丂丞丕; //Field offset: 0xB08
	private List<Rocket> 丆丑丕七业七业丐丐; //Field offset: 0xB10
	private int 一丕丂下丝业丈与丆; //Field offset: 0xB18
	private bool 丛且世丁下丄业丆且; //Field offset: 0xB1C
	private int 世丐丕丆业丅丑下丑; //Field offset: 0xB20
	private Coroutine 上丑且一与丟与丝一; //Field offset: 0xB28
	[SerializeField]
	private float shoulderZoomCamDistance; //Field offset: 0xB30
	[SerializeField]
	private float shoulderZoomCamSpeed; //Field offset: 0xB34
	[SerializeField]
	private float shoulderZoomFovChangeSpeed; //Field offset: 0xB38
	private bool 丁且丛丂下丕丑丄一; //Field offset: 0xB3C
	private bool 不一世丘丅丐丄丂丌; //Field offset: 0xB3D
	private bool 下丟丛东丑三与丟丝; //Field offset: 0xB3E
	private bool 丂丌丗丏专丅且丟丒; //Field offset: 0xB3F
	private bool 丁丛与丆且丛业且丁; //Field offset: 0xB40
	private Shader 上世下一丞且丄丝丟; //Field offset: 0xB48
	private Vector3 丌一丕丙丛丝丌不业; //Field offset: 0xB50
	internal float 丆丆上丟丗不丛一丒; //Field offset: 0xB5C
	private float 丛上上丞万丑三七丗; //Field offset: 0xB60
	private float 下一丌丛丐丁不专万; //Field offset: 0xB64
	private float 丘东世丂丟七三世一; //Field offset: 0xB68
	private float 专丛专万丈丝丆丙下; //Field offset: 0xB6C
	private float 丆丆丆万世丁不东七; //Field offset: 0xB70
	private float 上专业与不不且与丝; //Field offset: 0xB74
	private Dictionary<string, int> 丙下下上与世丁丂丘; //Field offset: 0xB78
	private Color 一丄丙丟与丆丄丛丕; //Field offset: 0xB80
	private Color 世万丄丈丛丂下与一; //Field offset: 0xB90
	[SerializeField]
	private Vector3 sniperZoomWeaponPositionFPS; //Field offset: 0xBA0
	[CompilerGenerated]
	private bool <丕丝丘丐丌东丘东丆>k__BackingField; //Field offset: 0xBAC
	[CompilerGenerated]
	private float <上一丗丙东丄丄丕业>k__BackingField; //Field offset: 0xBB0
	[CompilerGenerated]
	private int <与丑万上上业丛业丝>k__BackingField; //Field offset: 0xBB4
	internal Dictionary<int, float> 丙丌万丙丂丟丝丐上; //Field offset: 0xBB8
	internal int 七世丒丏丈丘丅丟丛; //Field offset: 0xBC0
	private bool 丌丒三万丗丒丘与一; //Field offset: 0xBC4
	private bool 丄丁上且三业丕丏世; //Field offset: 0xBC5
	internal PlayerBotController 丁万丈丝世丅丏丐与; //Field offset: 0xBC8
	private AudioSource 丑丘丈世下上万丁丗; //Field offset: 0xBD0
	private AudioSource 上七丑丆丄不不丐丆; //Field offset: 0xBD8
	private List<int> 与一丛下丛一且且丘; //Field offset: 0xBE0
	private bool 丌上丒丗丄丆与专丐; //Field offset: 0xBE8
	private float 七下不世三丕丄业东; //Field offset: 0xBEC
	private bool 上三东万三专专丝丈; //Field offset: 0xBF0
	private float 上上丁与一丆丟三丒; //Field offset: 0xBF4
	private float 丂丈丒丑上丆丄丅且; //Field offset: 0xBF8
	private bool 专丒东世丒丒业丕不; //Field offset: 0xBFC
	private Vector3 万丁下丂与丈丈丙丁; //Field offset: 0xC00
	private Coroutine 丏丙东上丝丟丒三丅; //Field offset: 0xC10
	[CompilerGenerated]
	private bool <丝一丑丁丂专丛丟丈>k__BackingField; //Field offset: 0xC18
	private bool 一丅七丌丑下业丆世; //Field offset: 0xC19
	[CompilerGenerated]
	private bool <丗与丞丞丐三世业丈>k__BackingField; //Field offset: 0xC1A
	[CompilerGenerated]
	private PetEngine <丐丄丒丒下丞丙专丌>k__BackingField; //Field offset: 0xC20
	[CompilerGenerated]
	private GraffitiManager <一与丑且世丙东专丟>k__BackingField; //Field offset: 0xC28
	internal int 七丞三一专万世下下; //Field offset: 0xC30
	internal int 下丞三丙丁丅丏上丁; //Field offset: 0xC34
	[CompilerGenerated]
	private BattleRoyalZoneChecker <下万丁丘七丟丛与丂>k__BackingField; //Field offset: 0xC38
	private float 丁万丙丝丝丈东一丏; //Field offset: 0xC40
	public Dictionary<int, int> weaponsKills; //Field offset: 0xC48
	private Dictionary<string, int> 东三三专业丑三东不; //Field offset: 0xC50
	internal bool 三专万丒万丈丈上且; //Field offset: 0xC58
	internal 世业上丟七世丑万世 丐下世丈业丙东丟下; //Field offset: 0xC60
	public 丄丗且丘丞东三上丝[] charWeapon; //Field offset: 0xC68
	public 丄丗且丘丞东三上丝 charWeaponCurrent; //Field offset: 0xC70
	public 丄丗且丘丞东三上丝[] extractionWeapon; //Field offset: 0xC78
	public 丄丗且丘丞东三上丝 extractionWeaponCurrent; //Field offset: 0xC80
	private bool 丑丑丑丐丗上丄丟丏; //Field offset: 0xC88
	private bool 七丑一丆丘丝东丒七; //Field offset: 0xC89
	private bool 三丒东不丗丝丐世七; //Field offset: 0xC8A
	private Coroutine 丁上丗丅丐且丂专丂; //Field offset: 0xC90
	[CompilerGenerated]
	private 丏丑不丙东丙专丆丌 世丞丁丌丞不不下专; //Field offset: 0xC98
	[CompilerGenerated]
	private Action<bool> 上丞丒上丏七丕丏丏; //Field offset: 0xCA0
	private bool 世与与丛东下丟丙丈; //Field offset: 0xCA8
	private Coroutine 丗丘与丒七丘丏丂丞; //Field offset: 0xCB0
	private Coroutine 业丐上下丅业丗丐丌; //Field offset: 0xCB8
	[CompilerGenerated]
	private EventHandler<EventArgs> 丄丆三丞丘丈万东丄; //Field offset: 0xCC0
	internal 一丘丙三七丗丝丆丒 丛丈丒丙三业万丒业; //Field offset: 0xCC8
	private Coroutine 丗丄东不丄丘丌且丈; //Field offset: 0xCD0
	private Coroutine 业下下丛丌丑丝丅丄; //Field offset: 0xCD8
	private bool 丈与与三业且专不丗; //Field offset: 0xCE0
	private bool 丟丟且丌不丙丗丁丏; //Field offset: 0xCE1
	private Coroutine 东下专不丆丒丗且世; //Field offset: 0xCE8
	private AudioSource 丁丒一丆七与丒丗丏; //Field offset: 0xCF0
	internal bool 不丂且一丅丌丆专三; //Field offset: 0xCF8
	internal float 且且丟丈丑下丐丈世; //Field offset: 0xCFC
	internal float 丆丂丞丈丙丞万丙丆; //Field offset: 0xD00
	internal float 上一世丐万与上丂丕; //Field offset: 0xD04
	private Coroutine 且丏且与东丒业丛丒; //Field offset: 0xD08
	private string 丄丄丙丗丁丅丝丅业; //Field offset: 0xD10
	private 丂丐丛东且一丗丑丗 下不丈丂三丏下世不; //Field offset: 0xD18
	private float 丅丑丟丄丄下上丘丏; //Field offset: 0xD20
	private float 七丌丗与丁下丙丌世; //Field offset: 0xD24
	private float 丒丂丁与丂七丐业且; //Field offset: 0xD28
	private float 丘丙丟丌丌丂一丂丏; //Field offset: 0xD2C
	private float 万下丁世不丒万三万; //Field offset: 0xD30
	private float 丘业万一丕丐丗丑专; //Field offset: 0xD34
	[SerializeField]
	private AudioClip[] monsterRoar; //Field offset: 0xD38
	[SerializeField]
	private AudioClip killedByMonster; //Field offset: 0xD40
	[SerializeField]
	private List<世丅三不丞与丕世丝> monsterMutations; //Field offset: 0xD48
	private Vector3 丌且丁丙世东丟下业; //Field offset: 0xD50
	private Quaternion 丕丗东丟丂七万丗丟; //Field offset: 0xD5C
	[HideInInspector]
	public bool isMoving; //Field offset: 0xD6C
	private bool 三丞东丈丛东丄丂世; //Field offset: 0xD6D
	private bool 丈丂丁上东丝丏三一; //Field offset: 0xD6E
	public float currentDelayTimer; //Field offset: 0xD70
	internal bool 世丗三丙丑丂业三丞; //Field offset: 0xD74
	internal bool 专丞不丈世丛业丝七; //Field offset: 0xD75
	private bool 丄丘世丙且丒丕丅丟; //Field offset: 0xD76
	public bool IsWeaponDelay; //Field offset: 0xD77
	public float WeaponDelayTimeForFireButton; //Field offset: 0xD78
	internal HashSet<Player_move_c> 七丙不丂专东专丐丂; //Field offset: 0xD80
	internal 丙丁丒丆万丕丝丕丞 丁丆丟丄丙丄丝丅丛; //Field offset: 0xD88
	private Coroutine 丗丟丘丐丏丆丂丈丑; //Field offset: 0xD90
	internal bool 万丙丄不上丝丑三丌; //Field offset: 0xD98
	internal WorldPosIndicationItem 丅世世丅与下丕丞丙; //Field offset: 0xDA0
	private Color 东且上丝丅三专丈与; //Field offset: 0xDA8
	private Material 丒业丕业丒丛丑东丆; //Field offset: 0xDB8
	private Material 不业与下丕万丞一丑; //Field offset: 0xDC0
	private Material 下丐丛丑七丅丄丏丌; //Field offset: 0xDC8
	public Material nickLabelDefaultMaterial; //Field offset: 0xDD0
	public Material nickLabelThroughWallMaterial; //Field offset: 0xDD8
	private Renderer 专丑丁丆丐万丝丑丄; //Field offset: 0xDE0
	internal bool 与丕丅专一丄丛与世; //Field offset: 0xDE8
	private float 丅丟丒丙丌与不丙七; //Field offset: 0xDEC
	private 丞丟一丄不下丁业丆 七丄专丈下丅且丆且; //Field offset: 0xDF0
	private Vector3 不丙丙丛丗与丑丁丂; //Field offset: 0xDF4
	internal float 下世丟业丐丞不且丂; //Field offset: 0xE00
	private int 丆丝一丞丁万七丆七; //Field offset: 0xE04
	private int 丗且丏一丑专丛丙与; //Field offset: 0xE08
	private float 丂丝丟丛丝丛下下丏; //Field offset: 0xE0C
	private readonly Dictionary<丁丏丙且丘东上且世, Coroutine> 丌上丘三丘丟三七丐; //Field offset: 0xE10
	private readonly Dictionary<丁丏丙且丘东上且世, PlayerEffectSettings> 丛丁下丈世专丄丑丌; //Field offset: 0xE18
	private Coroutine 一丐专丁七业一丟三; //Field offset: 0xE20
	public float gadgetReflectorCoeff; //Field offset: 0xE28
	private Coroutine 丙丐丈专丁丈丗世丛; //Field offset: 0xE30
	private InvisExcludeConfig 且与丂丆丛丛丁丙丄; //Field offset: 0xE38
	private List<丛丏丂丞丐东一丟丁> 七三丛下丟七下丂丛; //Field offset: 0xE40
	private List<丛丏丂丞丐东一丟丁> 七丏专丂丌丕丑丞三; //Field offset: 0xE48
	private Vector3[] 丙丅三专丅不丆万下; //Field offset: 0xE50
	private Quaternion[] 一丗丕丅丘丌不丑丁; //Field offset: 0xE58
	private Quaternion[] 丗七丘丞丒下丌丈丟; //Field offset: 0xE60
	private bool 丈专丂与七丆丁丟三; //Field offset: 0xE68
	private int 七丙上丅丛丏七下丗; //Field offset: 0xE6C
	private float 丟上丁丅丛丌与丈业; //Field offset: 0xE70
	private float 万丟七上万丄丄下丞; //Field offset: 0xE74
	private float 东丆丒丒丞丈丏东丏; //Field offset: 0xE78
	private float 东丒丄丒丕丗丞丛丄; //Field offset: 0xE7C
	private int 世世丈丛丏丕丒世丒; //Field offset: 0xE80
	private float 业丙丆丈丏三丙世且; //Field offset: 0xE84
	public AudioClip mushroomActivationSound; //Field offset: 0xE88
	public AudioClip mushroomShotSound; //Field offset: 0xE90
	private float 丄丙丑丈上丈丘且丁; //Field offset: 0xE98
	private bool 丞丌世丄三三与下三; //Field offset: 0xE9C
	private float 丄丂七丂丟丘丄丌丒; //Field offset: 0xEA0
	internal string 丕丏丈丅丗丁专丛丐; //Field offset: 0xEA8
	internal string 专业丞与不世丈一业; //Field offset: 0xEB0
	private RayAndExplosionsStackItem 一丛丞一不下丑丈下; //Field offset: 0xEB8
	private GadgetAudioComponent 下丆丐世专丁丛丈丝; //Field offset: 0xEC0
	public AudioClip timeWatchSound; //Field offset: 0xEC8
	public AudioClip medkitSound; //Field offset: 0xED0
	public AudioClip reflectorOnSound; //Field offset: 0xED8
	public AudioClip reflectorOffSound; //Field offset: 0xEE0
	public AudioClip resurrectionSound; //Field offset: 0xEE8
	public GameObject reflectorPulseSound; //Field offset: 0xEF0
	public AudioClip dragonWhistleSound; //Field offset: 0xEF8
	public AudioClip disablerActiveSound; //Field offset: 0xF00
	public AudioClip disablerEffectSound; //Field offset: 0xF08
	public AudioClip drumActiveSound; //Field offset: 0xF10
	public AudioClip petBoosterActiveSound; //Field offset: 0xF18
	private bool 且下丙丛一业丆丐三; //Field offset: 0xF20
	private GameObject 上万丅丏丈丒丈丂丙; //Field offset: 0xF28
	private GameObject 丒丛丄不丄丆上下丆; //Field offset: 0xF30
	private GameObject 丙与丆丈世丘丅丏不; //Field offset: 0xF38
	private GameObject 三丂丟不丆七丆一不; //Field offset: 0xF40
	private GameObject 东丅丘丕丏丅业上东; //Field offset: 0xF48
	private GameObject 且世丄一丂丈丈丂不; //Field offset: 0xF50
	private GameObject 丕丌东不丂丙世上丛; //Field offset: 0xF58
	private GameObject 丛三丂且世丛丙丐一; //Field offset: 0xF60
	private GameObject 丂丟丞下上丏丐丘丅; //Field offset: 0xF68
	private GameObject 与东丁丏丈七丄丞丏; //Field offset: 0xF70
	private GameObject 丆世丙七丛世丄不丂; //Field offset: 0xF78
	private GameObject 丕不丕丟业丂万丌丐; //Field offset: 0xF80
	private GameObject 丒丝丝七丟丈且七丗; //Field offset: 0xF88
	internal bool 丌与丞丆下丗丑与丘; //Field offset: 0xF90
	internal bool 丛世不丝丟丑不业业; //Field offset: 0xF91
	internal Vector3 丗丅丕一万东丙万一; //Field offset: 0xF94
	private PlayerMechBody 上丗丛丌一丟丂世且; //Field offset: 0xFA0
	private PlayerMechBody 丛丄丈上万丘丒丕丄; //Field offset: 0xFA8
	private PlayerMechBody 丅上丗业丆丙丈丆丝; //Field offset: 0xFB0
	private PlayerMechBody 一丅东丈世一丆丟丏; //Field offset: 0xFB8
	private PlayerMechBody 丁丒丕与丞丌三丁业; //Field offset: 0xFC0
	private PlayerMechBody 丏一丂丐下丅丗上七; //Field offset: 0xFC8
	[HideInInspector]
	internal PlayerMechBody 丆丝东三且丁丅丆业; //Field offset: 0xFD0
	private 东三专丂与与丂丅丞 丝丐不丛丞丅一丂丁; //Field offset: 0xFD8
	[HideInInspector]
	internal 七丏万丂丝丘丆丝与 丌丗丈且专业七丟不; //Field offset: 0xFE0
	[CompilerGenerated]
	private bool <丕丅丛丁与丙丞业丒>k__BackingField; //Field offset: 0xFE8
	[CompilerGenerated]
	private bool <丒丑丘且世世与业上>k__BackingField; //Field offset: 0xFE9
	internal bool 丅万丐丌丂一专丛丛; //Field offset: 0xFEA
	internal bool 丁丏丆丄丈一七丌丏; //Field offset: 0xFEB
	internal bool 丕丞丞丄下丐丏丟且; //Field offset: 0xFEC
	[CompilerGenerated]
	private bool <丙丛丄丁专万丂丐丈>k__BackingField; //Field offset: 0xFED
	[CompilerGenerated]
	private float <丌业一丒丛与丒三丒>k__BackingField; //Field offset: 0xFF0
	internal Action 丐丄丂专上上丗丁丏; //Field offset: 0xFF8
	internal Action 丞万丘丐丗丈三丟丙; //Field offset: 0x1000
	internal bool 不丙丛东丌世丁万东; //Field offset: 0x1008
	private Coroutine 与上丂不丛丟丂丝丗; //Field offset: 0x1010
	private bool 一不上丐丗丒丛丄一; //Field offset: 0x1018
	internal float 丆万东丙丌丏专上丗; //Field offset: 0x101C
	private GameObject 丒丐一丏丈丁丐丛且; //Field offset: 0x1020
	private bool 专上丅丌丑丏丞下丈; //Field offset: 0x1028
	private long 丏上丒丕丂丏丁下与; //Field offset: 0x1030
	private Coroutine 丗丞丕丞丑业丑丁丄; //Field offset: 0x1038
	[CompilerGenerated]
	private Action<丅丙丈丙丅丝丙专丒> 三丆三下七丗丆丐丘; //Field offset: 0x1040
	[CompilerGenerated]
	private Action<丂与一丂丁丟丘丏丈> 丛丌三丄丑丁丗丘丗; //Field offset: 0x1048
	[CompilerGenerated]
	private Action<丆且下丄三一丆不丅> 丐丁丁丐丒上丂业丕; //Field offset: 0x1050
	private 七丌丌丌丝东万丗丒 下不丒丌丄三丅丕七; //Field offset: 0x1058
	private 七丌丌丌丝东万丗丒 丌丝东下东丒丄丌丂; //Field offset: 0x1060
	private 七丌丌丌丝东万丗丒 丅丝丘丈丅丈丌世丐; //Field offset: 0x1068
	internal bool 业丒专七丙且丅丑丂; //Field offset: 0x1070
	internal bool 东业业与丁丑丟专丟; //Field offset: 0x1071
	private bool 一世丙且丝三丄与一; //Field offset: 0x1072
	internal float 万七丙下丏丄业丆且; //Field offset: 0x1074
	internal float 丄丑一丟万万东丙东; //Field offset: 0x1078
	internal 丒业丒且丐世且上专 丈丈丑丝丕丙丄丞丙; //Field offset: 0x1080
	private float 丟丅上下丟不一丕丛; //Field offset: 0x1088
	private int 丁丑丙丛丙万与丄丞; //Field offset: 0x108C
	private int 专丘丘业不七丟丁且; //Field offset: 0x1090
	internal bool 且业丞丐丈七丙与业; //Field offset: 0x1094
	internal bool 丁丌丈丒业丁丟丐丞; //Field offset: 0x1095
	private float 丘下专丙丕万丆丏丄; //Field offset: 0x1098
	private float 丑丕丟三且丙与丒丑; //Field offset: 0x109C
	private float 不上丌丒专丕业与丒; //Field offset: 0x10A0
	private bool 丞一七丑下丝下七东; //Field offset: 0x10A4
	private float 丁丙丈丘业万丟丘丙; //Field offset: 0x10A8
	internal bool 业丕丅丟业丌丛丏一; //Field offset: 0x10AC
	internal bool 三丕万万不一下且丞; //Field offset: 0x10AD
	internal bool 且丂三业专丘七万丂; //Field offset: 0x10AE
	internal bool 与丆丟丅丘丑丂丑丏; //Field offset: 0x10AF
	private float 世丈丙丂不丌万丝丒; //Field offset: 0x10B0
	private float 业丘丟不丐丗不丌三; //Field offset: 0x10B4
	internal bool 且丆丒丐世丟专丞丑; //Field offset: 0x10B8
	private float 丟丏丝丐丘丐世万丐; //Field offset: 0x10BC
	[SerializeField]
	internal HealthBarByMeshRenderer HealthBarByMeshRendererPlayerBody; //Field offset: 0x10C0
	[SerializeField]
	internal bool IsHasHealthBarByMeshRendererPlayerBody; //Field offset: 0x10C8
	[SerializeField]
	internal HealthBarByMeshRenderer HealthBarByMeshRendererMechBody; //Field offset: 0x10D0
	[SerializeField]
	internal bool IsHasHealthBarByMeshRendererMechBody; //Field offset: 0x10D8
	[SerializeField]
	private Transform SumDamagesIndicationHolder; //Field offset: 0x10E0
	private bool 业丄东丏丞丂丈丛丛; //Field offset: 0x10E8
	private bool 且丏丙丈世丄丅丒上; //Field offset: 0x10E9
	private bool 丆丞丕丄东丄一丁丘; //Field offset: 0x10EA
	private bool 万丝丗丒与七丙专不; //Field offset: 0x10EB
	private bool 丌丘丞下且丙一上丗; //Field offset: 0x10EC
	private bool 丗东丟丌丛上丛丄丟; //Field offset: 0x10ED
	private float 丗丘上丛丆丑丐业与; //Field offset: 0x10F0
	private float 丂下万世丈丅与丞丙; //Field offset: 0x10F4
	private float 丒三丆丛丟丂丕丒丛; //Field offset: 0x10F8
	internal Player_move_c 丗丈东丆丛丁上丄下; //Field offset: 0x1100
	[SerializeField]
	internal Player_move_c healingByPlayer; //Field offset: 0x1108
	private float 专万丂丂世与丛业丌; //Field offset: 0x1110
	public float lastDamageTime; //Field offset: 0x1114
	private float 世七丈下丝业上丄丑; //Field offset: 0x1118
	internal bool 丑丑世一丛专东丄七; //Field offset: 0x111C
	private bool 下三丒与丆与且且丄; //Field offset: 0x111D
	[CompilerGenerated]
	private Action 丁丂与且丌丅丑丞下; //Field offset: 0x1120
	private float 丁丅丌丏下丄一东丆; //Field offset: 0x1128
	private float 丈业丈丌丄丌与丗丂; //Field offset: 0x112C
	private float 专一与丘丛七丄与丑; //Field offset: 0x1130
	private bool 丂丘丂东丁七丂丙丞; //Field offset: 0x1134
	private 不丌丄丙丒丝业丟丝 丗丆丕丄丏三世丘丗; //Field offset: 0x1138
	internal Action 丕业三丛万三丄丆丛; //Field offset: 0x1150
	private CancellationTokenSource 三丈万丆一丟丅丌世; //Field offset: 0x1158
	private Vector3 专丙丛业丘丙三丅丅; //Field offset: 0x1160
	private Quaternion 业丏丌业丐丐丑丂丝; //Field offset: 0x116C
	private List<三丌业丏专七丘三丕> 东丘丂专丘且一丞丛; //Field offset: 0x1180
	internal Vector3 一七上丂且丒丏万万; //Field offset: 0x1188
	private float 与丐丝万丏三丞丞且; //Field offset: 0x1194
	private ProgressBarView 丙下与丒丕丟丗丁三; //Field offset: 0x1198
	private bool 七东业且丝不世丈上; //Field offset: 0x11A0
	[CompilerGenerated]
	private Action 三一东丆丂与丆丈丆; //Field offset: 0x11A8
	private int 丙丞且下丂七丗东不; //Field offset: 0x11B0
	internal Vector3 丞与不丛丅万丛与丐; //Field offset: 0x11B4
	private float 丕丌丄丘业不丗上丏; //Field offset: 0x11C0
	internal float 丒丏丌丒丞丙万丙丞; //Field offset: 0x11C4
	private Ray 丛丈世丑丆丐丑东丁; //Field offset: 0x11C8
	public Coroutine SeriesShootCoroutune; //Field offset: 0x11E0
	internal Dictionary<string, Rocket> 专上丘丁丛丝下丄下; //Field offset: 0x11E8
	private Random 丕世丙丌丂业不丒丈; //Field offset: 0x11F0
	[SerializeField]
	private float distanceToChangeRayRayDirection; //Field offset: 0x11F8
	internal Dictionary<string, int> 与上丐不丐且万丝与; //Field offset: 0x1200
	internal bool 丘上丒一丆不丕业不; //Field offset: 0x1208
	internal List<string> 丙丏丂丟丝丈丈丆丗; //Field offset: 0x1210
	private bool 东丄丛世丄专丟三丆; //Field offset: 0x1218
	private bool 业丁丏丒丞丗上丂丘; //Field offset: 0x1219
	private bool 丑三世丕东丐丂一下; //Field offset: 0x121A
	private int 丏且上丐丈丈世世万; //Field offset: 0x121C
	private float 丅丙丒丘丌丙不业丅; //Field offset: 0x1220
	private float 丕下丞丙丘丞一丆丂; //Field offset: 0x1224
	private bool 东业下丘七万下丑丛; //Field offset: 0x1228
	internal readonly string 丂上万丗丝一七丒上; //Field offset: 0x1230
	internal readonly string 一丐丕丝丅万专不丄; //Field offset: 0x1238
	internal readonly string 丟丗丆东丁丙丈丏丘; //Field offset: 0x1240
	private GameObject 七丑丙专万丐丐专且; //Field offset: 0x1248
	private GameObject 丗上丄世丟下丏且不; //Field offset: 0x1250
	private GameObject 上与丝不丌一丒丑丗; //Field offset: 0x1258
	internal Dictionary<string, GameObject> 不下丅一丞且丞世丅; //Field offset: 0x1260
	private List<东且世上业不下丑丕> 东丂业丝丑丐专东业; //Field offset: 0x1268
	private bool 上万世丄丈万不且丕; //Field offset: 0x1270
	private float 丙丑丝七丅业丂丏丂; //Field offset: 0x1274
	internal bool 丂丒丐丟丁与丏丕万; //Field offset: 0x1278
	internal float 业世且丘丌业万丑丈; //Field offset: 0x127C
	private float 七世丌万丅丈丐丒丌; //Field offset: 0x1280
	private float 一丕且万丙专丁丑丅; //Field offset: 0x1284
	private Coroutine 丈七丙七丗业丞丝且; //Field offset: 0x1288
	private bool 丄丗世丅丕丁丘丙丁; //Field offset: 0x1290
	private CancellationTokenSource 丞丄丟丗丌世三丅丞; //Field offset: 0x1298
	private bool 丕丅下丕丗丗丁不三; //Field offset: 0x12A0
	private Coroutine 七丒东丌世丈业万丙; //Field offset: 0x12A8
	public bool isWantedInExtraction; //Field offset: 0x12B0
	private float 不专三丝丝三丌丂丙; //Field offset: 0x12B4
	private int 丈且丞丝丅丁丏七丐; //Field offset: 0x12B8
	private int 世丈丙丐万丟丝丑丗; //Field offset: 0x12BC
	private 丄丗且丘丞东三上丝 丟丆业丟丅丗万丏丝; //Field offset: 0x12C0
	private 丄丗且丘丞东三上丝 业与丑业且丛丒业丌; //Field offset: 0x12C8
	private float 丗三三丟且东不丈丈; //Field offset: 0x12D0
	private bool 丙丙丏三且三丟专三; //Field offset: 0x12D4
	private bool 丕丁丅丗丘丝万丙丒; //Field offset: 0x12D5
	private float 丐丒丅东丗丟丕与丈; //Field offset: 0x12D8
	private bool 丙不东丙丝丂丞丘丂; //Field offset: 0x12DC
	private double 且世丈不丏丅丂不三; //Field offset: 0x12E0
	private 丟丈丑丏丄丄业丂丞 与丕与东丑上上下丒; //Field offset: 0x12E8
	private GameObject 丝丈业东丑三七与上; //Field offset: 0x12F0
	private string 且丗丘业上丏东丗丄; //Field offset: 0x12F8
	private 丂三世丄专丝三丅丞 与七丕丂业世丙上丁; //Field offset: 0x1300
	private Coroutine 万下丗丝丟世一世丆; //Field offset: 0x1308
	private bool 丈丒七丐丘丒丛世丛; //Field offset: 0x1310
	private float 下丄丗丅丌丐丌业丐; //Field offset: 0x1314
	private float 世丘一万丒丞丗且丛; //Field offset: 0x1318
	private float 丒丕丏丕七丅七丙丄; //Field offset: 0x131C
	private Coroutine 与丌丏丛丞三丐丏一; //Field offset: 0x1320
	private bool 不丘丝与丏丒丟丙专; //Field offset: 0x1328
	private float 丘专丅一丘业丅不丐; //Field offset: 0x132C
	private List<三一丛丁专与丙丏丌> 上丛世丆丘上丙丙丆; //Field offset: 0x1330
	[SerializeField]
	internal Transform cameraRotationBroadcast; //Field offset: 0x1338
	private RaycastHit 丂丘丆丁丆丁丅与七; //Field offset: 0x1340
	private bool 专丝丟丆丏丛东丏丌; //Field offset: 0x136C
	private bool 专且七丄下丟丗丏丘; //Field offset: 0x136D
	private Coroutine 上丂丝丅丄且万丐不; //Field offset: 0x1370
	private bool 丟丐丅丏丗丞丏丐丝; //Field offset: 0x1378
	private HashSet<丙丁丒丆万丕丝丕丞> 丙丅丑上三专丐丕世; //Field offset: 0x1380
	private float 下七丐丞丆世丟万上; //Field offset: 0x1388
	internal bool 丛万丑丕下万与丂丙; //Field offset: 0x138C
	internal bool 一专丌七丒丝三丅万; //Field offset: 0x138D
	private Coroutine 不七丆一丈丄丆丝不; //Field offset: 0x1390
	private Coroutine 丕丐丄东丘一丞一丆; //Field offset: 0x1398
	private Coroutine 且丒丞丆七丌一丂丌; //Field offset: 0x13A0
	private Coroutine 专万丒丈丌专下不丏; //Field offset: 0x13A8
	internal bool 丈丘且丐且丈丆丆丟; //Field offset: 0x13B0
	internal bool 丟丕下上丅万丅东丁; //Field offset: 0x13B1
	internal float 七丟丛东丝丒丛七专; //Field offset: 0x13B4
	internal float 丈丆丌丗丙东一专丞; //Field offset: 0x13B8
	internal float 专丅丆且与丁丗丅丟; //Field offset: 0x13BC
	private Coroutine 丗丒世专丗下万丗七; //Field offset: 0x13C0
	private bool 丛且下丅丛丂丑丌丒; //Field offset: 0x13C8
	private bool 丆丙丐世世与丞丐丏; //Field offset: 0x13C9
	private float 万丈丌丂丌丗丝专业; //Field offset: 0x13CC
	private List<丙丁丒丆万丕丝丕丞> 丑一丏专东与丘丒丛; //Field offset: 0x13D0
	internal bool 丅丏丐专东丙不上且; //Field offset: 0x13D8
	private Coroutine 丈丂丁丆丂丌丘与丟; //Field offset: 0x13E0
	internal float 业世七世丙丕丗七丝; //Field offset: 0x13E8
	private int 丑丝丝万丕专专丟丌; //Field offset: 0x13EC
	private int 一一丘万丕丄丞丒业; //Field offset: 0x13F0
	private Coroutine 下一丟且丑丑三丂丏; //Field offset: 0x13F8
	private bool 丂下不业丞丁与丕丈; //Field offset: 0x1400
	private string 丁丁丂丏丆七丒三丛; //Field offset: 0x1408
	private Coroutine 丌丂且丛丆丗丕丛东; //Field offset: 0x1410
	private FreezerRay[] 丅三丕丐万丞丈与三; //Field offset: 0x1418
	private WeaponSounds 丄不丝丞万丟世不丛; //Field offset: 0x1420
	private float 东下丗丐一丝与丙万; //Field offset: 0x1428
	public SupportAimController aimController; //Field offset: 0x1430
	private float 丂丛丟且三丌丐丒丐; //Field offset: 0x1438
	private float 丝丏专丟一不丞丑不; //Field offset: 0x143C
	private float 丝不丒丅万丞丁丞丝; //Field offset: 0x1440
	private bool 一一丘丙丛一丟与丛; //Field offset: 0x1444
	private bool 下丏丑丙专七丂丘丈; //Field offset: 0x1445
	private 丝丛丘丑七丁丑丛三 丞丟上丒丄万丏且业; //Field offset: 0x1448
	private float 丘丞丙丑丌东丕丟万; //Field offset: 0x1450
	private bool 丁世丂丟丆一丝且三; //Field offset: 0x1454
	private bool 丛与丂丝丟丒丆三丑; //Field offset: 0x1455
	private bool 丈七东七丘丆丅丏三; //Field offset: 0x1456
	private 一丂丛丂丙三丆丏丘 丏万丝丛丒一一丄丝; //Field offset: 0x1458
	private 业丘一丏下丏业丞丘 七丟丝一丏丛丈丘丒; //Field offset: 0x1460
	private float 与不丁丙丏东丒丟丗; //Field offset: 0x1468
	private bool 与丘且丌丂世丏万丗; //Field offset: 0x146C
	public Player_move_c currentTargetMoveC; //Field offset: 0x1470
	[CompilerGenerated]
	private 丙丁丒丆万丕丝丕丞 <丘丌七丈东丒丌丗业>k__BackingField; //Field offset: 0x1478
	private Coroutine 业丛东丄丁七丂丘与; //Field offset: 0x1480

	internal event Action 丁丂与且丌丅丑丞下
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal event EventHandler<EventArgs> 丄丆三丞丘丈万东丄
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action<丐丑丆丕丗丆一一丐> 丈丁丅丘丒丛七丁丄
	{
		[CompilerGenerated]
		 add { } //Length: 264
		[CompilerGenerated]
		 remove { } //Length: 264
	}

	internal static event Action<int> 丈丕丈丌世丄且世丙
	{
		[CompilerGenerated]
		 add { } //Length: 264
		[CompilerGenerated]
		 remove { } //Length: 264
	}

	internal event Action 三一东丆丂与丆丈丆
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	public event Action<丅丙丈丙丅丝丙专丒> 三丆三下七丗丆丐丘
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal event Action<bool> 上丞丒上丏七丕丏丏
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action 不丏丗丆丁丒丒丁丛
	{
		[CompilerGenerated]
		 add { } //Length: 245
		[CompilerGenerated]
		 remove { } //Length: 245
	}

	internal static event Action 不丘丞三万丁丆丅丝
	{
		[CompilerGenerated]
		 add { } //Length: 245
		[CompilerGenerated]
		 remove { } //Length: 245
	}

	public event Action<丆且下丄三一丆不丅> 丐丁丁丐丒上丂业丕
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal event Action<string> 丒丞不丅丟三与丈丅
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action<PetInfo> 专丑丂丅丛丛丐丁丘
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static event Action 且丗专丄丒世丂一业
	{
		[CompilerGenerated]
		 add { } //Length: 245
		[CompilerGenerated]
		 remove { } //Length: 245
	}

	internal static event Action<float> 丕丒丐丕丞丁三丐丗
	{
		[CompilerGenerated]
		 add { } //Length: 264
		[CompilerGenerated]
		 remove { } //Length: 264
	}

	internal event 丏丑不丙东丙专丆丌 世丞丁丌丞不不下专
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal static event Action<Player_move_c> 丘上上丗且丅丞丑与
	{
		[CompilerGenerated]
		 add { } //Length: 264
		[CompilerGenerated]
		 remove { } //Length: 264
	}

	internal static event Action 丙与世丘上丈七不丆
	{
		[CompilerGenerated]
		 add { } //Length: 245
		[CompilerGenerated]
		 remove { } //Length: 245
	}

	internal static event Action<bool> 丛丁丂与丆世上丒一
	{
		[CompilerGenerated]
		 add { } //Length: 264
		[CompilerGenerated]
		 remove { } //Length: 264
	}

	public event Action<丂与一丂丁丟丘丏丈> 丛丌三丄丑丁丗丘丗
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action<Player_move_c> 东丕业丕丘丘丘与丐
	{
		[CompilerGenerated]
		 add { } //Length: 264
		[CompilerGenerated]
		 remove { } //Length: 264
	}

	internal int 一一丕且丒丁丟与丐
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public SkinnedMeshRenderer 一丂业丟丏丞丁东一
	{
		 get { } //Length: 30
	}

	internal float 一丈丟业丕丈丘业丕
	{
		 get { } //Length: 32
		 set { } //Length: 33
	}

	public GameObject 一丌丁丑万丘业丄与
	{
		 get { } //Length: 30
	}

	public SynhRotationWithGameObject 一丑丄东东丌世世且
	{
		 get { } //Length: 30
	}

	internal static int 一丒丅丙专丗一丟不
	{
		 get { } //Length: 186
	}

	internal bool 一丕丄丁丁专下一丄
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	internal float 一丕丅万丒丅丆丞丑
	{
		 get { } //Length: 9
	}

	private bool 一丕丟丂丟丄丅丗一
	{
		 get { } //Length: 18
	}

	internal 丄丗且丘丞东三上丝 丁与丘丁丄丆且且不
	{
		 get { } //Length: 134
	}

	internal bool 丁丑丑下丂丅丈与丛
	{
		 get { } //Length: 8
	}

	internal WeaponSounds 丁专丐丒丌丘三与专
	{
		 get { } //Length: 134
	}

	private Material 丁丗丘丏丒丙业丈上
	{
		 get { } //Length: 181
	}

	internal float 丁丘丅丝丟万丌丗丆
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public Transform 丁丝丞业不丅七万专
	{
		 get { } //Length: 8
	}

	public Animation 丂丁一业丂丆东业万
	{
		 get { } //Length: 30
	}

	public bool 丂七丝丛丙且丙丕丅
	{
		 get { } //Length: 104
	}

	public bool 丂上且不丟丟下上世
	{
		 get { } //Length: 3
	}

	internal bool 丂与丘丞丄世与丈丝
	{
		 get { } //Length: 22
	}

	internal 丂丐丛东且一丗丑丗 丂丐丛东且一丗丑丗
	{
		 get { } //Length: 8
	}

	internal bool 丂丘丞丅丆丑七与丗
	{
		 get { } //Length: 8
	}

	internal WeaponManager 丂丙业且丏丝上丈丕
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	internal bool 七万七丛丅世丐丁下
	{
		 get { } //Length: 187
	}

	public Vector3 七丈丌丅下丗丗东丁
	{
		 get { } //Length: 62
	}

	internal float 七丈丙丌丟丑丞丕业
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	internal GameObject 七不世丌一七不丛丁
	{
		 get { } //Length: 360
	}

	internal int 七丗丌万丆丟丛丟专
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	internal float 七业三丟且丆丄丘东
	{
		 get { } //Length: 32
		private set { } //Length: 265
	}

	internal 东丟一丝丝三丛万丈 七业东专丑丆不上丗
	{
		 get { } //Length: 8
	}

	internal static bool 丄丄丒东一专丟丐一
	{
		[CompilerGenerated]
		 get { } //Length: 82
		[CompilerGenerated]
		 set { } //Length: 87
	}

	internal bool 丄丏丅专丞丙世一上
	{
		 get { } //Length: 8
		 set { } //Length: 178
	}

	public bool 丄丐丈丛一不丛丄丛
	{
		 get { } //Length: 148
	}

	internal bool 丄丑七丂丒专下丛万
	{
		 get { } //Length: 568
	}

	internal bool 丄专一丙丆一业上东
	{
		 get { } //Length: 8
	}

	internal Pauser 丄且丟丗上万丒且下
	{
		 get { } //Length: 8
	}

	internal Transform 丄丕丈丂丅丟丄丈七
	{
		 get { } //Length: 8
	}

	public float 丄丘丛丝下不丒丕丐
	{
		 get { } //Length: 216
	}

	public Vector3 丄东丒丑丛丌丆丘世
	{
		 get { } //Length: 1996
	}

	internal GameObject 丅丁丕上三一丞丁丅
	{
		 get { } //Length: 360
	}

	internal bool 丅上丁丄丗万丅丏丒
	{
		 get { } //Length: 105
		 set { } //Length: 124
	}

	internal 丅上丈三丆专丒丆丄 丅上丈三丆专丒丆丄
	{
		 get { } //Length: 106
	}

	private bool 丅丙东丛丑丄丘丑上
	{
		 get { } //Length: 891
	}

	private int 丅业丘丁丁且三且万
	{
		 get { } //Length: 1094
	}

	internal bool 丆一世丌下丙业丕下
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 丆丂丂三丗下丂丏下
	{
		 get { } //Length: 623
	}

	internal bool 丆丙七世专七丏与丟
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool 丆丝世丟下下万东不
	{
		 get { } //Length: 90
		 set { } //Length: 147
	}

	internal GameObject 万丁丝万上丟一丟丅
	{
		 get { } //Length: 321
	}

	internal Animation 万丐与丁丘丐丞丗下
	{
		 get { } //Length: 134
	}

	private bool 万丑世七丆丟丂三丄
	{
		 get { } //Length: 241
	}

	internal float 万丒丗丝丗专七三丕
	{
		 get { } //Length: 9
	}

	internal float 万且专专业上三与丞
	{
		 get { } //Length: 9
	}

	internal float[] 丈丁丏七丈丂不不丑
	{
		 get { } //Length: 8
	}

	internal PlayerMechBody 丈丂丁丒丕丘丕丐丏
	{
		 get { } //Length: 329
	}

	internal bool 丈丂业万丑世丛七丏
	{
		 get { } //Length: 8
	}

	internal PetEngine 丈万丆丘丂丑丕丘丒
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GameObject 丈三且丂丌丘丂下丑
	{
		 get { } //Length: 30
	}

	internal bool 丈丌一且三业丏丘丛
	{
		 get { } //Length: 8
	}

	internal bool 丈丑丈丝丐丆一丄丌
	{
		 get { } //Length: 8
	}

	internal bool 丈丙专世丄丆下与三
	{
		 get { } //Length: 8
	}

	public float 丈丛上专七丒丝七三
	{
		 get { } //Length: 108
	}

	internal string 三丄丏丏丆一丝世上
	{
		 get { } //Length: 8
	}

	internal GameObject 三丈专且且不丟丝丐
	{
		 get { } //Length: 357
	}

	internal GameObject 三三丄专万且丞丁世
	{
		 get { } //Length: 357
	}

	internal bool 三丐丆世世专东丞丁
	{
		 get { } //Length: 89
	}

	internal int 三丛丘上丑丅东丗万
	{
		 get { } //Length: 7
	}

	internal bool 三东与丅丝与丈丘七
	{
		 get { } //Length: 8
		 set { } //Length: 217
	}

	internal bool 三丞东不丑丏世丘下
	{
		 get { } //Length: 8
		 set { } //Length: 13
	}

	public Transform 上丅不丆不丌丏丘丏
	{
		 get { } //Length: 8
	}

	internal WeaponContainer 上万丒丑丆上丆且丘
	{
		 get { } //Length: 8
	}

	internal Coroutine 上丏丈东丘东丁丌丘
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	internal bool 上丒丘丗丏世丆丑七
	{
		 get { } //Length: 113
	}

	internal bool 上丛丙下丆一专三丝
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool 上丝万世一丅丈丏丂
	{
		 get { } //Length: 221
	}

	internal bool 上丟丂且上业丑万且
	{
		 get { } //Length: 163
	}

	public 丗丄丈丝一丑丛丘与 上丟丞世丆东丁丄丝
	{
		 get { } //Length: 25
	}

	internal GameObject 下七丂且丂丞丅七丏
	{
		 get { } //Length: 360
	}

	internal float[] 下丅丒丂丂丅东丟丄
	{
		 get { } //Length: 8
	}

	internal GameObject 下丌且下丒一业一与
	{
		 get { } //Length: 357
	}

	public float 下丌丙丘丆三丝世丝
	{
		 get { } //Length: 46
	}

	internal bool 下不丘丘丝丂丁丘丙
	{
		 get { } //Length: 19
	}

	internal GameObject 下丑丂且丂下丞与丏
	{
		 get { } //Length: 8
	}

	public Transform 下专丟丙一丌上丞丁
	{
		 get { } //Length: 30
	}

	public GameObject 下丗丌丂丌丂丁丘丕
	{
		 get { } //Length: 30
	}

	internal int 丌丅丌丆丛丂下七世
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal GraffitiManager 丌丆丏丁丄丘世业七
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal int 丌不丅丒丅三不丅丐
	{
		 get { } //Length: 7
		 set { } //Length: 184
	}

	public GameObject 丌且丝丆丌上丘丗丑
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public float 丌业丁与丗三丛丐丂
	{
		 get { } //Length: 904
	}

	internal bool 不丄丁丟丄下丙丏丟
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	internal GameObject 不丈丄丄不丛丕七丗
	{
		 get { } //Length: 360
	}

	public Vector3 不丈丐下且丆丅丝丙
	{
		 get { } //Length: 179
	}

	public RoyaleAvatar 不丙丝下丆东丏丏丁
	{
		 get { } //Length: 8
	}

	internal bool 不丛丄上丅丏万丈丆
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 不丝不与丝七与丘丅
	{
		 get { } //Length: 32
		 set { } //Length: 377
	}

	internal PlayerMechBody 与七一丗不丘与不丝
	{
		 get { } //Length: 257
	}

	internal GameObject 与丄东下丕丌世丕且
	{
		 get { } //Length: 357
	}

	internal float 与丌丞不专一丘专与
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal Coroutine 与丏丙丂丌下丕且丗
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public Transform 与且七丒上下丂丁七
	{
		 get { } //Length: 8
	}

	internal 丄丗且丘丞东三上丝 与丕丗丄丗丝业丗万
	{
		 get { } //Length: 206
	}

	private float 与世七丛与丛丈丄丒
	{
		 get { } //Length: 64
	}

	internal PlayerMechBody 与丙三世丕不丕丑七
	{
		 get { } //Length: 254
	}

	internal WeaponSounds 与丝一丈且与世丅丟
	{
		[Obsolete("myCurrentWeaponSounds can return not right result. Use GetMyCurrentWeapon() instead.")]
		 get { } //Length: 261
		 set { } //Length: 382
	}

	private short 与丝丅丏专丝与丆万
	{
		 get { } //Length: 6
	}

	internal BearMechBody 丏丂与丞丛丐东丛丝
	{
		 get { } //Length: 554
	}

	private float 丏丂丐丆丁三丂业丒
	{
		 get { } //Length: 372
	}

	internal bool 丏七丅丆丈专丟丄丅
	{
		 get { } //Length: 185
	}

	private GameObject 丏不丄不丆且丁丑丂
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	public Collider 丏不丙丆丞丕丞丏世
	{
		 get { } //Length: 8
	}

	internal bool 丏与丛丙丅丒且丘丗
	{
		 get { } //Length: 129
	}

	internal bool 丏丑丝三且世丑与丌
	{
		 get { } //Length: 165
	}

	public bool 丏专丈不丏不世业丙
	{
		 get { } //Length: 165
	}

	public Transform 丏丗东丆丑丆丐丟丂
	{
		 get { } //Length: 8
	}

	public int 丏业丛丂丟丗东丆东
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal int 丏丛丌丆丛丟丗丅丌
	{
		 get { } //Length: 14
		 set { } //Length: 72
	}

	private bool 丏丝丆七丟丁丌东不
	{
		 get { } //Length: 558
		 set { } //Length: 7
	}

	internal static int 丐一不丑下与丗一丁
	{
		 get { } //Length: 522
	}

	internal bool 丐七丏丏下丝丛丐丗
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	private Material 丐七丞不一世丈丞一
	{
		 get { } //Length: 181
	}

	internal int 丐丆世专不世下且丘
	{
		 get { } //Length: 90
	}

	internal Transform 丐万一且丒专丐丅与
	{
		 get { } //Length: 8
	}

	internal int 丐三丈丝丒与丅与下
	{
		 get { } //Length: 7
		 set { } //Length: 184
	}

	internal GameObject 丐丌不一丌且丁丛丝
	{
		 get { } //Length: 321
	}

	internal float 丐丒七下与三丙丟专
	{
		 get { } //Length: 9
		 set { } //Length: 9
	}

	internal BattleRoyalZoneChecker 丐且专不丏且丙三业
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal float 丑丈世丁丄世业丏丗
	{
		 get { } //Length: 9
		 set { } //Length: 184
	}

	internal GameObject 丑与世万万与丗丂与
	{
		 get { } //Length: 360
	}

	internal int 丑与丙丅丐丐且丆丛
	{
		 get { } //Length: 14
		 set { } //Length: 15
	}

	internal bool 丑与丙世下丛万丐丄
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	internal PlayerMechBody 丒丂丕丂下丈丂东丞
	{
		 get { } //Length: 257
	}

	internal Transform 丒丅丂丕丏业丙专丑
	{
		 get { } //Length: 54
	}

	public Transform 丒丅万丁七三专丕丑
	{
		 get { } //Length: 30
	}

	internal static bool 丒上丛丕丛业东业东
	{
		 get { } //Length: 357
	}

	internal BaseCamera 丒丗不丙下丆丐三丕
	{
		 get { } //Length: 45
	}

	internal int 丒业下下世丙丌上丑
	{
		 get { } //Length: 7
		 set { } //Length: 1697
	}

	private GameObject 专丂丝专上丟七七与
	{
		 get { } //Length: 208
	}

	internal 业丘一丏下丏业丞丘 专丆专丕丛丏丈丅业
	{
		 get { } //Length: 8
		private set { } //Length: 156
	}

	public Collider 专丈丑丗世专万丄丘
	{
		 get { } //Length: 8
	}

	internal AudioSource 专且丂万三上丏丁下
	{
		 get { } //Length: 8
	}

	internal bool 丗丂丑丆丅丏丈丘专
	{
		 get { } //Length: 141
	}

	internal GameObject 丗丆丞丞丕丞丒丁一
	{
		 get { } //Length: 318
	}

	internal bool 丗丌丝丝丟丟专丒丐
	{
		 get { } //Length: 253
	}

	private AudioSource 丗丏丁与丆丄一万与
	{
		 get { } //Length: 305
	}

	private bool 丗丏丐丙专丟丄与丈
	{
		 get { } //Length: 492
	}

	internal bool 丗丑丘丝丐丗丁丒业
	{
		 get { } //Length: 253
	}

	private bool 丗丙七与下丒丗七不
	{
		 get { } //Length: 265
	}

	internal GameObject 丗丞丕丗东丌一不丗
	{
		 get { } //Length: 360
	}

	internal Animation 且丈丏丈与丞丛丑丁
	{
		 get { } //Length: 173
	}

	internal static float 且上丏丛不丑丙丁一
	{
		 get { } //Length: 366
	}

	internal bool 且不三丐下丟丐七专
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丕丁且丁世万丈下东
	{
		 get { } //Length: 8
		 set { } //Length: 218
	}

	internal GameObject 丕丂丟与与东不专与
	{
		 get { } //Length: 342
	}

	public AudioClip 丕万丆业丁丁丑丕丝
	{
		 get { } //Length: 30
	}

	internal 丙丁丒丆万丕丝丕丞 丕丌丑丞丛三七丁业
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private bool 丕丒丂与丂与专丐丁
	{
		 get { } //Length: 1061
	}

	internal bool 丕且业丁丘丘丄丒丑
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	internal int 丕业丟丌不丝三丟丈
	{
		 get { } //Length: 14
	}

	public SkinnedMeshRenderer 丕东丌东丌万七万丌
	{
		 get { } //Length: 30
	}

	internal 不丌丄丙丒丝业丟丝 丕丝丂丄丑丅不世丈
	{
		 get { } //Length: 27
	}

	internal static float 丕丞不丕丅上且丄东
	{
		 get { } //Length: 388
	}

	public float 世一丑丈万七且丛万
	{
		 get { } //Length: 108
	}

	internal PortalForPlayerController 世丅丒上丏不丟丅丑
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	public bool 世丒丛丐上丙丌七一
	{
		 get { } //Length: 8
		 set { } //Length: 766
	}

	public float 世世丘丞一丂丙丒上
	{
		 get { } //Length: 216
	}

	public bool 世丘丄丆丒世世世且
	{
		 get { } //Length: 148
	}

	internal GameObject 世丞三丂一丑丕丄丟
	{
		 get { } //Length: 345
	}

	private GameObject 丘一丅丏丙丘不不万
	{
		 get { } //Length: 122
	}

	private GadgetAudioComponent 丘一万丅丁丛丐丏专
	{
		 get { } //Length: 390
	}

	internal List<ParticleSystem> 丘三丏业丂与丂不不
	{
		 get { } //Length: 160
	}

	internal int 丘业丐丆不丝丅业丌
	{
		 get { } //Length: 41
	}

	internal GliderSettings 丘丝丏丆丘丟丝丂丄
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal float 丙七丕丈丑七丙上丐
	{
		 get { } //Length: 9
	}

	internal TimedVisualEffect 丙丒丗万世丛一与一
	{
		 get { } //Length: 8
		 set { } //Length: 19
	}

	private AudioSource 丙丛丆丑七三丆万丒
	{
		 get { } //Length: 191
	}

	internal static bool 丙东不世东丟丅丆丞
	{
		[CompilerGenerated]
		 get { } //Length: 82
		[CompilerGenerated]
		 set { } //Length: 87
	}

	public Animation 业丂丕丄东丗且丙下
	{
		 get { } //Length: 30
	}

	private bool 业丄三丙丝上丂丛丁
	{
		 get { } //Length: 150
	}

	public Collider 业丅且丄万专丂丛丝
	{
		 get { } //Length: 8
	}

	internal static bool 业丑丅丈丏丟丆丝万
	{
		 get { } //Length: 82
		 set { } //Length: 437
	}

	private float 业世丁七万丏丈丅东
	{
		 get { } //Length: 84
	}

	public float 业业一三与丝业丈下
	{
		 get { } //Length: 9
	}

	internal PlayerMechBody 丛丁丝丅三丐世丄丈
	{
		 get { } //Length: 257
	}

	public Vector3 丛丅丆一与丗丛丕三
	{
		 get { } //Length: 62
	}

	private Material 丛上丗东东丌丝丑七
	{
		 get { } //Length: 315
		 set { } //Length: 287
	}

	internal float 丛不丄丅下上丙丐丄
	{
		 get { } //Length: 174
	}

	internal float 丛不不与不七丑业丟
	{
		 get { } //Length: 27
	}

	internal bool 丛且丒七丆丑丏丌一
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal GameObject 丛丕世上世丐丞丒丆
	{
		 get { } //Length: 360
	}

	internal GameObject 东丆上丒不丕丟丛三
	{
		 get { } //Length: 357
	}

	internal PlayerMechBody 东丌三丑且丛丛丌丛
	{
		 get { } //Length: 254
	}

	internal bool 东丑丈丟丟丝丑丝丄
	{
		 get { } //Length: 8
	}

	internal int 东丕丁三丌丗丌丁丒
	{
		 get { } //Length: 14
		 set { } //Length: 72
	}

	internal bool 东世丁不丈一丂丐东
	{
		 get { } //Length: 125
		 set { } //Length: 89
	}

	internal GameObject 丝不一丄丕丒丝东丐
	{
		 get { } //Length: 321
	}

	internal float 丝且与上丆一丆不一
	{
		 get { } //Length: 241
	}

	internal static int 丝丕三丑丝丂丕下丟
	{
		 get { } //Length: 102
	}

	internal bool 丞丂丙下专三丕丞丅
	{
		 get { } //Length: 500
	}

	internal GameObject 丞万且三丌丆且丁丒
	{
		 get { } //Length: 537
	}

	internal 丞丈东与丌丏万万世 丞丈东与丌丏万万世
	{
		 get { } //Length: 106
	}

	internal 丞丛丂丅万三丐丄七 丞丛丂丅万三丐丄七
	{
		 get { } //Length: 106
	}

	private bool 丞丛业丙不丙丑丟丗
	{
		 get { } //Length: 395
	}

	internal bool 丞东丈与丌丘丑丏丘
	{
		 get { } //Length: 102
	}

	internal static float 丞丝丆且丄上丗丅东
	{
		 get { } //Length: 366
	}

	internal bool 丟一且丗三丈丟丒七
	{
		 get { } //Length: 8
		 set { } //Length: 780
	}

	internal ImpactReceiver 丟上丏专且丏丐丘丏
	{
		 get { } //Length: 194
	}

	internal GameObject 丟丘世丅丈丙万专且
	{
		 get { } //Length: 357
	}

	public Vector3 丟丝一丏一丌与丆丄
	{
		 get { } //Length: 62
	}

	internal bool 丟丟丘丘专三丘一丁
	{
		 get { } //Length: 420
	}

	private static Player_move_c() { }

	internal Player_move_c() { }

	public void ActivateRedLightExplosion() { }

	public void ActivateWeaponReloadExplosion(string 不丙一丁丞不丟丗与) { }

	[CompilerGenerated]
	public void add_OnDamagedByMe(Action<丅丙丈丙丅丝丙专丒> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnHealedByMe(Action<丆且下丄三一丆不丅> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void add_OnHidedFromView(Action<丂与一丂丁丟丘丏丈> 丁丗世下七丒丑丏丒) { }

	private void Awake() { }

	public void BoostKiller() { }

	public void CharGiveWeapon(int 不丟丏丑丆丄丝丛丑) { }

	public void CheckDamageBoostForHeadshotKillStatic() { }

	public bool CheckPassengerInCar() { }

	public void ExtractionGiveWeapon(int 不丟丏丑丆丄丝丛丑) { }

	private void FixedUpdate() { }

	public void GadgetHandsEffectStartFire(float 东丄三丑丁丁丌丏丙) { }

	public Collider get_aimCollider() { }

	public Vector3 get_bazookaPointShoot() { }

	public Transform get_bearHeadColliderPivot() { }

	public Collider get_bodyAimCollider() { }

	public Vector3 get_BotTargetAimCenter() { }

	public float get_BotTargetCurrentSpeed() { }

	public bool get_BotTargetIsDead() { }

	public 丗丄丈丝一丑丛丘与 get_BotTargetMeaning() { }

	[CompilerGenerated]
	public int get_BotTargetPriority() { }

	public Transform get_BotTargetTransform() { }

	public Vector3 get_BotTargetVelocity() { }

	public float get_charDmgCoef() { }

	public float get_charHeadshotCoef() { }

	public RoyaleAvatar get_CurrentRoyaleAvatar() { }

	public Vector3 get_currentTargetVelocity() { }

	public float get_DamageIndicationHeightOffset() { }

	public float get_getCurrentMultiplicatorDamageCoeff() { }

	public float get_getCurrentMultiplicatorHpCoeff() { }

	public Collider get_headAimCollider() { }

	public bool get_isAimedByPlayer() { }

	public bool get_IsAiming() { }

	public bool get_isCurrentWeaponCharMain() { }

	public bool get_isCurrentWeaponCharSecond() { }

	public bool get_isTargetDead() { }

	public AudioClip get_mechBearActivSound() { }

	public GameObject get_mechBearBody() { }

	public Animation get_mechBearBodyAnimation() { }

	public SkinnedMeshRenderer get_mechBearBodyRenderer() { }

	public SkinnedMeshRenderer get_mechBearHandRenderer() { }

	public GameObject get_mechBearHands() { }

	public SynhRotationWithGameObject get_mechBearSyncRot() { }

	public Transform get_MechHeadTransform() { }

	public float get_myScoreMultiplicatorProgress() { }

	public Transform get_myTransform() { }

	public Vector3 get_MyTransformPosition() { }

	public Transform get_SumDamagesIndicatorPlaceHolder() { }

	public Transform get_targetTransform() { }

	[CompilerGenerated]
	public GameObject get_TeammateShieldEffect() { }

	public Animation get_wingsBearAnimation() { }

	public GameObject get_wingsPointBear() { }

	public float GetAutoFireDistance() { }

	public int GetNumShootInDouble() { }

	public int GetNumShootInDoubleWithoutChange() { }

	[IteratorStateMachine(typeof(下不丑丂上三丏一上))]
	public IEnumerable GrenadeStartFire(float 东丄三丑丁丁丌丏丙) { }

	public void HideScoresAndKillStreak() { }

	public bool IsTargetBehindThickWall(Transform 世丐不世不东万丘丈, float 七上不丒丝丒丙不专) { }

	public void MakeInvisibleForSeconds(float 丕丙下丕丈世丒丒丑) { }

	public void MakeInvisibleForSecondsLocal(float 丕丙下丕丈世丒丒丑) { }

	public void MakeInvisibleForSecondsRPC(float 丕丙下丕丈世丒丒丑) { }

	public void MaxBackpackAmmo() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	internal void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void RegisterTargetForBot() { }

	[CompilerGenerated]
	public void remove_OnDamagedByMe(Action<丅丙丈丙丅丝丙专丒> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnHealedByMe(Action<丆且下丄三一丆不丅> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	public void remove_OnHidedFromView(Action<丂与一丂丁丟丘丏丈> 丁丗世下七丒丑丏丒) { }

	public void SendChat(string 丄七丏丝万万丈三且, bool 且与丗丐丕丐丞与丘, string 丂业东业丘丅丂丝东) { }

	public void SendPortalOnline(int 下丒丄丟丑与丅丆丗, Vector3 丘丘丒下且七下丄丁, Quaternion 万世丅东业且丅下丅, int 丆丞丐丁世丆丈一丈, bool 丛丗三世三丗不世丙 = false) { }

	public void SendWantedExtraction(bool 丌丞丗丟丌丂与世丏, PhotonTargets 丕丙下丕丈世丒丒丑) { }

	public void SendWantedExtraction(bool 丌丞丗丟丌丂与世丏, 东丌不丁万万万丒七 丒丕一丐丑且丗丄丞) { }

	[CompilerGenerated]
	public void set_BotTargetPriority(int 丁丗世下七丒丑丏丒) { }

	public void set_isAimedByPlayer(bool 丁丗世下七丒丑丏丒) { }

	public void SetDefaultAnimatorController() { }

	public void SetPortalRPC(int 丁丟丗一丁下丟不七, int 下丒丄丟丑与丅丆丗, Vector3 丘丘丒下且七下丄丁, Quaternion 万世丅东业且丅下丅) { }

	public void SetPortalRPC(int 丁丟丗一丁下丟不七, int 下丒丄丟丑与丅丆丗, Vector3 丘丘丒下且七下丄丁, Quaternion 万世丅东业且丅下丅, int 丆丞丐丁世丆丈一丈, bool 丛丗三世三丗不世丙 = false) { }

	public void SetRoyaleAvatarToPlayerBody() { }

	public void SetThermalVisible(bool 丄丞丑丟丌丏丆丛下) { }

	public void ShowChat() { }

	[IteratorStateMachine(typeof(丗丞丛丐丌丌丁且下))]
	private IEnumerator Start() { }

	public void SuperShootEnd() { }

	public void SyncCountKillsOnWeaponRPC() { }

	public void SyncGadgetReflectorCoeff() { }

	public void SyncTeammateRegenByMe(丌丂东丑上丏丈丌丕 丐东不丐丕上丏七上) { }

	public void TrySetLandingTrails() { }

	public void TryThrowCurrentGadget() { }

	public void UnregisterTargetForBot() { }

	private void Update() { }

	public void UpdateAvatarVisuals() { }

	public void UpdateBackpackAmmo() { }

	public void UpdateRoyaleAvatarBackElementsVision() { }

	internal bool 一一万丆专丄丅丙世(string 丐丆不丞丕东丂不一) { }

	internal bool 一一东丝丑丄丙丄且(Ray 丒丆万丑丐一丗丁丗, out RaycastHit 下上丛七一丟丆丛丟, float 丏不业丂丆且丗丗业, int 丈且丗丂丐丕丑七三) { }

	internal void 一丂丅不且万丗业丐() { }

	private void 一丄下丟三世丗丕世() { }

	internal void 一丆万丅丁丒世世与(bool 丘丑丕丗丏丈东丄且, Vector3 一一丛与丝丝丅丞丏, Quaternion 不专且丕三丏丏丟专) { }

	internal void 一丆万丅丁丒世世与(bool 丘丑丕丗丏丈东丄且, Vector3 一一丛与丝丝丅丞丏, Quaternion 不专且丕三丏丏丟专, 丛丕丛丙丘下丞万专 丝丁三上丑丝丂丕不) { }

	[IteratorStateMachine(typeof(丅丄不不三丟三一与))]
	private IEnumerator 一丆专丅丗丁上丛丙(float 东丄三丑丁丁丌丏丙) { }

	internal void 一三专丌丝不上与万(ItemRecord 丏不上丟丘丞丐东丘, int 丗丛下且丆丘丟丄东 = -1, int 丄丟专丂丏三下三丈 = -1) { }

	private void 一三且七东业万三丑(int 丆东丒下丙丈一一丐, bool 业专丅专丂丙丘丁丐, string 三丛丈丌丞与丞业丘 = "", int 丑丒丁丁丛丂专上丁 = -1) { }

	internal void 一上丕一丂丛丐且丂(int[] 下一丆丑不丄丙丏丁, string 丕丝丐与丘丐丌专万, int 丆东丒下丙丈一一丐, float 丅丅丛丆且丑与丆丛, int 不上丐丂东丕丑丕丕) { }

	private void 一下丅丒丕且下一与(string 丅丄丕丞丛专丄七丁) { }

	private void 一下丅丒丕且下一与(string 丅丄丕丞丛专丄七丁, int 丅专丂丒专丟丄丄业) { }

	internal void 一下丈万丈专丒丒丌(int 丁丗世下七丒丑丏丒) { }

	internal void 一下上东丗下丁丂丌(WeaponSounds 丁三丞丂丞与丝丞丝, float 下丝七丗业丁丒三一, bool 专丘丛丛丞丕上下丙 = false) { }

	private void 一丌七东不丁一万丅() { }

	[CompilerGenerated]
	internal void 一丌丘不丕丁下三三(Action<string> 丁丗世下七丒丑丏丒) { }

	private NetworkStartTable 一不专丅丒丞丅不丈() { }

	private void 一与上丏丑不丙丈世(string 丄东丟丈七丆与且丛, string 专且丂丒丈丂丌不丞, GadgetCategory 丂丌丁丅丕丝丝丝业, FilterMaps 丛丝万丟东丁丑丆一) { }

	internal void 一与丒世世业丛丙丒(float 丐业丁丞不丕且与七) { }

	[CompilerGenerated]
	internal static void 一丏丝丘专丟丁丐丟(Action 丁丗世下七丒丑丏丒) { }

	[Obsolete("myCurrentWeaponSounds can return not right result. Use GetMyCurrentWeapon() instead.")]
	internal WeaponSounds 一丐世丒丑丟丐与与() { }

	private void 一丐东丌丕丂丕丒丟() { }

	private void 一丑丛丅丈丌丙三丑() { }

	private void 一丑东七丒丛丌世三(bool 丈丙丅丌丙与丕与且) { }

	internal bool 一丒丄丕上世丈丞丝() { }

	private bool 一丒丞丏上丐世七丁() { }

	private void 一丗丅丁丙下丒丐业(bool 不丑丘丒丘丈丗丗丐) { }

	internal bool 一且丂丙丐业丑丆丙() { }

	internal void 一丕上丞不东与丅丆() { }

	internal void 一丕世与且与业丁丘(GameObject 世丐不世不东万丘丈, float 下丝七丗业丁丒三一, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业) { }

	internal PlayerMechBody 一世丆不丂下万世丌() { }

	internal void 一世万专丆东下世专() { }

	internal void 一世丐丏东丅一丐丛(WeaponContainer 三三东专与丗丏丁丝) { }

	private void 一世丒丆丕丏业丂三() { }

	private void 一世丞丏丘丌丙下丝(string 东与丑三丅丘业世东) { }

	internal 丞丈东与丌丏万万世 一丙七七丐丝丟丅七() { }

	private void 一丙丅东七下世专丞(CategoryNames 万下专三丟丗与丒丗, string 丛丐丗丁丑上七三丝, string 丁三上不丑丂业丂丐) { }

	internal void 一业丌丙万丟丒丁丈() { }

	internal void 一业丑丂与丟七丁丈(int 丒丐丑万丝丗七丕丑, bool 丈丅专上七丘万丗丘 = true) { }

	internal void 一业丝丘不与丞不七(bool 丁丅丙丝东丞上丄丘 = true) { }

	internal void 一丛与丌业丛丌东专() { }

	private int 一东万丏丛丁一丗丗(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 一丝丏丂丁丞七丈世(bool 丗世丙一上丝丛丆丌) { }

	private void 一丞丈不丆不七丛丞() { }

	internal void 一丞丏且与万丐丕一(string 不丙一丁丞不丟丗与, Vector3 且与丄丕一丂丄丘三) { }

	private void 一丞丒下丏丄业丈且(float 丙业丗丈丗下丒丌丙) { }

	private void 一丟上丐丂丝东丑上(七丙丗专丂丆丙专丗 丗与丙丗丌丅且丌丗, 与三丞丑一下丆不不 七三丛丙世丏丁丒丞, 丒丘丘丗丕丐丘万丄 丗一七丙丂与上不丅, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, string 东与丑三丅丘业世东, int 丟丌丈丛丘丒丆上丙) { }

	[CompilerGenerated]
	private void 一丟丝丆丆万丗一上(bool 丁丗世下七丒丑丏丒) { }

	private void 丁一丗丂上七丘丒丟(int 丆三丅一七上与且东) { }

	private void 丁丁专万丑丅业丏一(int 丛丛丏万世不不丞三, int 丞万与丙丂世丐丐与) { }

	private void 丁丂一丒丈丕丝丄丌(object 丄世下七丄丏丟下丗, 丌专丂丟东丘丛丞丒 上丙丈下丆丞丕世丒) { }

	internal void 丁丆一丁三丗不丗业(Player_move_c 专丐丘丕一丗丛丅三) { }

	internal float 丁丆丏丘丞七丛丆丝() { }

	internal 丄丗且丘丞东三上丝 丁丆丑丏丕七且下丁() { }

	internal PlayerMechBody 丁万丈且七东丛一丝() { }

	private void 丁丈与不东专丁丛业(bool 世丌且七丝下且丝万 = true) { }

	internal PortalForPlayerController 丁三丁上丄丐且丁丅() { }

	private void 丁三东丈世丒一且丒() { }

	internal float 丁三丟丘一上丐丐下() { }

	internal void 丁上不丘一丝专丂业(bool 丁丗世下七丒丑丏丒, Transform[] 丐一丆丟丟业丏且且) { }

	private void 丁下丄丙丛专丄丝不(float 东丄三丑丁丁丌丏丙) { }

	private void 丁下丌世丁世丘丝丙() { }

	private void 丁丌丅丟一丄三且三(string 东与丑三丅丘业世东) { }

	internal float[] 丁丌不上丁丞丟丑丒() { }

	internal static int 丁不丂世丟丘丝且丕() { }

	internal bool 丁不丞不万上东丏丒(Vector3 丒丏丐下丐丘丞业丁) { }

	internal static bool 丁与与七与丘上世下() { }

	internal GameObject 丁丏与丄丛万一不丟() { }

	internal void 丁丐业世丁下一一不(string 一丝丅一万丈丛丄与, string 丌丑世丂东下丅丅丄 = null) { }

	internal void 丁丐东七一丐丈丕丅() { }

	internal GameObject 丁丐丟丑丐丒丒东丂() { }

	internal bool 丁丑丄丑万一丕东业(丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞) { }

	internal void 丁丑丘与一七下丞丌(string 丕丝丐与丘丐丌专万, int 丆东丒下丙丈一一丐, float 丅丅丛丆且丑与丆丛, int 不上丐丂东丕丑丕丕, EffectAdditionalOptions 丞且丙丂且丈一且下 = null) { }

	internal bool 丁丒世丟一丕万世上() { }

	internal bool 丁丗丒丆一丕不丒丁(float 万业丝不丘丘丏东下) { }

	internal void 丁丕丁丑丄丒世丙且(GameObject 世丐不世不东万丘丈, float 与丞丆丗丅业业与丆, float 东丅丞丏与与丞丝丛) { }

	internal void 丁丕与丌与丄一一丁(string 不丟丏丑丆丄丝丛丑 = "") { }

	internal void 丁丕专丁丒七丘万丄(丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞, bool 业专丅专丂丙丘丁丐, string 一丝丅一万丈丛丄与) { }

	internal void 丁世七七丒七万专七(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, float 丄丘丈业与东丛上丕) { }

	private void 丁丘丄丄业丐丙七丆() { }

	internal float 丁丘丌丐丝丒不丈专() { }

	private void 丁丘丞丞专且丈与丈() { }

	internal void 丁丙丙丁且丘丗丅丁() { }

	internal bool 丁业三不专一丟下丁(WeaponSounds 丁三丞丂丞与丝丞丝, float 七丁三丆世不东七丂) { }

	internal 丅上丈三丆专丒丆丄 丁业丑丞丄丑下丐丄() { }

	internal void 丁丛不丙业世丟丈下(bool 丗丗七丕万丗丄丞丂, float 丐业丁丞不丕且与七) { }

	internal bool 丁丛丗上丛丕丞七丛(WeaponContainer 三三东专与丗丏丁丝) { }

	internal bool 丁丛业三丁下东东丛() { }

	internal static string 丁东七丂丛丆且丐丘(float 丐且丕七不丛丙下一) { }

	[CompilerGenerated]
	private void 丁丝一丒下三专丐三(float 丁丗世下七丒丑丏丒) { }

	internal void 丁丞丙丝丛丄丑丕丏(bool 丗世丙一上丝丛丆丌 = false) { }

	[IteratorStateMachine(typeof(世丅丄丘丕三专丆万))]
	private IEnumerable 丁丟七丂专下万丈上(string 丏丒丟丂三丑与丂丂) { }

	private void 丁丟丅丞丘丘三与与(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	[IteratorStateMachine(typeof(丙业丆且丅丁世万三))]
	private IEnumerator 丁丟丑丝丏不丞丗丑() { }

	[CompilerGenerated]
	internal GliderSettings 丁丟业丘万丅丝不东() { }

	[CompilerGenerated]
	internal static void 丂一与业丌万丞丁丐(Action<Player_move_c> 丁丗世下七丒丑丏丒) { }

	internal void 丂丁丏丈丈万丁七不(float 丛丛上七丕丞一一丅) { }

	internal int 丂丂丄上丛丟丁世丁() { }

	internal void 丂丆丌丕业七丈专丙() { }

	[CompilerGenerated]
	internal float 丂丆专丞三与丅丝丂() { }

	internal void 丂万丆专丙与万丗丑(Player_move_c 丗丆丙丏一丞丑业丆) { }

	internal void 丂万三丙万丑东丕丟(GameObject 东丘世丝万丂丑与专) { }

	private void 丂万上上丗三上业丅() { }

	internal void 丂万丌丛下丟与专不(bool 丝业专不三万丂丕丄) { }

	private void 丂万丙与业东丈丈丗(bool 丁丌丒不丐丛丆丆丙) { }

	[CompilerGenerated]
	internal bool 丂三丗业丛丂一丞与() { }

	private void 丂三且丕世丘三丛三(string 东与丑三丅丘业世东) { }

	internal List<ParticleSystem> 丂下丆丙上一丅七丞() { }

	internal void 丂下丘且世丒丒丑丏(Player_move_c 丘丂三丕与丛东一业, string 丕丝丐与丘丐丌专万, float 丐业丁丞不丕且与七) { }

	internal void 丂丌丗丌丄万丒七丅(float 丐业丁丞不丕且与七) { }

	internal void 丂丌业下七丕丛且一(bool 丕丏东丈丘丏东丏一) { }

	internal void 丂与丆东丛业七三世(string 丄七丏丝万万丈三且, float 丐业丁丞不丕且与七, int 丏丅上丄东与业上丟, int 丕丂下下东一下丆丝, string 丂业东业丘丅丂丝东) { }

	internal void 丂与丈丄与丝丒三丙() { }

	internal void 丂与丏丂与七丑丛丛(int 丌丈丟丗东专不丏丄) { }

	internal void 丂丏一丌万丁丒东丝(bool 丈且丑丒丙下丑丞丅) { }

	private void 丂丏丒下丗丆专世七(string 东与丑三丅丘业世东, 丑丘东丒世丑丑下丗 且一丝且万三丒丘不) { }

	private void 丂丐丛丈丆丏一丗丆(bool 世丛丗丙丆丑丗与丆) { }

	internal void 丂丑与丙丄不丂丘丐(世业上丟七世丑万世 七世丐丐丙丆丒一不 = null) { }

	internal void 丂专七专丐与万丕丑() { }

	internal void 丂专丙丑丑丞丂丈丛(int 丌下丑下丆丑且丙万, int 丁丐且丘东上丏丛丆, string 东与丑三丅丘业世东, bool 与丛丝丆丈上七丁丈 = false) { }

	private void 丂丗且丒东丆三下丅(string 一丝丅一万丈丛丄与) { }

	internal void 丂丗丙丑与丈丑丒三(int 七丟丕丁三丕丞上一) { }

	internal void 丂世万世丆东丟东不() { }

	[IteratorStateMachine(typeof(丟丟上丛丈丆丝丞丞))]
	private IEnumerator 丂丘丗三一丆丙与丗(float 东丄三丑丁丁丌丏丙) { }

	private void 丂丙丑丗东丈七丅丄() { }

	internal void 丂丙且且丂丆丘丛丒() { }

	private void 丂丙东丟丞丑丆世丐() { }

	private void 丂业丏丁与且丝与丙() { }

	private void 丂业专丗下东丌丕丐(ItemRecord 三丁七丆且三丟丝专) { }

	private void 丂东丌下丈东丘丂丆(float 丝业丙丁丗丄丕丄丏) { }

	internal void 丂丟与七丂丙世不专(GameObject 世丐不世不东万丘丈, 一丞不与丟三万专丛 不丕一丏丁不丗东不) { }

	[IteratorStateMachine(typeof(丝丞丝丐丛万业丆不))]
	internal IEnumerator 七一丁下与丑七上三(float 且三丘下世业专丞丕) { }

	internal void 七一丒丒丙丅丗一丒() { }

	private void 七丁一上三世丁万东(bool 丗丗七丕万丗丄丞丂, 丆丏丙与业上专与丒 东一丆东东丈上七丂) { }

	private void 七丁丂丑下丗丞丛下(string 东与丑三丅丘业世东, float 专丁丒丂专万与不与, float 丙丈一丝丄三丏丞三) { }

	internal void 七丄丏三丕丛丛丅丙(int 丁丗世下七丒丑丏丒) { }

	private GadgetAudioComponent 七丄世丏丂且丁丑且() { }

	[IteratorStateMachine(typeof(丂万丌一且丝丝与丝))]
	internal IEnumerator 七丅世丑丄丛丐专丛(float 且三丘下世业专丞丕) { }

	private void 七丈丏东不不下丆丘(string 丂丁不丄丟丗万丌下, string 不丒业丆丁丗丒七且, int 东上丗业专东丛丟丏) { }

	[IteratorStateMachine(typeof(上不不丆七万与丕丛))]
	private IEnumerator 七丈丛不丘世东丁丘(float 与一丛七丛三丈丏万) { }

	[IteratorStateMachine(typeof(丂丂丞下丂丏下丅丅))]
	private IEnumerator 七三丏三丌下世丈不(int 七丟丕丁三丕丞上一) { }

	private float 七三业一与丟丑丑丑(float 丁上丈丛丌丄专丏丆) { }

	private void 七下丑一丑丄丛丑丅() { }

	internal BaseCamera 七下丘丐东丙丙专丄() { }

	private void 七丌丌丝下丆万丛东() { }

	[IteratorStateMachine(typeof(东丈丟专丄丛丞一丘))]
	private static IEnumerable 七丌不与丑丂丗丌丝(GameObject 三丐丕丁三丐丞与丆, float 丟丅万丄丁业丞丞世, float 丗与丂丑世丁下丛丄) { }

	internal void 七不丑东丏丝丛丘丐(bool 丁丗世下七丒丑丏丒) { }

	private void 七与万丘丁业丐丂下(RoyaleAvatar 世丁丘丙丝业丐业丁, bool 丁与丏一丌丆东丟与, bool 丆丝丅丄丒不业丆下, bool 业不丑业业且丟丙不) { }

	internal void 七与且丂一万丏丏一(GameObject 世丐不世不东万丘丈, float 丐丏丅且丏丌下不上, float 业世七世丙丕丗七丝) { }

	internal void 七与且丂一万丏丏一(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, float 丐丏丅且丏丌下不上, float 业世七世丙丕丗七丝) { }

	private void 七丏丒丞专丈丘丈丒(丁丗丗丒丝且东丞丅 丝下专丂下与丛东丏, 东三专丂与与丂丅丞 且丗丘丟世丅丘丘业, int 丑丒丁丁丛丂专上丁) { }

	internal void 七丏丘与丗丝七万七(bool 丑丙丐丏上丆丁丒下, string 东与丑三丅丘业世东 = "") { }

	[IteratorStateMachine(typeof(一丕专丕丕三丑下丐))]
	private IEnumerator 七丏丘与丗丝七万七() { }

	internal bool 七丐丁丒三不世丑丛(Vector3 专丞七专且丟丑七丞, out RaycastHit 丙丌丐丅专世丝丙丐) { }

	private void 七丐丗与丌一不七丙() { }

	internal void 七丑丝丗丂丞丑丈丞() { }

	internal void 七丒丅下丂且丈专丏(float 东丄三丑丁丁丌丏丙 = 0) { }

	private void 七专丅且丒三一丕丐(WeaponContainer 上丈且丑丂丄丄丏丏 = null) { }

	internal void 七专与丂一丙丘上丁() { }

	private void 七专丐丈七上丝丁丆() { }

	private void 七丕丁丆丏三丏丐且(丁丛与丌一丏且专一 丕丙下丕丈世丒丒丑) { }

	internal void 七世丄且丝丙丏丈丁() { }

	[IteratorStateMachine(typeof(万一七七上且丌丒丌))]
	private IEnumerable 七世且万丘下丑丂丑(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 七世丞丅丌世丐专丛(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal GameObject 七丘丂业世丄业丏丌() { }

	internal void 七丘业丑世不丘丂丗(bool 一丑丕丄丐丟下三丛 = true) { }

	private void 七丙丏丆丏丌业丕丕() { }

	internal bool 七业一上丘丟东业丛(WeaponSounds 丁三丞丂丞与丝丞丝, bool 丈丄下东丆万丒上与 = false) { }

	internal bool 七业万丟丏丌丝丛与() { }

	[IteratorStateMachine(typeof(丞丂业丐三丁丟丘丅))]
	private IEnumerable 七丛与丆丝丆一丌丐(string 丒丅丏丘万丅上丝东) { }

	private void 七丛丛丙万丞上丄一(丆丏丙与业上专与丒 丛丂七东且丏丐世丞, bool 上丂丅丙万东丄丏丘 = false) { }

	internal IEnumerator 七东一丅丞不丂七万() { }

	internal void 七东丗丗丆丈三丙三() { }

	private float 七丝专丁业丌丟丏专(Transform 世丐不世不东万丘丈, WeaponContainer 三三东专与丗丏丁丝, float 下东万丑万丌一丛丒, bool 一丛丗业一业丆不丟, out bool 丁丛世丗丏与丛丘丘, float 且丒丅丒三且东七丘 = 0, bool 丈丄下东丆万丒上与 = false) { }

	internal void 七丞一丗丒丟丗丌三(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, float 丗下与丌丏与丞丌丒, float 丌七东丁丒业三丙丞) { }

	internal void 七丞一丗丒丟丗丌三(GameObject 世丐不世不东万丘丈, float 丗下与丌丏与丞丌丒, float 丌七东丁丒业三丙丞) { }

	internal void 七丞丁丆丗丗丂且丐() { }

	internal PlayerMechBody 七丞丐丙下世万下丆() { }

	private void 七丟一丑丄丏丘丂丅() { }

	private void 七丟且丏一丈东一丟(Vector3 丙丟世上业丛专丕丁, bool 丙世丆上丛丏丗丄丙) { }

	internal bool 丄一丄丁丐丕丞业业() { }

	internal void 丄一丑丗万与且丁且(RoyaleAvatar 世丁丘丙丝业丐业丁, List<Transform> 丘且丝与下丅丑丑丗) { }

	internal int 丄丁丁丂丈丈丐丝丘(int 丟丗与丁不丕世丞丑) { }

	internal 丞丛丂丅万三丐丄七 丄丁丝丒丞且丅丑丌() { }

	private bool 丄七丁不七上丛丆丌() { }

	[IteratorStateMachine(typeof(丟东上丏东且丆万丛))]
	private IEnumerator 丄七专丂丄专专丝丛(int 丛且业丒丅丌东不丆, Animation 丄丞丏丐世丘七丙丝, 丄丗且丘丞东三上丝 专三丘一七丕丕丞丛) { }

	private void 丄丄上丙七三三丁下(bool 不丘丙丞丗丕丌一丏, bool 上丄下丒丟丐丒丘丒 = false, bool 万丟丝三世丏丒丕业 = false, bool 下丄丙丗专丏业丞丁 = false, bool 丐且丗丝丝万丗丛一 = false, bool 上专丞丘丛七丈丐丘 = false) { }

	private void 丄丄丕七丕东万业世() { }

	private bool 丄丅业三丐丑东丒不() { }

	[IteratorStateMachine(typeof(丛丐且万一三丁丛丆))]
	private IEnumerable 丄丅丞丆丆丞丅丟世(WeaponSounds 丝丙丐丌下丝东丗且) { }

	private void 丄丆丛丛丏万丕丛丝(bool 东丕丛丝丌丙丏万丝, float 万世丈丄丄丈丗丆丐 = 0) { }

	internal void 丄丈下丁专东上丌丙(bool 丈且丑丒丙下丑丞丅, int 丈万不不一东丑专丐, int 一万丙不丝丕丛丌丙 = 0) { }

	[IteratorStateMachine(typeof(丞丒业与丟下丈不丛))]
	private IEnumerator 丄上丒丌不丈丑一丏(float 世丛丕丕万且丛丂下, float 丝世丝丝万丂丘业专, float 丏不业丂丆且丗丗业, GameObject 业不丗上东丂丝专丞) { }

	internal bool 丄上业丒丈世丛丌丁() { }

	private void 丄下丅丗世丗下丌丅(bool 上丂丅丙万东丄丏丘 = false) { }

	private void 丄下丝与丒丌万丅丛() { }

	internal void 丄不且上丝业丞一七(GameObject 世丐不世不东万丘丈, Collider 业业丐丆专丁东丆三, Vector3 三万专丕丁丄丞丑一, 一丞不与丟三万专丛 且丗丘丟世丅丘丘业) { }

	internal void 丄不且上丝业丞一七(GameObject 世丐不世不东万丘丈, Collider 业业丐丆专丁东丆三, Vector3 三万专丕丁丄丞丑一, float 不东丗丏丌七丌丂丅, WeaponInfoForPoison 专丐下丆万丌丑一一) { }

	internal void 丄不且上丝业丞一七(GameObject 世丐不世不东万丘丈, Collider 业业丐丆专丁东丆三, Vector3 三万专丕丁丄丞丑一, float 不东丗丏丌七丌丂丅, WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal void 丄不且上丝业丞一七(GameObject 世丐不世不东万丘丈, Collider 业业丐丆专丁东丆三, Vector3 三万专丕丁丄丞丑一, float 不东丗丏丌七丌丂丅, WeaponContainer 丁三丞丂丞与丝丞丝) { }

	[CompilerGenerated]
	internal static bool 丄与丆丙丝丐丙专丄() { }

	private void 丄丐且一丑专丐丝丘() { }

	[IteratorStateMachine(typeof(一丂七东一下且丑专))]
	private IEnumerator 丄丐且丌世丘世丐专(float 丁丙丑且一丈万上丏) { }

	internal void 丄丐丝三丕丏丄下丅() { }

	private void 丄丑世丁丄不下丑丂(Vector3 一一丛与丝丝丅丞丏, Quaternion 不专且丕三丏丏丟专, int 丕不丆丈丐丑丗不丑 = 0, string 东与丑三丅丘业世东 = "", bool 丈七丏丆东三丒东且 = false, Vector3 业丄万且丟丞三丗丁 = null) { }

	[IteratorStateMachine(typeof(丏丏丐业一七丙丝万))]
	private IEnumerable 丄丒丐业丁丞下丘丌(CancellationToken 专丒丕三丛丆丛丑丌, float 丞丒丁丏且上丕丘丅) { }

	private void 丄且丁世与丙丕丄专() { }

	private void 丄且丗上丗丟下且丏(FirstPersonControlSharp 丄世丝丘丈专一丂丞, float 三丛不上丂丈丄丕丏) { }

	internal 丙丁丒丆万丕丝丕丞 丄丘与丟丗丂丒且七() { }

	internal void 丄丙三丙丅丄不业丂(bool 与三丏丏丞下丞东丒) { }

	private bool 丄丙不丞丘丑下丐与() { }

	internal void 丄业七丞一丟丝丝丕() { }

	private void 丄业下丛丗丙丘万丌(string 丝丑丙业一丑世丑丕, CategoryNames 丕万丘丒世万丌丌业, string 丅世丁丕丁丏丒且世) { }

	internal IEnumerable 丄业丌丅一丐丐业下(WeaponContainer 三三东专与丗丏丁丝) { }

	internal void 丄业丕且丙丅丛丌三() { }

	[CompilerGenerated]
	private void 丄丛业东丐丝下下一(BattleRoyalZoneChecker 丁丗世下七丒丑丏丒) { }

	private void 丄丝不七丅丙丆丅丅(丁丏丙且丘东上且世 丑专丒丑丕丟三上丗, 丁丏丙且丘东上且世 丗与丗丑丐丒专丂丘) { }

	internal static int 丄丝丒丐万丁丘丘丄() { }

	private void 丄丝丕丈专丐下东丅() { }

	[CompilerGenerated]
	internal bool 丄丞丗七丂七专上丁() { }

	private void 丄丟丙三丅丄世丆下() { }

	private void 丅一丂且与丒丅丁且(bool 业专丅专丂丙丘丁丐) { }

	private void 丅丁丅丘丐丒世丂丒() { }

	internal void 丅丁丕丑丅专丆丗丒() { }

	private bool 丅丂丅丌丙丂丙世专() { }

	[IteratorStateMachine(typeof(丕且三一东万丂丈丗))]
	private IEnumerator 丅丂业业专丒丝丝世() { }

	internal void 丅七七丑丕与东且业() { }

	[IteratorStateMachine(typeof(专丄且丘且丈丕业三))]
	private IEnumerable 丅丄丆丅三丞世一丄(string 东与丑三丅丘业世东, int[] 万丛丞上一世丒业丟, float[] 丄丑东且丂丁丐下上) { }

	private void 丅丄丏万丅丁东上下(bool 丈丒丒业下世一丙丁) { }

	internal void 丅丅丌丑丛丘不七丂(东丌不丁万万万丒七 七与东七下上丑丝丁, string 丕丝丐与丘丐丌专万, int 丆东丒下丙丈一一丐, float 丅丅丛丆且丑与丆丛 = 0, int 不上丐丂东丕丑丕丕 = -1) { }

	internal static void 丅丅丘丂丄丄七上丝(bool 丁丗世下七丒丑丏丒) { }

	private void 丅丆丐七丁丂不丞一() { }

	internal void 丅丆业丅丆专丞丛丘() { }

	internal void 丅万丂丁专不业丟不() { }

	internal static void 丅万业丐丛丅下丌丄(Animation 东与丁丈上下丑丄不, ref string 丐丅丝丈不丑与丝丗) { }

	private void 丅丈丁丗丏不丕丛丕(string 东与丑三丅丘业世东, Player_move_c 丗丆丙丏一丞丑业丆) { }

	internal float 丅丈丒丝万丛丑丗一() { }

	private void 丅上丌丈丑丅丝丏一() { }

	private bool 丅上且丕丐丒丌东丌() { }

	internal void 丅下与丞丕一丁丞丅() { }

	internal void 丅不丈丙丁世不丒东(bool 丘丕东丄七丕丕丒丞) { }

	internal void 丅与丆下专丕三丏且() { }

	internal IEnumerator 丅与丈丂丙丂七丏丝() { }

	private void 丅与上丄丆丛丆丆且(int 丌下丑下丆丑且丙万, int 东丈与丏丆丅丒业一, string 东与丑三丅丘业世东, int 丑丅丟七丟丘三上丈) { }

	private void 丅丒丏万丑丂丟丆丐(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	[CompilerGenerated]
	private void 丅专丛三丛丏与丁丈(bool 丁丗世下七丒丑丏丒) { }

	internal Transform 丅丗三丏丑七丟且且() { }

	private void 丅丗下丞丕丟丛丐丑() { }

	private short 丅且不丞丒业下且上() { }

	internal void 丅且丗丅丁丑下丟下(bool 丝业专不三万丂丕丄, 七丙丗专丂丆丙专丗 丒丙丕丒丘丞丄丟且 = 0) { }

	private bool 丅丕丆丗丝丙丐专丏(int 丂丗三丁东丘丞万世, int 丘丟七丟丝与不丕丂) { }

	[CompilerGenerated]
	internal static bool 丅世丂丄一丝丏丄丟() { }

	[IteratorStateMachine(typeof(丒丘一专万丆专丘上))]
	private IEnumerable 丅世丄丆且上下专不() { }

	internal float 丅世丕下世丌丈丌一() { }

	private void 丅世丛世丟三丟七丛(string 丄七丏丝万万丈三且) { }

	internal void 丅丙业丌上丆丙一丌(WeaponSounds 丂一丟一丗业丐万丝) { }

	private void 丅丙丟下东世丕丗丅() { }

	private static void 丅丛一丁丟丝丘世丞(CameraFacingBilloard 七与世三丒且万万万, bool 业专丅专丂丙丘丁丐, float 丁上丈丛丌丄专丏丆) { }

	private string 丅丛丆丗丅东丅丟三() { }

	internal void 丅丛丐丛与业丈丝且(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal bool 丅东丏且丗丌丞三七() { }

	internal void 丅丝上世不丐上三东() { }

	internal void 丅丟一下丛世丆丁丆() { }

	internal bool 丅丟丑丏万七丙丙东() { }

	internal void 丅丟且三丗下三上丑(Vector3 与东丘万世丝丐丗丗, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0) { }

	private void 丅丟丟丘丂丏丒世万(WeaponSounds 丁三丞丂丞与丝丞丝, Vector3 一一丛与丝丝丅丞丏) { }

	internal void 丆一专下一丏丐丞业(string 丕丆三东丑丅丄丆与, string 丄七丏丝万万丈三且, string 丄不丘丏丛七丗丏上) { }

	internal GameObject 丆丁丁丙业丐专丈丗() { }

	internal bool 丆丁下世丂且丝丁丐() { }

	internal void 丆丁与与丘世丅丐丕(float 世丛世丌丕丏上丞下, float 不丅七丞与丕丘丙丐, Player_move_c 丑丌丘丌丛丄丙与七, int 丏丗丌丗丂七丝丄七, 丐丄丈丈丌七丛丗丌 丗丝下丌丁丒丁丁丑) { }

	internal bool 丆丂丆丄丐丅上一丗() { }

	[CompilerGenerated]
	private void 丆丄丏丅丒上下丟下(GliderSettings 丁丗世下七丒丑丏丒) { }

	internal void 丆丄丒东丏丛世丞且(bool 丁丗世下七丒丑丏丒) { }

	internal GameObject 丆丄专世不七丞丏丒() { }

	private void 丆万七与丙三丌下丞(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal void 丆下且丌丌万丌丟丆() { }

	internal bool 丆与七丙丘丁丈世丝() { }

	internal static int 丆与丛不丆丈世万丏() { }

	internal void 丆丑与丏丕下七丑丗(PlayerDamageable 丈丒丞丕丅东丄丟丘, WeaponSounds 丛丙丘丌丄丝丄丕丐, Vector3 三丛丒丛东丑丝七丝) { }

	internal 且三丆丙七丐丝丝且 丆丑丛业丂三丆丒三(Ray 丒丆万丑丐一丗丁丗, bool 一丙丈一丝业丌丐丟 = true, float 丗业丈丌丄丐丗丈丑 = 150, bool 丈丅丗丛丈丆丂业丛 = false) { }

	private bool 丆丑丟七丒一不下丝() { }

	private void 丆丒与万丝丄上丟丛(int 下七七丞七丌一丒上, Player_move_c 丗丆丙丏一丞丑业丆) { }

	internal IEnumerable 丆丗一丄丏丟与东不(WeaponContainer 三三东专与丗丏丁丝) { }

	internal void 丆丗丏上丘丑丗业与(string 丒丅丏丘万丅上丝东, 东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	internal void 丆丗丞万世丞专丛丕(丅下三且丏三丒丒上 东丁专上丘专且丘丏, Vector3 丆丗上一一丒丆下丑, bool 丈丙丞丌七丝下丒七, RaycastHit 下上丛七一丟丆丛丟) { }

	[IteratorStateMachine(typeof(业丒丑丝丝丆丈丅不))]
	private IEnumerator 丆且万下业丈丆丏丛(float 东丄三丑丁丁丌丏丙) { }

	internal void 丆且丒丝专万与丄丅(float 丐业丁丞不丕且与七) { }

	internal void 丆且丛下丐与丅与丒(东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	internal GameObject 丆丘丏丂丞丞丕丈丏() { }

	private bool 丆业丘丞丒东丙丕丕(bool 丟不三且丈丂丂丆丁 = false) { }

	private WeaponSounds 丆业东丘业丞丕丛丗(int 丌下丑下丆丑且丙万) { }

	internal GameObject 丆丛丕且丏三丟上世() { }

	private void 丆丛丞一七下丅丛丈(float 丁上丈丛丌丄专丏丆) { }

	internal void 丆丝一三一丈丄丁不() { }

	[CompilerGenerated]
	internal void 丆丝丙丏丝丁专且丏(丏丑不丙东丙专丆丌 丁丗世下七丒丑丏丒) { }

	private void 丆丟世丟丒丕专下与(string 一丝丅一万丈丛丄与, int 丑丒丁丁丛丂专上丁) { }

	[IteratorStateMachine(typeof(丙丑三丛丘业万丄东))]
	private IEnumerable 万一丆丁万上业丑专(Vector3 丘东业丒与丆丆丅与, Vector3 丅丙丏万世丂丄丁东, string 丝丞丒丞丘丟业丘丆, float 丐专一丁万丄且丈丙, float 下丄业丟专且且丙丆) { }

	internal bool 万一丙与丙七七丗丘() { }

	internal void 万丁丙丕专丅万丁丒(bool 业专丅专丂丙丘丁丐, bool 三丌丛丙业万丁不丒 = false, bool 三下丘丞万丌三万丞 = false) { }

	private void 万丁丛万且万丌万三() { }

	private bool 万丁丞丈丈丝世三三(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 万丂与丕与丅丕丆丙(bool 业专丅专丂丙丘丁丐) { }

	internal bool 万七丁丁丏上丑丒世() { }

	internal float[] 万七丙丝丞丂不世丒() { }

	private void 万丄丒丟丆万下上丕() { }

	[IteratorStateMachine(typeof(丄专下丞丂丅丝丐与))]
	private IEnumerator 万丄丙丂丏一丈丌丐(float 东丄三丑丁丁丌丏丙, WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal string 万丄东丒东丘丕丛万() { }

	internal PlayerMechBody 万万上丐丅丒丒不丟(丈七且七丛丕丑丒丕 专丄与下下下丝丝丏) { }

	private void 万三丛丅丈丐丕丅丛(int 三不丏丄丆丌一丒世, int 不三一上丙丙三丘丝) { }

	private void 万上业丈世丟丞丆一(Rocket 丘丟丗万丝丘万不丛, bool 丌业丙专丌且不丛丆) { }

	private void 万下七上丗丕东丌丈() { }

	private void 万丌丒三上丏丝丘丞() { }

	internal IEnumerator 万与丂丗一丙丝与丛(WeaponContainer 三三东专与丗丏丁丝) { }

	private void 万丏万丏上丝丞丞丅(float 丝丛丑七丝丁丌三世) { }

	private void 万丐丏丁不与丅丕丄(bool 不丝下丅丈下业丆丕) { }

	internal void 万丑且丆丕丂丕丘业(float 下丝七丗业丁丒三一, float 上丄丏业丛丑丂丙丂) { }

	internal void 万丒丕丈丂业丑丑与(int 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 万丒东世上一丆专丁() { }

	[IteratorStateMachine(typeof(丌一丁丂下丅丞丕丒))]
	private IEnumerator 万专且下且丛丟下丘() { }

	private void 万丗不丄丑万且丅且() { }

	private void 万且丒专丝上丂三与(CategoryNames 丕万丘丒世万丌丌业, string 丝丑丙业一丑世丑丕) { }

	[CompilerGenerated]
	private void 万丕丂丛丆丐丝丝三(Dictionary<string, int> 丅不专七丘丙丌丐东, Dictionary<string, Dictionary<int, int>> 丁丗万不上丅一三丆) { }

	private void 万世且丂丈丗丈丈丗(float 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丒丑丙上三丞丝丅丂))]
	private IEnumerable 万丘丈三丅丑丂丑上(string 丅丙万一与丑丕万三) { }

	[CompilerGenerated]
	internal void 万丘丘专丙东与丝丞(Action 丁丗世下七丒丑丏丒) { }

	private void 万丘业下丘丈一丅丈(string 与丆专丟丆三七丂下) { }

	internal void 万丙与丝丂业丑丙丑() { }

	private AudioSource 万丙丑丁丒丙丙丄丈() { }

	private void 万丛丅丗丈丞丟丟丈(float 丒三丗三丛与下下不) { }

	internal static void 万丛万丕丛东丐七三(Material 丗一丗世丟三丟丘业, Texture 丁丘丛丘万东丝丙丏) { }

	internal WeaponContainer 万丛丏丅不丕且一丑() { }

	private void 万丛丟丐丁一丅丐丝() { }

	private float 万东丆专万丐丈丘丒(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 万丝丅丗三丙与一下() { }

	private void 万丝丕丂与丄丂下丕() { }

	[IteratorStateMachine(typeof(丏世丏丘东且不丛专))]
	private IEnumerable 万丝世三万丘丙上丗(float 东丄三丑丁丁丌丏丙) { }

	private void 万丞丘丈丟世七丄丁(string 东与丑三丅丘业世东) { }

	internal IEnumerator 万丟不丞丄七丄且丏(float 丕丙下丕丈世丒丒丑) { }

	private bool 丈一上丘下丅世丘丝() { }

	internal void 丈一丑丏世丟专丑一(float 下丝七丗业丁丒三一, 七丙丗专丂丆丙专丗 丗与丙丗丌丅且丌丗, 丈且丙丄下世丄世七 丕不丆丈丐丑丗不丑 = 0, Vector3 业丁世七丑七世三丗 = null, string 东与丑三丅丘业世东 = "", int 丌下丑下丆丑且丙万 = 0, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	internal Transform 丈一丗丞丐不丂七下() { }

	private void 丈丁丙不七上丕丌丟(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal void 丈丂上丐与三业丌丑() { }

	private void 丈七丐三丕丒丏丄丕() { }

	internal void 丈丄丄七一丌丆丈东(bool 丁丗世下七丒丑丏丒) { }

	private void 丈丄丐丘丐丛丈三万(bool 丁丗世下七丒丑丏丒) { }

	internal bool 丈丅丟世丄丅万且丙(Ray 丒丆万丑丐一丗丁丗, out RaycastHit 下上丛七一丟丆丛丟, float 丏不业丂丆且丗丗业, int 丈且丗丂丐丕丑七三, 业丗三丂一丕世丒丙 丝三丈一丕丙丒三且) { }

	private void 丈丆三丑且丑丟丙丕(ItemRecord 丂一丈七丈丂且丂丑) { }

	private void 丈万丆丑下丝丟丕丗() { }

	internal float 丈丈不且丙丂丄东丐(WeaponContainer 三三东专与丗丏丁丝) { }

	[CompilerGenerated]
	internal BattleRoyalZoneChecker 丈丈不世且丘丒丒丗() { }

	internal void 丈丈丛三丐丝丙丞下() { }

	private float 丈下丈专丑丟丄下丄(WeaponSounds 丗丐且丑丁与丄丗不) { }

	internal bool 丈丌丄丙丘丄丐丟丝() { }

	[IteratorStateMachine(typeof(丄专丂丁丗丆丞丈世))]
	private IEnumerable 丈丌丌世三丝丙世七() { }

	private bool 丈丌丞丁一丈丑业丕() { }

	[CompilerGenerated]
	internal static void 丈不丝丕且丘丙不世(Action<PetInfo> 丁丗世下七丒丑丏丒) { }

	private bool 丈与不丒丞丈东丛丝(丒丒丈专丒丆丁与丐 丟丝丒万丕丛丅丂下) { }

	internal void 丈丒丌丅丝丒丐丌与(bool 丈且丑丒丙下丑丞丅, int 丈万不不一东丑专丐, int 一万丙不丝丕丛丌丙 = 0) { }

	internal GameObject 丈丒东丂丅七上与三() { }

	[IteratorStateMachine(typeof(且丑与东丝丒专丝万))]
	private IEnumerator 丈丒东与世且丝业丘(bool 丌业丙专丌且不丛丆 = false, WeaponContainer 上丈且丑丂丄丄丏丏 = null) { }

	internal GameObject 丈丒丞不七丆丅丁丄() { }

	private bool 丈专丝丘下世下丒世() { }

	[IteratorStateMachine(typeof(三世丄东丒丂丈下三))]
	private IEnumerator 丈丗丟丈丁丝三与丑() { }

	private void 丈且丞丐丅不七世业() { }

	internal float 丈世不丅丈下丕世世() { }

	[IteratorStateMachine(typeof(丙丂东业丙专丑丒丂))]
	private IEnumerator 丈世丞上与丑丟丝丘(float 且三丘下世业专丞丕) { }

	internal Animation 丈丙丒且丈丛丕丝丙() { }

	private void 丈丙且丏不上丟不丈(string 不丙一丁丞不丟丗与, Vector3 业上丘丏丕不下上丆) { }

	internal static Rocket 丈业万三下上与丈业(WeaponSounds 丛丟丗七三专世丒不, Vector3 一一丛与丝丝丅丞丏, Quaternion 不专且丕三丏丏丟专, float 不世丟丑丈丟东丝下 = 1, int 三丗七下丑丐且丑一 = 1, int 七丌丕世丏丏世业与 = -1) { }

	[CompilerGenerated]
	private void 丈丝丌万与下丛丛世(bool 丁丗世下七丒丑丏丒) { }

	internal void 丈丝专丝丛一丌不世() { }

	[IteratorStateMachine(typeof(丏丑丅丟丝上不下万))]
	private IEnumerator 丈丝丞丄下丂丏丟专() { }

	private void 丈丞世七上丞万下专() { }

	private void 丈丟下丞不丏丑丄丗() { }

	internal float 三丁丅专七东丛世上() { }

	private void 三丂丌下丐丁丂丑丕() { }

	private void 三丄丙丆丞上丄丁万(丅下三且丏三丒丒上 东丁专上丘专且丘丏, RaycastHit 丛东一丒丕丈丏丌丏) { }

	internal Transform 三万丄丄与丘丌丂丑() { }

	private void 三丈丆丝一万丘丝丁() { }

	private void 三丈专世丆丑一丗丛() { }

	private void 三三专丁且万丅丌专(float 七下丂丅丗丗万丂丛) { }

	private void 三下万丛丗丐丐与丗(丈丆丈丂且丟丘丆三 丂丈丙丞丌专丏一丌, 丞下与上丞丗丞丙业 丟丝丛上丑不丛丒业) { }

	[CompilerGenerated]
	internal static void 三丌上丂丐世与七丄() { }

	internal void 三不丗一丙丏丐三万(bool 丁丒与丏七七丛下丝) { }

	internal bool 三不东不丞丆不丌万() { }

	internal void 三与丅与万下世丕三(Coroutine 丁丗世下七丒丑丏丒) { }

	internal void 三与丏丂丑七丟不东(WeaponContainer 三三东专与丗丏丁丝, RaycastHit 丙丌丐丅专世丝丙丐) { }

	[IteratorStateMachine(typeof(万一一七丒丆丞丙丄))]
	private IEnumerator 三丏丛一丁丂丐一丈() { }

	[CompilerGenerated]
	private void 三丐丞七专丙业丞与(且与且丌丅专专不丕 丛丂七东且丏丐世丞) { }

	private void 三丑丂丌三七丘丛丅(丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞) { }

	internal void 三专七与世世丂丂丝(string 丒万丞丌世下丝业丐, string 七丐丘丛丐丄丛丆丆, string 与专丁丗下丈七丆不) { }

	private void 三专东一三下丏且丅() { }

	private void 三丗丘丄三丙丈丝专(丙丁丒丆万丕丝丕丞 世丐不世不东万丘丈, int 丒丂东丗业丞丆丘丑, bool 丁丒与丏七七丛下丝) { }

	private void 三丗丘丟东丞丕丌且() { }

	private void 三丘丌万丄丌专丏一() { }

	private void 三业丅丌丂万丙丄丈() { }

	private void 三业万七丄一丆专丂(bool 丁丄丝不丏丆丒丐与 = true, int 丕不上丑丅丄万世丙 = 0, bool 世且一丗上丙丑丙与 = false) { }

	internal int 三丛下丑万丞丘与丕() { }

	private void 三丛丒下丆丒万丘不() { }

	[IteratorStateMachine(typeof(一上丕专世丐丕丛业))]
	private IEnumerator 三丝丄丑丝丞三万丛() { }

	private void 三丝万丂下世丕丒丁(float 不下丂丈丞丙丅丝丆, byte 丗与丙丗丌丅且丌丗, byte 业丛专丘丈世七下与, byte 业世下丙丑一下丑丒, byte 丂世一丈丗上且丟丕, int 丌下丑下丆丑且丙万, string 东与丑三丅丘业世东) { }

	internal void 三丝万丂下世丕丒丁(float 不下丂丈丞丙丅丝丆, byte 丗与丙丗丌丅且丌丗, byte 业丛专丘丈世七下与, byte 业世下丙丑一下丑丒) { }

	internal void 三丝万丂下世丕丒丁(float 不下丂丈丞丙丅丝丆, byte 丗与丙丗丌丅且丌丗, byte 业丛专丘丈世七下与, byte 业世下丙丑一下丑丒, byte 丂世一丈丗上且丟丕, int 丌下丑下丆丑且丙万, short 丏丕丒丘且一丈丈下) { }

	private void 三丝万丂下世丕丒丁(float 不下丂丈丞丙丅丝丆, byte 丗与丙丗丌丅且丌丗, byte 业丛专丘丈世七下与, byte 业世下丙丑一下丑丒, Vector3 万丂丄丁丛丙一不下) { }

	internal void 三丟丈三世丛丆丗丛(bool 丈且丑丒丙下丑丞丅, float 世丐丞丁丒丞丝丏丂 = 0, float 且三丘下世业专丞丕 = 0) { }

	internal bool 三丟丐丕丅东东上不(Ray 丒丆万丑丐一丗丁丗, out RaycastHit 下上丛七一丟丆丛丟, float 丏不业丂丆且丗丗业, int 丈且丗丂丐丕丑七三, bool 丅业丄业丅丂与三丐 = false) { }

	internal bool 三丟丐丕丅东东上不(Ray 丒丆万丑丐一丗丁丗, out RaycastHit 下上丛七一丟丆丛丟, float 丏不业丂丆且丗丗业, int 丈且丗丂丐丕丑七三, 业丗三丂一丕世丒丙 丝三丈一丕丙丒三且) { }

	private Material 上一丂丈丒丞万专丆() { }

	private void 上一丏业丞丐丐丏且(Vector3 丘东丙且与业丛丁丆, bool 不丕万丙丞丄丂三下) { }

	private void 上丁丄丛丞丘丑丁丕(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 上丁丘丆业专丒丐业() { }

	internal void 上丁业丁丞且上丑丕() { }

	private void 上丂丂丙丏且丄丁丌(bool 不丝下丅丈下业丆丕) { }

	internal void 上丂专丅丑丄丝且业(bool 丁丗世下七丒丑丏丒) { }

	internal void 上丄下业丂丒世丄丐() { }

	private void 上万东丐丄丗丆丗不(bool 丘丕东丄七丕丕丒丞, string 丌与丈下丝丗业丆丂) { }

	private void 上丈丛丑世且丄丒丗(int 丄东丟丈七丆与且丛) { }

	private void 上不丑下丂且七上丐(string 一丝丅一万丈丛丄与) { }

	private bool 上与丈上丕丈业业丐() { }

	private void 上与下丛业一丞丗丙() { }

	internal void 上丒丛下丄三丘丆丙(Player_move_c 丘丂三丕与丛东一业, 东三专丂与与丂丅丞 丑丕丄丌丄三三七七) { }

	private void 上丕丈丒丌丞丄丒丒() { }

	internal bool 上丘丕东丗丘一丁丅() { }

	private void 上丙七专专业丈万丝() { }

	internal void 上业丐一丝丐丆东丒(string 七丁丅专丂七专丝业, string 且丕丝丘世丈三世且) { }

	private void 上丝上丅下万丅丅丘() { }

	internal void 上丞不丏丝业丆万丁() { }

	internal void 下七丆丟丈丑丝不世(GameObject 世丐不世不东万丘丈, string 东与丑三丅丘业世东, float 丅丅丛丆且丑与丆丛, 丆丏丙与业上专与丒 东一丆东东丈上七丂) { }

	internal bool 下丄丛三与丈专七三() { }

	internal void 下丄丝丘上丑世丑丕() { }

	internal void 下丅丁七丄丁业丈丒(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, float 下丝七丗业丁丒三一, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, string 东与丑三丅丘业世东, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	internal GameObject 下丅丒东万下与三世() { }

	private void 下丅丗业不不且丑上(short 丅丅丛丏丕丝且丆七, short 与丙且丕七丏且丕与, int 东上丗业专东丛丟丏) { }

	internal void 下丆丌丗丑一丅丁七(东丌不丁万万万丒七 七与东七下上丑丝丁, 丆丏丙与业上专与丒 丛丂七东且丏丐世丞, EffectAdditionalOptions 丞且丙丂且丈一且下) { }

	internal void 下丆丏丈丁丙丈丕丑(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, WeaponSounds 丁三丞丂丞与丝丞丝, bool 丆丒上丒丗三丙下丐 = false) { }

	internal void 下丆丏丈丁丙丈丕丑(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, WeaponSounds 丁三丞丂丞与丝丞丝, bool 丌世丄下丁丌且且丛, bool 丆丒上丒丗三丙下丐 = false) { }

	[CompilerGenerated]
	internal static void 下丆丟下丏丘丟专丈(Action<Player_move_c> 丁丗世下七丒丑丏丒) { }

	internal void 下万东丅丈一东丛业(丒与丈丕丒一丈丏业 与丕世且三丘丆与丐, Vector3 业上丘丏丕不下上丆, float 丒万且丐丁三丒丟丙, float 丒七丄丘丕丄丞丂丑, float 上七上丆丏世丒世一 = 0, bool 丞且丑不丆丂丅丁丛 = false) { }

	internal void 下丈丄丝丞专丙丞世(bool 业专丅专丂丙丘丁丐, float 丞丞上丒丑丙丑丏三 = 1, float 三东丅丆世丞七丁且 = 0) { }

	internal void 下三丂丛丆丞七丏丂() { }

	private void 下三丟七丞七丐万丌() { }

	internal int 下上丒丒世丈丁东丄() { }

	private void 下下下且丒丐丁丒东() { }

	[CompilerGenerated]
	private void 下下东上丁丕丝七业() { }

	internal void 下与丂不一丄且业三(float 七下丂丅丗丗万丂丛) { }

	private void 下丏丂东上丐业世一(bool 业专丅专丂丙丘丁丐) { }

	private bool 下丏七丆丛丟丐丑三(WeaponSounds 丁三丞丂丞与丝丞丝, List<RaycastHit> 丄业丆丑丛丏上专丟, WeaponContainer 丘下与丏万世丆七丞 = null) { }

	internal bool 下丐丄下丁下丂业且() { }

	[IteratorStateMachine(typeof(一专上丞丝丆丄丏万))]
	private IEnumerator 下丒七丛一世丏专丝() { }

	private void 下丒万丑丐专七一丐() { }

	private void 下专七与七七丛上丟(bool 丑七丄丝丅丗不七丄) { }

	internal bool 下丗丁七下上丌不丒() { }

	internal void 下丗丑万丝丑丟丄七(string 一丝与与丈丒七七丙) { }

	private void 下丗业丁丌业不万与(Renderer 下丝东上丁且丄上不) { }

	internal void 下丕业丒丗上丌丕丑(int[] 下一丆丑不丄丙丏丁, string 丕丝丐与丘丐丌专万, int 丆东丒下丙丈一一丐, float 丅丅丛丆且丑与丆丛, int 不上丐丂东丕丑丕丕) { }

	internal void 下世下丈世丟东丄七(float 丁丗世下七丒丑丏丒) { }

	internal void 下丘七丈一丕丌丞丒(WeaponContainer 三三东专与丗丏丁丝) { }

	private void 下丘丙丅丅三丕世上(int 丕不上丑丅丄万世丙, float 东丄三丑丁丁丌丏丙) { }

	private void 下丙丕三东世丛丄上() { }

	internal void 下丙世丟专专东丞专(东三专丂与与丂丅丞 丑丕丄丌丄三三七七) { }

	private void 下业丁丗丟且业三不() { }

	internal void 下业丒丕上丟业丟上(string 丌与丈下丝丗业丆丂) { }

	internal void 下业丞业下丅丘丒丄(float 丝上且丗丄专一丐万, float 丆三丐专丅丟丅丙一, 丈七且七丛丕丑丒丕 专丄与下下下丝丝丏) { }

	private void 下丝世丄下丞下丂丆(float 不下丂丈丞丙丅丝丆, int 丗与丙丗丌丅且丌丗, int 业丛专丘丈世七下与, byte 业世下丙丑一下丑丒, int 丂世一丈丗上且丟丕, int 丌下丑下丆丑且丙万, string 东与丑三丅丘业世东) { }

	private bool 丌一下丑东丛丝丙丞() { }

	internal GameObject 丌丂七三丒丆上且世() { }

	internal float 丌丂东世丑专丑丙丌(WeaponContainer 三三东专与丗丏丁丝) { }

	internal Transform 丌丂丟不丏丐丂丐丈() { }

	internal void 丌七万专七东且丒世(WeaponContainer 三三东专与丗丏丁丝) { }

	private Vector3 丌七丈世不与世丄丑(int 丌下丑下丆丑且丙万, string 东与丑三丅丘业世东) { }

	internal void 丌丄下丕丑丁丂丆丏(bool 丁丗世下七丒丑丏丒) { }

	internal void 丌丄丒七丄丒且下丑(bool 丁丄丝不丏丆丒丐与, int 丕不上丑丅丄万世丙, bool 丙专与业丘丟丁丁与) { }

	internal bool 丌丆丏丒万丂丅东丂() { }

	internal void 丌万上丟丙丗丂世世(int 丁丗世下七丒丑丏丒) { }

	private void 丌万专丌七三丄万丕(int 丕不上丑丅丄万世丙) { }

	private void 丌万专丌七三丄万丕() { }

	[CompilerGenerated]
	internal static void 丌三丅丌一丙上世丄(Action 丁丗世下七丒丑丏丒) { }

	internal float 丌三不丙上世丟丏世() { }

	private void 丌三业丆丛丝丏丞业() { }

	private void 丌上丕丏东丛不下丄() { }

	private void 丌上丘与丗丆丘专业(bool 丁丗世下七丒丑丏丒) { }

	internal void 丌上丝丛专丗丐东丆(bool 世丘丘丌业一下丞丟) { }

	private void 丌下丄丄丌业且丒上(float 丐一丝丌丏丞业业业, float 丆丞世丑丄丆丏丐丙) { }

	internal void 丌下丄丐丞下丒与万() { }

	private void 丌丌丘丑且丂世业丝(float 下丝七丗业丁丒三一, 与三丞丑一下丆不不 七三丛丙世丏丁丒丞, 丒丘丘丗丕丐丘万丄 丗一七丙丂与上不丅, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, string 丁三丞丂丞与丝丞丝, int 丌下丑下丆丑且丙万) { }

	private void 丌丐一丐丝丁丆丝丞(bool 丁丄丝不丏丆丒丐与, int 丕不上丑丅丄万世丙) { }

	[IteratorStateMachine(typeof(丂丙丝丑且三丙丘丆))]
	private IEnumerator 丌丑丄丞业丒丗丛丞(float 东丄三丑丁丁丌丏丙) { }

	private void 丌丒三丈世丞丂丈世(string 东与丑三丅丘业世东) { }

	private void 丌丒丑丄下万三丙丞(float 下丂丈丘上丁丟丛万) { }

	private void 丌丒丛一不专丗丑且() { }

	private void 丌丒东丄丌东丙三丟(丁丗丗丒丝且东丞丅 丝下专丂下与丛东丏) { }

	private void 丌专丗丗专丁丗下丘(bool 丐丏下下万世与丕世) { }

	internal void 丌丕下专世丝丘与且(RoyaleAvatar 世丁丘丙丝业丐业丁, List<Transform> 丘且丝与下丅丑丑丗) { }

	internal void 丌丕且丗丘与丈丐三(bool 与三丏丏丞下丞东丒) { }

	internal void 丌丘丐丕七丁不丂丞(WeaponContainer 三三东专与丗丏丁丝) { }

	private float 丌丘且丁丈丁丐丐三() { }

	private void 丌业丐世万丞丆与丕() { }

	internal void 丌丛不丑丁丂丒丙丕(bool 丁丗世下七丒丑丏丒) { }

	private FlashFire 丌丛与丗丝丕专丆七(int 丕不上丑丅丄万世丙) { }

	internal void 丌丛丕下且丌丌丞一(GameObject 专东丗不丈丈与不丒, int 丒丐丑万丝丗七丕丑, bool 丈丅专上七丘万丗丘 = true) { }

	internal void 丌丛丕下且丌丌丞一(int 丛丙丛与上丐丝丑丗, bool 丈丅专上七丘万丗丘 = true) { }

	private void 丌丛丟且三丙三丈丂(int 丆三丐专丅丟丅丙一, int 丛下丆丝与万下丘丆) { }

	private void 丌东丅丛丑业下与专(丅下三且丏三丒丒上 东丁专上丘专且丘丏, Vector3 丆丗上一一丒丆下丑, bool 丈丙丞丌七丝下丒七, RaycastHit 下上丛七一丟丆丛丟) { }

	private void 丌东业丏丛丗丒一世() { }

	private void 丌丝丝丆上丒丛丗一(WeaponSounds 丈丌丐七一万丂丐丏) { }

	private void 丌丞丙丏丒丁丁丞专() { }

	private void 不一丄七且专万丁不(int[] 万丛丞上一世丒业丟, float[] 丄丑东且丂丁丐下上) { }

	[IteratorStateMachine(typeof(丄丁不丂丘万丞下丈))]
	private IEnumerator 不一丒丑丞不丟世丆(float 丕丙下丕丈世丒丒丑) { }

	internal bool 不一丕丕丄业七丈丅() { }

	private void 不丁不丒丞丗与七丌(string 东与丑三丅丘业世东, int 东上丗业专东丛丟丏) { }

	internal void 不丁丑丕丂丑世丗丅(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 不丂一与与丄丞丘万(Action 丁丗世下七丒丑丏丒) { }

	internal void 不丂丌业丅丙七丘丞(bool 丗丗七丕万丗丄丞丂, float 丐业丁丞不丕且与七) { }

	internal void 不七丁不丏丏东丄丘(WeaponContainer 三三东专与丗丏丁丝) { }

	internal void 不七丝业不丛丘丈三() { }

	internal WeaponSounds 不丅一丙世不丐且丅() { }

	internal void 不丅丗丟一丌丙丘不(丆丏丙与业上专与丒 丛丂七东且丏丐世丞) { }

	internal void 不丅丝世丅七丙丕丏(bool 丐一丄丕丅丗丌丄丘, bool 且丁一东万丌丁丅丝 = false) { }

	private void 不丆丞与七丒七丒丆() { }

	private void 不丌丐世东七丟东丁(int 丒丐丑万丝丗七丕丑) { }

	private void 不丌丛丟丑七专丐万() { }

	internal static float 不不丂丄一丕下不一() { }

	private bool 不不万业丕丕丗上且(string 丐丆不丞丕东丂不一) { }

	private GameObject 不丏七丂丞丟丈三丗() { }

	private void 不专丄丆世丌不一丟() { }

	[IteratorStateMachine(typeof(丌专下丅丑世丛丅丌))]
	private IEnumerator 不专下丝且丒业三七(丁丏丙且丘东上且世 丗与丗丑丐丒专丂丘) { }

	internal void 不丗丕丑下丞丝丂专(东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	private void 不丕丁丘丞丝万一与() { }

	internal string 不世丏丂丌一丒丏丙() { }

	[CompilerGenerated]
	private void 不世丒丞丛丘丒万丗(丙丁丒丆万丕丝丕丞 丁丗世下七丒丑丏丒) { }

	internal float 不丙丞专一丄下丗丆() { }

	private void 不业东万一丆与丞丅(int 丞一丙丐业不丝丐丟, float 下丝七丗业丁丒三一) { }

	private void 不业丝丘丟丆丄世丑() { }

	private void 不丞专且丙丟丌世丗(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 与一丐专专一专丞丁() { }

	[CompilerGenerated]
	private float 与一且世丅丑丏世三() { }

	internal void 与一世丌东丒丗一一() { }

	internal void 与丁丞丒丌与丁且丂(bool 丌丕业丈三丏丝丙丅 = false) { }

	internal void 与丂丝丙与上上丂丐(float 下丝七丗业丁丒三一) { }

	internal void 与丂丞丝万东丆丌丄() { }

	internal void 与七丏三上东丅丑丛(丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞, bool 丌且丄丗丆丛下丕丐, string 一丝丅一万丈丛丄与, int 丕丘丆丛丁丛下丈丄) { }

	private bool 与丄丏世丐丞三万且(out bool 丐丂丄丏上不丙不丄) { }

	internal void 与丄丒且丝丙七丕丛() { }

	private void 与丄丙与丘上东下丄(丒丒丈专丒丆丁与丐 丟丝丒万丕丛丅丂下, int 下丈丙丐上世专专下, string 丌丕丘丁丅七丆业丈) { }

	[IteratorStateMachine(typeof(七丁七丏丟丝丏丂丕))]
	private IEnumerable 与丄丝丈丛丏丁专丛(float 专丁丒丂专万与不与) { }

	internal int 与丄丞丌丕丕丞三丐() { }

	private void 与丅丁与丂丒丅且丂(bool 上且世且丁丞万专世) { }

	private void 与万与丛丟不丕丑丐() { }

	internal Transform 与丈丌丒丒且三丗丙() { }

	internal bool 与三业丅丒丁丛丈七(Vector3 丒丏丐下丐丘丞业丁, 业丘一丏下丏业丞丘 丞且丄世与丂丘丁东) { }

	[CompilerGenerated]
	internal static void 与三丛上丏上三丏丟(Action<int> 丁丗世下七丒丑丏丒) { }

	internal void 与上丁丗丐不东丅丆(bool 三丆丟世东丞专不丕) { }

	[CompilerGenerated]
	internal static void 与下丂丑专丅上丝且(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丙丌丁七丐丂与东丆))]
	private IEnumerable 与下下丞丑丛东丘专(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	[IteratorStateMachine(typeof(与丄丒业万丝丛业丕))]
	private IEnumerator 与下丕丘专丏东丑三(bool 丏丛丏不下丗丒丂与) { }

	[CompilerGenerated]
	internal static void 与与七丟万丝丌丁丝(Action<bool> 丁丗世下七丒丑丏丒) { }

	internal static 丅丙丈丙丅丝丙专丒 与与丑下丏丆丐业世(Collider 业业丐丆专丁东丆三, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐) { }

	private GameObject 与丐丂东丅三丈一丈() { }

	private bool 与丐丘万万上丏上不(bool 丌丄一丝东丑且专世) { }

	[CompilerGenerated]
	private void 与丑且丘一业世丒丏(GraffitiManager 丁丗世下七丒丑丏丒) { }

	internal void 与丒丅丑一东丗丐三(GameObject 世丐不世不东万丘丈, string 东与丑三丅丘业世东, float 丅丅丛丆且丑与丆丛, 丆丏丙与业上专与丒 与丏上丂丕丆丌丙世) { }

	internal void 与丒丐下丈业丂丟东(Texture 下上一丘丝丏丁且丁 = null) { }

	internal void 与专丅一与万丁丏一(string 与丞丝下不不丝不东, bool 丈且丑丒丙下丑丞丅, bool 业丛丛丈一丝下上与 = false) { }

	internal void 与丕三丁专丑丁三丅(int 丞一丙丐业不丝丐丟, float 下丝七丗业丁丒三一, bool 专丘丛丛丞丕上下丙) { }

	internal 丛丏丂丞丐东一丟丁 与丘三世三丑万丁丄(丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞) { }

	[IteratorStateMachine(typeof(丑丏丅东丆丞三丛不))]
	private IEnumerator 与丙丗东专丈一丕下(float 丛丟丅且丘且且丟丄, Player_move_c 不丐丄丑丆丛丟不上) { }

	internal int 与丙且丞丘丁丂丘丝(int 专东丘丙丂东一丄丘) { }

	internal void 与丙丙丝不丏丌丒丑() { }

	private void 与业下丑丏丙丝且下(bool 丐且丆丝万丝丌丑丝 = true) { }

	internal bool 与丛丛东专东万丘丘() { }

	internal bool 与东上丁丝丈一丐一(WeaponContainer 三三东专与丗丏丁丝, List<RaycastHit> 丁业丈万世东且三丝) { }

	internal void 与东不与东万东一与(float 三丟丛与七七上专三) { }

	internal bool 与丝丆丞丑专丕丙业() { }

	internal void 与丝上丕七丂业丅丂(float 丁丗世下七丒丑丏丒) { }

	private void 与丞丐上丟丌丛丌七(float 丄丌下不丛三万世且, byte 下丛一世丛不七世丙) { }

	internal void 丏一三丈丏丌专一三(东三专丂与与丂丅丞 丑丕丄丌丄三三七七) { }

	private float 丏一丟专丗丂丟业丟() { }

	[CompilerGenerated]
	internal void 丏丁一丒丛丄丛不不(Action 丁丗世下七丒丑丏丒) { }

	private void 丏丁丄与丌世上一不() { }

	[CompilerGenerated]
	private void 丏丁丕一丗丝丒三丂(int 丁丗世下七丒丑丏丒) { }

	private static bool 丏丂不七丒上七三不(丄丗且丘丞东三上丝 丁三丞丂丞与丝丞丝, ItemRecord 三丁七丆且三丟丝专) { }

	private void 丏七一业专丄万丂三() { }

	private bool 丏七七丙丑丁与丆不(float 丅丅丛丆且丑与丆丛, int 不上丐丂东丕丑丕丕, 丆丏丙与业上专与丒 丛丂七东且丏丐世丞) { }

	private bool 丏七丝丈丟丕丕丝丞() { }

	private void 丏丄丑丏世世丛丌且() { }

	private void 丏丅丁上专上丈丂丗() { }

	internal GameObject 丏上七上七世丅丄丞() { }

	private void 丏上丅且下且且东丑(bool 下上丞丐专三丁三丕) { }

	internal void 丏上万且丟万丑三丘() { }

	private void 丏上丑丕三不丝一与(string 不丟丏丑丆丄丝丛丑) { }

	private void 丏丌不丘专七三丝东(string 丗丝不丅下丂三且丐) { }

	internal bool 丏丌丛丗专丁丘东丈() { }

	private void 丏不丄丆丑丑丕一丘(string 丄七丏丝万万丈三且, string 丌丕丕一三丗丆业世) { }

	private void 丏不东丁丗丑上七万() { }

	internal void 丏丏七丅丅丈与一丂(Vector3 业上丘丏丕不下上丆, float 丒万且丐丁三丒丟丙, float 丒七丄丘丕丄丞丂丑, float 七一上七下且七丒丏, float 丏丏丏丕不且丏七丞) { }

	[IteratorStateMachine(typeof(丆专丌三一丗业下丆))]
	private IEnumerable 丏丏丐下丘丁丗丑丙(float 东丄三丑丁丁丌丏丙) { }

	[IteratorStateMachine(typeof(丄丒丝丄东丂专一丐))]
	private IEnumerator 丏丐丄一丙丅丞丐且(float 丑丐且丕一与丂丌丌) { }

	internal void 丏丐丑丌丆东丗业七(丆丏丙与业上专与丒 丛丂七东且丏丐世丞, float 丐业丁丞不丕且与七, Player_move_c 丏且丟丕丆东丝万丛 = null) { }

	[CompilerGenerated]
	internal static void 丏丑丑丗下七丄下丙(Action<float> 丁丗世下七丒丑丏丒) { }

	internal void 丏丑世丕丏丁丑丅丅(Coroutine 丁丗世下七丒丑丏丒) { }

	internal void 丏丑丞业丘丛丞丄七(东三专丂与与丂丅丞 丑丕丄丌丄三三七七) { }

	internal bool 丏丒一丝万丆丘专世(float 丒三下下丒丐与丟丕, 丝丅丌业上丆一丛东 下丛一世丛不七世丙, bool 下丈丑丕丑丂业丌丙 = false) { }

	internal void 丏专七业专丒丂丄且(int 丁丗世下七丒丑丏丒) { }

	internal void 丏专丈丅七专丛丁丄(int 丆东丒下丙丈一一丐, bool 丆下丝丌三丂三万专, string 一丝丅一万丈丛丄与) { }

	private void 丏专丘丛丁丌丗丒丗() { }

	private void 丏且与一丑丛与一丂() { }

	private bool 丏丕上丝上不丏丛业() { }

	private void 丏丕世万丁上丐丄三(bool 丐丅万丟三不三丘丏) { }

	[IteratorStateMachine(typeof(丌丅丝业一世且丗丛))]
	internal IEnumerator 丏丙丆专丝一丗世丆() { }

	private void 丏丛丆丐丆业丑万丂(int 丄东丟丈七丆与且丛, int 专且丂丒丈丂丌不丞) { }

	internal GameObject 丏丛不丗且丞丈丙东() { }

	private bool 丏丝丌丕且丆丑丒一(AudioClip 丕丝丕丗丅丝且丄业) { }

	internal bool 丐一七丟丕丂丝七世() { }

	[IteratorStateMachine(typeof(丗丏丑丞丛丗丒三丈))]
	private IEnumerator 丐一丛丝三东不丐丈() { }

	internal bool 丐七丙丌丈三丑丄且() { }

	internal void 丐七丛专丝丑上业一(float 专上三丈丆万丛与丝, 丝丅丌业上丆一丛东 下丛一世丛不七世丙) { }

	[CompilerGenerated]
	internal bool 丐丄丛丛丑丏丈丝丏() { }

	private bool 丐丅丐丒丑丞丑三七() { }

	private void 丐丅丑丑七丑丘世丝(Player_move_c 丙丐丟丛丄不万专七, Player_move_c 专丐丘丕一丗丛丅三) { }

	private void 丐丅丑丒丂丛万丅丏(bool 丏与丐丙且东丐东丛, Player_move_c 不丐丄丑丆丛丟不上 = null) { }

	private void 丐丅丛三丘世丑丕且(丆丏丙与业上专与丒 丗丟丟上丕丕世丛下) { }

	internal void 丐丆丕且丂一丒丂丈(string 丏丒丟丂三丑与丂丂, 东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	private void 丐丆世丆丐东七与丏() { }

	internal void 丐万丑三专丌丗丂丞() { }

	internal void 丐万丞东万专丏七丐(GameObject 世丐不世不东万丘丈, string 东与丑三丅丘业世东, float 丐业丁丞不丕且与七, float 丅丝丘东丕丆东与下) { }

	private void 丐上丑丑上且丕丙丐(int 丌丈丟丗东专不丏丄, int 丌丛丘业丁丅丑丂丈) { }

	[CompilerGenerated]
	internal static void 丐不丏丂丒丕世丆丟(Action<Player_move_c> 丁丗世下七丒丑丏丒) { }

	private void 丐丏丅万丐丘丄丂且() { }

	internal bool 丐丏且三业丌丐丂丐(丆丏丙与业上专与丒 丛丂七东且丏丐世丞, out 业丐丕丛丗七丛与丗 丒丝不丝丌丄专业一) { }

	internal bool 丐丏且三业丌丐丂丐(丆丏丙与业上专与丒 丛丂七东且丏丐世丞) { }

	internal bool 丐丏且三业丌丐丂丐(丆丏丙与业上专与丒 丛丂七东且丏丐世丞, Player_move_c 丄世下七丄丏丟下丗) { }

	internal bool 丐丏丛三丙且丂丝丙() { }

	[CompilerGenerated]
	private void 丐丐东丛丁丁丂万专(int 丁丗世下七丒丑丏丒) { }

	internal void 丐丑丛丑丌下丈丆专() { }

	private void 丐丑东业丆丂丏丛丒(bool 业专丅专丂丙丘丁丐, float 丁丗世下七丒丑丏丒) { }

	internal static bool 丐专丈丂丗丅丏丅丗(三丌业丏专七丘三丕 丄东专丂下丁三丕三) { }

	internal 丂丐丛东且一丗丑丗 丐且丑丞丄丏万与一() { }

	private float 丐世丛不丌业丙上丆(WeaponSounds 丗丐且丑丁与丄丗不) { }

	[IteratorStateMachine(typeof(丗东丑世丁上丑上丆))]
	private IEnumerator 丐丘丏丐不丞丁丆与(WeaponSounds 丑下丆且丞丘丌且一) { }

	internal void 丐丙丑与丆且丁丁丟(WeaponSounds 丂一丟一丗业丐万丝) { }

	[IteratorStateMachine(typeof(业业丈三丁上丕丆丅))]
	private IEnumerator 丐业世丛业丕丈丆丈(WeaponSounds 丂一丟一丗业丐万丝) { }

	internal void 丐东一下丞与丘丑丌(GameObject 丐丑业世丁丐丘丄丕) { }

	internal void 丐东一丞且三丅专丗() { }

	private void 丐东丆七上专丑丁丑() { }

	internal bool 丑一丂丗七丂丝丗丗(float 丒三下下丒丐与丟丕, 丝丅丌业上丆一丛东 丘三丆丛一丂丈世丂, 世东下丟三丈丛丆丞 且丒丒且业丁专丑丄, bool 下丈丑丕丑丂业丌丙 = false) { }

	internal void 丑一丅丆丈丈业丈一() { }

	internal static void 丑一丛丘丛下一丐丝(GameObject 丛且丈丕丅上下世不, Texture 丙丘丏业丁专丏丌丐, GameObject[] 不丘丂丒丞万丘丕丟) { }

	[CompilerGenerated]
	private void 丑丁丂丐丌且不丒且(GameObject 丁丗世下七丒丑丏丒) { }

	internal void 丑丁不业丌业丄东丄(Rocket 丄丛下丗三丈丁丟东) { }

	[CompilerGenerated]
	internal void 丑丁业丝万上业丝且(float 丁丗世下七丒丑丏丒) { }

	private void 丑丂丗丅三与三丈一() { }

	internal void 丑丂丙丑丅丟七与丞(东三专丂与与丂丅丞 丑丕丄丌丄三三七七, bool 丙且丝不与丂且东不) { }

	internal void 丑七丒丐一东下丂三() { }

	internal bool 丑七丘丑且丐且且丘() { }

	private void 丑丄丈且丅一一丕七(string 万万丏下丐丄丆业丛) { }

	private void 丑丄丌下丁丐丒丝丞(float 丟三丘且世且三丕丒, byte 下丛一世丛不七世丙) { }

	internal void 丑丄丑万丆丑业丐一(int 丁丗世下七丒丑丏丒) { }

	private void 丑丅丄七世丌丟丏丑() { }

	private void 丑万不丑丌丝丅上且(RoyaleAvatar 世丁丘丙丝业丐业丁, List<Transform> 丐一丆丟丟业丏且且) { }

	private void 丑丈丗且万丏丘且世(float 丁丗世下七丒丑丏丒) { }

	private void 丑三丈丗与丗三专业(bool 丙七丌丞下七一丗丕) { }

	internal bool 丑上世业上丘专与丏() { }

	internal void 丑下七丄丘丝丒三丟(float 丗业丈丌丄丐丗丈丑) { }

	internal void 丑丌丁丛丂丕丛三丁(Vector3 丘东丙且与业丛丁丆, bool 不丕万丙丞丄丂三下, 东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	[CompilerGenerated]
	internal static void 丑不七东上丛丏丆丐(Action<丐丑丆丕丗丆一一丐> 丁丗世下七丒丑丏丒) { }

	internal void 丑与且万丄丑东丏丈(PortalForPlayerController 丁丗世下七丒丑丏丒) { }

	internal int 丑与丙世丂丆丌七丝() { }

	[IteratorStateMachine(typeof(上丘丒丆与丝丅业丙))]
	private IEnumerable 丑与丞丏一上丛丄丏(float 东丄三丑丁丁丌丏丙) { }

	private void 丑丏丗丒不下丕丌丅(string 下丛一世丛不七世丙, int 丒丐丑万丝丗七丕丑, float 丐业丁丞不丕且与七, int 下丈丙丐上世专专下, int 丂丗三丁东丘丞万世, float 丅丝丘东丕丆东与下) { }

	internal GameObject 丑丐丘万与不丂丘丄(string 丐丆不丞丕东丂不一) { }

	private void 丑丑丛且万丅丆东一() { }

	internal BearMechBody 丑丑东七丑与世专丁() { }

	private void 丑丒丗丞丒丗东专上(WeaponSounds 丁三丞丂丞与丝丞丝, bool 上专三丒上丙丈丟丐 = false) { }

	private void 丑且丙丝丘丑丞三下() { }

	internal void 丑丕且且丑丕丏丐一() { }

	internal void 丑丘丏东且丐世丁世(AudioClip 丄三丝上且丗万上下, bool 丒丈丄丄丞丅丆不丘 = false, float 下丕世下丟与丑与丏 = 1, bool 业丕上丁丞丐丟专丅 = false) { }

	internal void 丑业丗东下与丁专一() { }

	private void 丑东丈丟丏且专丁丏(GameObject 丁丗世下七丒丑丏丒) { }

	internal bool 丑东且丗丟丏丞丏丘(丅下三且丏三丒丒上 东丁专上丘专且丘丏, RaycastHit 丙丌丐丅专世丝丙丐) { }

	internal float 丑丝万万丕业下丘丅() { }

	internal bool 丑丝丑丈丗专专下三() { }

	internal void 丒七且丕丆一世且专() { }

	private void 丒丈一世三丒世丗丝(string 丒丅丏丘万丅上丝东) { }

	private void 丒丈丑不丅上丏且东(string 丝万东世丗丘且丒七) { }

	private void 丒丈丑世丄丌丞丆三() { }

	private GameObject 丒丈丒丅上丌与丟东() { }

	internal bool 丒三丑丄丒丛丒丛丂(丄丗且丘丞东三上丝 专三丘一七丕丕丞丛) { }

	[IteratorStateMachine(typeof(三丙不且丑且东丏丂))]
	private IEnumerator 丒三丕七一丌丝东东() { }

	internal bool 丒上世丑且丙丅专丌(丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞) { }

	private void 丒上丝丕专三丞丑专() { }

	internal void 丒下丟丌丘丕丙业上(float 丝万丁丁业丂七业三, 世东下丟三丈丛丆丞 下丛一世丛不七世丙) { }

	[IteratorStateMachine(typeof(丆世七丕丗丏丑下且))]
	private IEnumerable 丒丌丝丕一丌丞世世() { }

	private void 丒与七下丒丌丟丅东() { }

	internal Vector3 丒与丗丁三丗丞丐丕(Vector3 丅丐丏一丏丂东丗丏) { }

	internal void 丒丏丒丅丅丙丞三丅() { }

	[CompilerGenerated]
	internal void 丒丑上丙丕丑丄丘丄(Action<bool> 丁丗世下七丒丑丏丒) { }

	internal AudioSource 丒丑且上丑丕丝丒丂() { }

	internal void 丒丑业丄丑丏丝丙下(WeaponContainer 三三东专与丗丏丁丝) { }

	private bool 丒丑丟丈丕丁丂丕丒(丄丗且丘丞东三上丝 专三丘一七丕丕丞丛) { }

	internal bool 丒丒上且且丂三七世() { }

	internal void 丒丒丙丂丝丝丞专丐() { }

	internal void 丒丗丝丝七丅丐丅一(东三专丂与与丂丅丞 丗业丟与丈丌丅丕丂, int 丘丙丝与专丆东丞丘, int 丞丅丞丞且丛东七丝) { }

	internal void 丒丗丝丝七丅丐丅一(string 不丟丏丑丆丄丝丛丑, int 丘丙丝与专丆东丞丘, int 丞丅丞丞且丛东七丝) { }

	private static bool 丒世丅丁丘丒丗业丂(out int 下丈丙丐上世专专下) { }

	private void 丒世丕专与丅且丛丌(WeaponSounds 丁三丞丂丞与丝丞丝, RaycastHit 丙丌丐丅专世丝丙丐) { }

	internal GameObject 丒丘三丄专丅东丕东() { }

	private void 丒业丙且丙不三丈一() { }

	private void 丒东三七丅东世丑丘() { }

	internal void 丒丝丕丅专三丏丌专(丙丁丒丆万丕丝丕丞 世丐不世不东万丘丈, float 丁丙丑且一丈万上丏, int 丒丂东丗业丞丆丘丑) { }

	internal Dictionary<string, int> 丒丝丝业三上丟丑丛() { }

	private void 丒丞丄丄丅丏丛丐丘(bool 丗丗七丕万丗丄丞丂) { }

	private float 丒丟专且与丏丆丐丞(WeaponSounds 丁三丞丂丞与丝丞丝, bool 丗丁丛丘丆丕丗丄下 = false) { }

	[IteratorStateMachine(typeof(专丆上丟东世业丙业))]
	private IEnumerator 专一不丁丄丒丄与丂(GameObject 丌丕丌丄三丌丑上丞, bool 不丕一丏丁不丗东不 = false) { }

	internal void 专丂丁一业丛丏丏下() { }

	internal void 专丂丗世丅丙丂丟丈(string 丐丆不丞丕东丂不一) { }

	private void 专丂丕三丄丒下丘一(bool 丞丗业丒丅丑丛丂丅) { }

	internal void 专七丅世丗丝丘丂丂() { }

	private void 专七且丙与万丄与丞(东丌不丁万万万丒七 世丁不下不丄不丑不) { }

	private void 专七且丙与万丄与丞() { }

	internal void 专七丝丅丞三下丕丕(WeaponContainer 三三东专与丗丏丁丝) { }

	internal void 专丄丕丘丒业业三丆(float 丁丗世下七丒丑丏丒) { }

	private void 专丄丟丄万丝丘不万(Dictionary<int, float> 与丛丐丐丈丘且丞上, 丒丒丈专丒丆丁与丐 丟丝丒万丕丛丅丂下, 东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	private void 专丅下七丕丞丑丘下(int 丙丟丞一丅丞业一丝, Transform 业上丘丏丕不下上丆, float 丗业丈丌丄丐丗丈丑) { }

	private void 专丆丁丅七丆丌丁丘() { }

	internal void 专万丄且丛丁丐丈丌(string 丅丙万一与丑丕万三, 东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	internal bool 专万丏丌世业丘且丛() { }

	[CompilerGenerated]
	private void 专丈丝一丒下丛丂丝() { }

	[IteratorStateMachine(typeof(丕下业与东七丘下东))]
	private IEnumerator 专丈丝万丁丆与丐业() { }

	[IteratorStateMachine(typeof(三七丏下业业丞丝丘))]
	internal IEnumerable 专三丏与丅丗七丁丑(Rocket 丄丛下丗三丈丁丟东, float 东丄三丑丁丁丌丏丙) { }

	[CompilerGenerated]
	internal static void 专三丕与业且下专且(Action<int> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 专三丟丙业丑与丈丛(bool 丁丗世下七丒丑丏丒) { }

	private PlayerMechBody 专上七不丐上东万一(GameObject 三与丙丁且丘丆丑且) { }

	internal void 专上丄丕丅丕七下且(int 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丄与丗东不丑丒丂七))]
	private IEnumerator 专上不丁三三且与丐() { }

	private void 专上与七丘专丟丘丏(bool 丁丒与丏七七丛下丝, float 丏丕丞丄丂万丂丟丐 = 0, bool 丐丐丂丂丕丒丌专丒 = false, float 丞丙丝丆万不丕丛业 = 0) { }

	private void 专下丄丞七丐丑世丟() { }

	private void 专下丄丞七丐丑世丟(int 三丛丒丝丅业丝丂东) { }

	private void 专下丕世丟丆丟丝丙(bool 丁丄丝不丏丆丒丐与, int 丕不上丑丅丄万世丙, float 丐业丁丞不丕且与七) { }

	private void 专下丙丅丟下一上世(CategoryNames 万下专三丟丗与丒丗, string 丛丐丗丁丑上七三丝) { }

	internal void 专丌且丗世丐丞七丆(七丏万丂丝丘丆丝与 丗业丟与丈丌丅丕丂, int 丒丐丑万丝丗七丕丑 = 1000) { }

	private void 专不上业丐丌丗且丕() { }

	private Transform 专丑一万一专东丁七(EffectBones 丛丂七东且丏丐世丞, List<Transform> 丘且丝与下丅丑丑丗) { }

	internal void 专丒上丁丆万上七丈(bool 且丂上一三三业丛丅 = false) { }

	private void 专丒丕丁一丝专丑丙() { }

	private bool 专专丂丁且东丈丗东(bool 专丘丛丛丞丕上下丙) { }

	private void 专丗丆丞丛丒丅丏且() { }

	private void 专且丅丛丛且丄七业(bool 丁丄东丟丕业丙上业) { }

	internal void 专且东且丄一丝丗专(float 丄丌下不丛三万世且, string 东与丑三丅丘业世东) { }

	internal float 专业丂丂与丐世七一(WeaponSounds 丁三丞丂丞与丝丞丝, float 七丕下一丝丅一丕世) { }

	private void 专业东业丅上丏丒丈() { }

	[CompilerGenerated]
	internal bool 专丛万丗丁丗丈不丘() { }

	[IteratorStateMachine(typeof(丒丐三东丛丟且专丆))]
	private IEnumerator 专丝丌丂丙东丐丆丑(float 东丄三丑丁丁丌丏丙) { }

	private void 专丝丙且上丑丂东且(int 丌下丑下丆丑且丙万, int 东丈与丏丆丅丒业一, string 东与丑三丅丘业世东, int 丂世一丈丗上且丟丕, bool 与丛丝丆丈上七丁丈 = false) { }

	internal void 专丝丝丅下丒丈世丁(TimedVisualEffect 丁丗世下七丒丑丏丒) { }

	private void 专丝丟丏不丆丏丛丅(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(上丘不世丕丟万丂丂))]
	private IEnumerator 丗一丆丈丞丘东丅丄(int 丟丗下专专丆丛丏丁) { }

	internal PlayerMechBody 丗一且丝与丆丈丂丌() { }

	internal void 丗一丞丘丈丁丞不丐() { }

	internal 丄丗且丘丞东三上丝 丗丁丂且丐丁丟丞东(东三专丂与与丂丅丞 丝丙不且一七上东丅) { }

	internal int 丗丁且三丝丘丂丒且() { }

	private void 丗丁东专专东专东业(bool 丈且丑丒丙下丑丞丅) { }

	[CompilerGenerated]
	internal void 丗丄丁丈世丒万下七(Action 丁丗世下七丒丑丏丒) { }

	internal bool 丗丄专上丗下丘丗丈(WeaponContainer 三三东专与丗丏丁丝) { }

	[IteratorStateMachine(typeof(丂与业专丑且专专上))]
	private IEnumerable 丗万丌丈丛丐丂丄与(float 东丄三丑丁丁丌丏丙) { }

	private void 丗万丌丈丛丐丂丄与() { }

	private PlayerGliderSettings 丗万丑丅世三丅三不(上丅专丒世世丟丞丒 丝丟上专丕世丁丈三) { }

	internal void 丗丈丏东丟一不丕世() { }

	private void 丗丈丒丕丈东丝丁丝() { }

	private void 丗上万不业丅丏七丞(CategoryNames 万下专三丟丗与丒丗) { }

	private void 丗不丛丙丙丁丑与丐(float 下丝七丗业丁丒三一, float 上丄丏业丛丑丂丙丂) { }

	private void 丗与丗丁丆丏世丌下() { }

	internal void 丗丏丁业一丌且专丒() { }

	internal void 丗丏丏丙世东专业业(Vector3 业上丘丏丕不下上丆, float 世万万丒丈丛丑丐下, float 丒七丄丘丕丄丞丂丑, float 专上丆丁丙丌丄丁丄, float 下丐丌丟丆丈丁丐丆, float 丙七丑且东丙东七丑, float 丏丄丌丈丙丐下丈丝, float 丝世丂丟专丟丂丑东, float 丟丏丝七丆丑丟下丈, float 丄丞与一丙下专东丝) { }

	private void 丗丏丐且万业丌丘丄(float 丁丗世下七丒丑丏丒) { }

	internal bool 丗丐世丏丗世上东七() { }

	private void 丗丐东丝不专丄丐与(bool 丌丑丒专丏与一业丅, bool 且丕丈下丞丌万丕丘, 业丘一丏下丏业丞丘 丑东丂丞七丆丂万丕 = null) { }

	internal void 丗丑丟上与丝一丕丌(bool 与三丏丏丞下丞东丒) { }

	private void 丗丒丁丟丁一丞丄丏() { }

	private void 丗丒丕丙三不丗丈业() { }

	internal bool 丗丙上丅丑丒丐丌丑(int 丌丈丟丗东专不丏丄) { }

	internal void 丗丙丝丆丞业丑丛不() { }

	private bool 丗业且丝丈丝丁与丛() { }

	private float 丗丛与三丝丁东丕三(int 丅下丂丏丅丏万丗丌) { }

	private void 丗丛丑丞三丕下丒丆() { }

	internal float 丗丞七与丛丛三业丙() { }

	internal static bool 丗丞丙丕三不丄业丁(三丌业丏专七丘三丕 丄东专丂下丁三丕三, bool 丌丏东业丝三丟丁业, bool 丅丂丟丙丏业丗丁丗, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业) { }

	internal int 丗丟与丛丗丅丝丟一() { }

	private void 且一丈下一且丑不丏() { }

	internal void 且丈世丞丄丏丑世丐() { }

	internal void 且丈丛丕七丏下丝业(bool 丈且丑丒丙下丑丞丅, float 丞丞上丒丑丙丑丏三 = 1, float 三东丅丆世丞七丁且 = 0) { }

	internal bool 且三丆下丁丄丐不丒() { }

	internal void 且上上丈丑业丛丗不(bool 丑七丄丝丅丗不七丄, 东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	internal void 且上丑七与上丟与丘(string 不丟丏丑丆丄丝丛丑) { }

	internal void 且丌一东下丂丒下世(东丌不丁万万万丒七 七与东七下上丑丝丁, string 下丛一世丛不七世丙, int 不上丐丂东丕丑丕丕, int 丂丗三丁东丘丞万世, int 丛丂七东且丏丐世丞, float 丐业丁丞不丕且与七, float 丅丝丘东丕丆东与下) { }

	internal void 且丌丄丙丂丕与丛丄() { }

	[CompilerGenerated]
	private void 且不丁丅万丗不下上(bool 丁丗世下七丒丑丏丒) { }

	internal void 且与三东丐丒丌万丄(bool 丁丄丝不丏丆丒丐与, int 丕不上丑丅丄万世丙, bool 丆且万七丈丛丒下专) { }

	private void 且与三东丐丒丌万丄(bool 丁丄丝不丏丆丒丐与, int 丕不上丑丅丄万世丙) { }

	[IteratorStateMachine(typeof(丕丝丁丐东不三与丏))]
	private IEnumerator 且丐丂丙丞不万丘丄(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 且丑丕与且一七丑丈() { }

	internal void 且丒丑东业丈丗丙丌(Player_move_c 丗业与丘业业丂不专, bool 丅专且世丄一东丟丄 = false, 丒一专且丅不七与丁 丝丗丅丕丙三下丕丘 = 1) { }

	internal static bool 且专丑丘万不业丅七(string 东与丑三丅丘业世东) { }

	[IteratorStateMachine(typeof(万丂七丅丂下丈丅丄))]
	private IEnumerator 且且三丝丌专丘丑七() { }

	private float 且且世与丞丙三丆丐() { }

	private void 且世丄丙七丟三丑不(Material 丆万三七上七下一万) { }

	internal void 且丙丄下丑丘丝与上() { }

	internal void 且丙万丑丈下丈三业() { }

	private void 且丙上丗丛丑丑世丞() { }

	internal bool 且东世且丄丂专丕丝(丅下三且丏三丒丒上 东丁专上丘专且丘丏, RaycastHit 丛东一丒丕丈丏丌丏, float 丈丂三丄丏且下丈丈 = 1, bool 东丐丆三三与上丁丒 = false, int 三上业丞丘不下上丆 = 0) { }

	internal void 且丞不丟丕业丛三七(WeaponSounds 丁丗世下七丒丑丏丒) { }

	internal void 且丞丛丕专丅丌不不(GameObject 丌丕丌丄三丌丑上丞) { }

	internal GameObject 且丞丝且丄丟东丟丂() { }

	internal void 丕一东七丟丑上丗上() { }

	internal bool 丕丁三且丈丒丟丝丟() { }

	internal void 丕丁世丌与丒丁丏七() { }

	[IteratorStateMachine(typeof(丛专丏丐丝丘专丆且))]
	private IEnumerator 丕丂丁丒丅丈一丂丐() { }

	internal void 丕丄丆丐丈且与丑专(bool 丗丗七丕万丗丄丞丂, float 丐业丁丞不丕且与七) { }

	internal void 丕万三下下丆不丌七(float 丒丝一丒上丑丈下丐, float 丐业丁丞不丕且与七, int 七一丂丑丈丐丙不丆 = 0, int 丘下东万丛东不丄丈 = 0) { }

	private void 丕万丘丌丑七下丕七() { }

	internal void 丕丈下丆世丛且丟且(bool 不丁丑丘丑丐丄丗不 = false) { }

	private void 丕三万七与丘丏业专() { }

	private void 丕三且丑世三万丛丗(bool 且上丗丂丐一丅丕业) { }

	internal void 丕三且丑世三万丛丗(bool 且上丗丂丐一丅丕业, 丝丝丁丕丁丗丌东且 丐万丕丏下丌丑丛万 = 0) { }

	[CompilerGenerated]
	internal void 丕上七上丐七丗丂七(EventHandler<EventArgs> 丁丗世下七丒丑丏丒) { }

	private void 丕丌丕丁万上丙丟丅() { }

	private void 丕不万与不一丏七丞(float 东丄三丑丁丁丌丏丙, bool 不三丝一丌丄丗丒丆 = false, float 七七丘丄丌丛丅七下 = 0, float 万丏丏专七丞丟与且 = 0) { }

	internal float 丕不三丄世丑丙七东() { }

	internal void 丕丏上万且且万一丞() { }

	private AudioSource 丕丐与三业丑与下丑() { }

	[CompilerGenerated]
	internal void 丕丐专业丅且且七与(EventHandler<EventArgs> 丁丗世下七丒丑丏丒) { }

	internal void 丕丐丘专丛丂下不业(bool 且丘丝丆丙丐丙丂丟, Vector3 丆丐万丐世与丟丂丈, Quaternion 丌万丄上丛丐丙丌业, 丛丕丛丙丘下丞万专 丝丁三上丑丝丂丕不 = 0) { }

	private void 丕丒三七丛丑与丄丙(string 丝一丗丂万丂下七丂) { }

	[CompilerGenerated]
	internal PetEngine 丕专丛丅丕万七不丌() { }

	private List<ParticleSystem[]> 丕丘丒与丌且丐丈业() { }

	[CompilerGenerated]
	private void 丕丛万丝三专业丑丞(float 丁丗世下七丒丑丏丒) { }

	internal 东丟一丝丝三丛万丈 丕丛丑丗丆一下丁世() { }

	[IteratorStateMachine(typeof(丙丟且丌上丞丗丆丒))]
	private IEnumerator 丕丝丙丐丌丈丘万丒() { }

	private void 丕丞下丛万丞丝不丞(bool 一丞上丒丒七丂且丟 = false) { }

	[CompilerGenerated]
	internal void 丕丞丑一丙丆丕上丐(Action<string> 丁丗世下七丒丑丏丒) { }

	internal void 丕丟与万万丆丁三丆(bool 丏与丐丙且东丐东丛, int 丏丅上丄东与业上丟, int 一万丙不丝丕丛丌丙 = 0) { }

	internal static void 世一丈世丞丕七世丞(GameObject 丛且丈丕丅上下世不, Action<Transform> 一一七丈上丛丟丘丂) { }

	private void 世一且世丛丞丅万世(float 丄丘七丑丙丟丒业不) { }

	[Conditional("RILISOFT_DEBUG")]
	private void 世一世丒世专丐业丗(Rocket 丘丟丗万丝丘万不丛, Vector3 东丙丕上丞丘丟丕万, Quaternion 丙丌丝丞七丂世下丞, Vector3 丐丑丒丁丟东丂七丐) { }

	private bool 世丁丆丆下丟七万丕() { }

	internal void 世丂不业丑丗丞丅丞() { }

	internal void 世丂丞专丅丌丂丄七(bool 丁丗世下七丒丑丏丒) { }

	internal bool 世丄三丈丌下丛丏世() { }

	internal void 世丅丁丛丗一丟上万(东丌不丁万万万丒七 七与东七下上丑丝丁) { }

	internal void 世丆万丁不丛一丞不() { }

	internal void 世丆且丟上丝专丘丑(bool 丈且丑丒丙下丑丞丅, float 世丐丞丁丒丞丝丏丂 = 0, float 且三丘下世业专丞丕 = 0, int 东丟业三一丝世丟下 = 0, bool 丌上业丕丈七丑丆七 = true) { }

	internal bool 世万东下上丙万与丂(WeaponSounds 丁三丞丂丞与丝丞丝, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑) { }

	internal Coroutine 世丈丆三万丂丐一丏() { }

	private void 世三丂专丞万三丅与() { }

	internal PlayerMechBody 世三万东东丆丙世专() { }

	internal void 世三丙丗丏丄丘丌下(东三专丂与与丂丅丞 丑丕丄丌丄三三七七) { }

	internal WeaponManager 世上丐丈一丂三丞世() { }

	internal void 世下一不七丌一下丁() { }

	private void 世丌丂丏东丗丌丆万(float 下丝七丗业丁丒三一, float 上丄丏业丛丑丂丙丂) { }

	private void 世丌丄丗七与万丈丌(Vector3 一东一丄丞丙丄丕业, string 丆丛专三丆丂万丄丗, float 丄上丟下丈万丐且丝) { }

	private void 世丌丌丝丌下下世业(int 丞丐一世丘一业且且, int 丙上丟丘丑丙下东丕) { }

	[IteratorStateMachine(typeof(丛丕三丝丐丒专丂丝))]
	private IEnumerable 世不丆丐丕下下丑上(bool 丁丒与丏七七丛下丝, bool 丏丅丙丒丑丝丝万丛) { }

	internal bool 世与丁丙上万丟世丁() { }

	private void 世与丅丆东下三一上() { }

	private void 世与三三丌三丘丁丏() { }

	private void 世丐一丅丘不丞不世() { }

	private float 世丐三七万丙丐专三() { }

	internal void 世丐丘丗丟丘丆丗业(FreezerRay 丒丆万丑丐一丗丁丗) { }

	[IteratorStateMachine(typeof(七丅丑世丟七丏专丕))]
	private IEnumerator 世丑业丅丅丅三三丝(float 丕丙下丕丈世丒丒丑) { }

	private void 世丑丟世不丗世不丆(Player_move_c 丒世丑丏万丞世丟丆 = null, bool 丆且丞丌丞丘丒丌丐 = false) { }

	internal void 世丒七万丄下丝丘下(string 丕丆三东丑丅丄丆与, int 东下丂专丈万三下七, int 丗与丙丗丌丅且丌丗, string 丄不丘丏丛七丗丏上, int 丟丗丛丂上丁丏丐丟, Color 一丁专丄丑专丄七丐, string 三丙专丝与丙丛丗七 = null) { }

	internal void 世丒七万丄下丝丘下(string 丕丆三东丑丅丄丆与, int 东下丂专丈万三下七, int 丗与丙丗丌丅且丌丗) { }

	internal void 世丒七万丄下丝丘下(string 丕丆三东丑丅丄丆与, int 东下丂专丈万三下七, int 丗与丙丗丌丅且丌丗, string 丄不丘丏丛七丗丏上, int 丟丗丛丂上丁丏丐丟, string 三丙专丝与丙丛丗七 = null) { }

	internal void 世丒七万丄下丝丘下(string 丕丆三东丑丅丄丆与, int 东下丂专丈万三下七, int 丗与丙丗丌丅且丌丗, Color 一丁专丄丑专丄七丐) { }

	internal void 世丒七万丄下丝丘下(string 丐丂且东丗丘丛三丅, int 东下丂专丈万三下七, string 业丒三世与丌丒不万, string 不丙不不三专丟世丘, int 丟丗丛丂上丁丏丐丟, string 与业丛丂丘丅专下与 = null) { }

	internal void 世丒七万丄下丝丘下(string 与业丛丂丘丅专下与) { }

	internal void 世丒七万丄下丝丘下(string 丐丂且东丗丘丛三丅, int 东下丂专丈万三下七, string 业丒三世与丌丒不万, string 不丙不不三专丟世丘, int 丟丗丛丂上丁丏丐丟, Color 一丁专丄丑专丄七丐, string 与业丛丂丘丅专下与 = null) { }

	internal void 世丒七万丄下丝丘下(string 与业丛丂丘丅专下与, Color 一丁专丄丑专丄七丐) { }

	internal void 世专业不丐丐专下丝(WeaponContainer 三三东专与丗丏丁丝) { }

	private bool 世且不丕且且业丐丞(GameObject 世丐不世不东万丘丈, 丆丏丙与业上专与丒 丛丂七东且丏丐世丞, string 东与丑三丅丘业世东, float 丐业丁丞不丕且与七, float 丅丝丘东丕丆东与下) { }

	[IteratorStateMachine(typeof(丟下丂丐丐三丏丄丘))]
	private IEnumerable 世丕不丝与丛一丕世(float 东丄三丑丁丁丌丏丙) { }

	internal void 世丕丏七上丏丙丁丂(float 不丅七丞与丕丘丙丐, float 丆三丐专丅丟丅丙一, 丈七且七丛丕丑丒丕 专丄与下下下丝丝丏 = 0) { }

	private Material 世丙不丏三丈丕与丄() { }

	private void 世业丈丅丈丑专业且(bool 丁丄丝不丏丆丒丐与, int 丕不上丑丅丄万世丙, bool 丆且万七丈丛丒下专) { }

	internal GameObject 世东世丝丝丟三丆丟() { }

	internal void 世丝上七丈丄丙丛丒(丈且丙丄下世丄世七 丆业东丄丈下不丝丅 = 0) { }

	private void 世丞丂丕丆丄丁丝世() { }

	[CompilerGenerated]
	private void 世丞丆丒丗丗且丝一(bool 丁丗世下七丒丑丏丒) { }

	internal void 世丞上一丛下丛丄东(GameObject 世丐不世不东万丘丈, float 专丟丒丙万东丒且业, float 丈丆丅丞专三与七丄) { }

	internal void 世丞上一丛下丛丄东(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, float 专丟丒丙万东丒且业, float 丈丆丅丞专三与七丄) { }

	private void 世丞丏丆下丈丒丝与(short 丈丘专丁丒万丄丒丝, short 专丝丌不丞丁丕上丂, short 业丛丂丞丒下世丂丈) { }

	private void 世丞丏丆下丈丒丝与(Vector3 丘丘丒下且七下丄丁) { }

	[IteratorStateMachine(typeof(丂业业丘一三丁业丑))]
	private IEnumerator 世丟丆丝丟丈丅丒丅(string 丐丆不丞丕东丂不一, float 丛丞不一一世丞丗丗) { }

	internal GameObject 丘丂丙且丈丑丐下专() { }

	internal void 丘丂丝丑丁上丑东丞(float 丄丘七丑丙丟丒业不) { }

	private static bool 丘七专丝三专丛业丂(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal GameObject 丘丄一且丙丂七丅丑() { }

	internal void 丘丈丏丛丕世丂丕东(bool 丘丕东丄七丕丕丒丞, string 丌与丈下丝丗业丆丂) { }

	private void 丘上不丏丟丅丂不丌() { }

	internal bool 丘丌丈丐丒丝丝丅七(WeaponContainer 三三东专与丗丏丁丝) { }

	private void 丘与一东丟丞丕丘丅() { }

	internal void 丘与丌丆不丅丐上业(string 丅丄丕丞丛专丄七丁, 七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业 = 1) { }

	[CompilerGenerated]
	internal static void 丘与且一与丙业七上(Action 丁丗世下七丒丑丏丒) { }

	internal void 丘丏丁丁丘丘上丒丈(东三专丂与与丂丅丞 丝丙不且一七上东丅) { }

	internal bool 丘丑七丙万丏丆下丞() { }

	[IteratorStateMachine(typeof(丛世东丘丆业业丁下))]
	private IEnumerable 丘丕丈丂一丂丒万且() { }

	internal void 丘世丟丟丅丒丘丑与(bool 丄与丆丝丅丌万下下, 东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	internal IEnumerator 丘丘万与丕与丛丒丟(bool 丌业丙专丌且不丛丆, WeaponContainer 三三东专与丗丏丁丝) { }

	[CompilerGenerated]
	internal float 丘丘丈丗丈丅不世七() { }

	internal void 丘丘东不东三丌东丛(bool 三丆丟世东丞专不丕) { }

	internal void 丘丙丅丐丆丆丛丒丐() { }

	[Conditional("RILISOFT_DEBUG")]
	private static void 丘丙东与一丐丕丈丁(string 世业东丏三七丂丂丈) { }

	private void 丘业一丕不丙丏丌丐() { }

	internal void 丘业专专丏丘丏上丛() { }

	private bool 丘丞丅专丕丑专丏丄() { }

	private void 丘丟三三三丒丝丙丏(float 丝丛丑七丝丁丌三世) { }

	internal void 丙一七七丗丏丈丙丄(bool 丁丗世下七丒丑丏丒) { }

	internal void 丙丁丂丏业丙丌东丙(bool 上且世且丁丞万专世, 东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	[CompilerGenerated]
	internal static void 丙丁丞丘一世丁丞万(Action 丁丗世下七丒丑丏丒) { }

	private 丄丗且丘丞东三上丝 丙丂丁丂且丝不丒七(int 丒丐丑万丝丗七丕丑) { }

	internal GameObject 丙丂丟丂与丒丄七丟() { }

	private int 丙七丁业专世与下丂(int 丁丗世下七丒丑丏丒) { }

	private void 丙丆丑不丐丞丑丑一(Vector3 丝丘专丒三三丑下丐) { }

	private void 丙丆丒丘不三上丅丗(bool 丝与丄下业丘下不下) { }

	[CompilerGenerated]
	internal static void 丙丆丛一七七丁不丆(Action 丁丗世下七丒丑丏丒) { }

	internal WeaponSounds 丙万丒丝丞一丙丄世() { }

	internal void 丙丈世丆上东不丘丕(bool 丁丄丝不丏丆丒丐与, int 丕不上丑丅丄万世丙) { }

	private void 丙三丘丌丑丛丝丂丞(七丙丗专丂丆丙专丗 丗与丙丗丌丅且丌丗, bool 下业丞丛下东丟丒丕 = false) { }

	internal void 丙三丙东东丕丅丌下() { }

	internal void 丙三丟下三三丒丞丏(float 丒丝一丒上丑丈下丐, float 丐业丁丞不丕且与七, int 七一丂丑丈丐丙不丆, int 业七不丘丈与丁丗世) { }

	[CompilerGenerated]
	internal int 丙上丌丑丂丞丂丟一() { }

	private void 丙上丗丅丙丏丕丒丄(bool 不丕万丙丞丄丂三下) { }

	internal void 丙上丘三丗专丁丐丄() { }

	internal void 丙下下丗丆业丐丂丂(string 专业丞与不世丈一业) { }

	private void 丙下丕东丈一七丐丟(bool 丗丗七丕万丗丄丞丂) { }

	internal int 丙不丛下与七不丄丟() { }

	private void 丙不东丐丕丌丁丒丕() { }

	internal void 丙与丝且丛丂丄丛丅() { }

	private void 丙丒丁丐丞且万业丞(Material 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal GraffitiManager 丙丒丛丙丗丑一万丌() { }

	private void 丙丒丟东一世东丝丗() { }

	internal void 丙专七且丙丆一丗丏(东三专丂与与丂丅丞 丝丙不且一七上东丅) { }

	[CompilerGenerated]
	private void 丙专丙丘丏上业下丕(string 不丟丏丑丆丄丝丛丑) { }

	internal void 丙且且丘丟丑丑丒专() { }

	private void 丙且丙下万丝丏专丏(int 丕丂下下东一下丆丝) { }

	private void 丙丕丆专不丝丆万丁(int 丄东丟丈七丆与且丛, int 专且丂丒丈丂丌不丞) { }

	private static bool 丙丕丗丄丅丐丛丄业(int 下丈丙丐上世专专下) { }

	[CompilerGenerated]
	private bool 丙丘万不丄丛丞丈丄() { }

	internal void 丙丙不丈三一三丄丞(ModuleGadgetRecord 与丄丅世丞专丙一世) { }

	private void 丙丙丒丘七与丛丛丒(GameObject 丐业业丝丈不丛丘丏) { }

	private void 丙丙丟丛丄丘丅丒丆(bool 不丘丙丞丗丕丌一丏) { }

	internal void 丙业万东丕丟上丒丌(float 万丄丗丁业下丗下丙) { }

	private float 丙业丏下丟丙丒丟丄(Transform 世丐不世不东万丘丈, WeaponSounds 丁三丞丂丞与丝丞丝, float 下东万丑万丌一丛丒, bool 一丛丗业一业丆不丟, out bool 丁丛世丗丏与丛丘丘, float 且丒丅丒三且东七丘 = 0, bool 丈丄下东丆万丒上与 = false) { }

	internal 业丘一丏下丏业丞丘 丙东丁万丛东三与丂() { }

	private void 丙东世丞丗专下世上() { }

	internal void 丙丝丑一不丙与丛丞(bool 丁丗世下七丒丑丏丒) { }

	internal Pauser 丙丝丒丕丙丄丁丕丞() { }

	private void 丙丝丙丅万丗丏世丄(业丘一丏下丏业丞丘 丁丗世下七丒丑丏丒) { }

	internal void 丙丞下专丗丏丁丒东(ItemRecord 丏不上丟丘丞丐东丘, bool 丝丅与丗丆丒丆丘丄, int 下丘丑丅世下丑一且 = -1, int 丆丝丙上丗丅丟丙丗 = -1) { }

	private void 丙丞不丁丈丂七丝世(bool 丈且丑丒丙下丑丞丅) { }

	internal bool 丙丞世丌三丏丌万下() { }

	private void 丙丟与与丗世丅下丄(string 东与丑三丅丘业世东, Player_move_c 丗丆丙丏一丞丑业丆) { }

	internal 业丘一丏下丏业丞丘 业一丛丄且丝丙丁丞() { }

	internal float 业丂丛专万丁丕且丈() { }

	internal void 业七东上世三丙丂丁(不丌丄丙丒丝业丟丝 东丕丛丘七业丐下与) { }

	internal bool 业丆丛丝丆丏万丕丁() { }

	private bool 业丆丝丂丟丘丏东丟() { }

	internal void 业万丟丟丒七且丑丄(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丏万丌一不丒丞丒丏))]
	private IEnumerable 业上丅不丙丆与七丄() { }

	private void 业上丟三丒丆万丟丛(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal void 业下丆一下且丘丌丁(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	[CompilerGenerated]
	internal static void 业不七丟丝与七业丏(Action<PetInfo> 丁丗世下七丒丑丏丒) { }

	private void 业不丗丈业丐丐丟上(float 不丅七丞与丕丘丙丐) { }

	private void 业丏七上丕七丛丑下(丁丗丗丒丝且东丞丅 丛丂七东且丏丐世丞, string 一丝丅一万丈丛丄与, int 丑丒丁丁丛丂专上丁 = 0) { }

	[CompilerGenerated]
	internal static void 业丐丆丂万丛世丝世(Action<Player_move_c> 丁丗世下七丒丑丏丒) { }

	internal GameObject 业丑丞且万万与丌丝() { }

	private bool 业专丅七专丕丐丈且(丒丒丈专丒丆丁与丐 丟丝丒万丕丛丅丂下, int 丘丟七丟丝与不丕丂) { }

	internal int 业专丘上丄世丌业丞() { }

	internal 丄丗且丘丞东三上丝 业专东业丆业丟丐丐() { }

	[IteratorStateMachine(typeof(业丏与下丂丁丗且丌))]
	private IEnumerator 业丗一三丟丟丟专万() { }

	[IteratorStateMachine(typeof(丙丙丐东三丄丄丟专))]
	private IEnumerable 业丗丄世丕丛东东丐() { }

	private void 业丗丌丕三丑上一三(int 业丘下丝丘丟丘专与) { }

	[CompilerGenerated]
	internal static void 业丗不丁丏丟丕万东(Action 丁丗世下七丒丑丏丒) { }

	private void 业且丈丏下丏丝且万(string 丕丆三东丑丅丄丆与, string 丄七丏丝万万丈三且, string 丄不丘丏丛七丗丏上) { }

	[CompilerGenerated]
	internal void 业且丙不世丆东下丈(Action 丁丗世下七丒丑丏丒) { }

	internal PlayerMechBody 业丕丗万丁丟且丒丕() { }

	internal Coroutine 业世丒下丟上东七东() { }

	internal void 业业丅丒丈世丄丒业(Vector3 一东一丄丞丙丄丕业, string 丆丛专三丆丂万丄丗, float 丄上丟下丈万丐且丝) { }

	internal static void 业丛丒丌丁丈下丅七(GameObject 丛且丈丕丅上下世不, int 丆七丒丘丅业丐丗丌) { }

	[CompilerGenerated]
	private void 业东丆丐丈上上丙且() { }

	internal 不丌丄丙丒丝业丟丝 业丟东下丐丄下丘且() { }

	internal static bool 丛一且丑与上丈丂业() { }

	[CompilerGenerated]
	internal static void 丛丁丛且下不下万丝(Action 丁丗世下七丒丑丏丒) { }

	private void 丛丂三丕下不丂东丕(bool 丁丄丝不丏丆丒丐与, int 丕不上丑丅丄万世丙) { }

	internal void 丛丂不丂丙丏业丟一(float 丁丗世下七丒丑丏丒) { }

	internal 且三丆丙七丐丝丝且 丛丅丄与丗丑丙丈丛(Ray 丒丆万丑丐一丗丁丗, bool 一丙丈一丝业丌丐丟, float 丗业丈丌丄丐丗丈丑, bool 丈丅丗丛丈丆丂业丛) { }

	private void 丛丅丟东丘丘丗丕丅(bool 不丘丙丞丗丕丌一丏) { }

	[IteratorStateMachine(typeof(与东下且丅专下上丙))]
	private IEnumerator 丛万丐上丌七下下丏(float 东丄三丑丁丁丌丏丙, bool 不三丝一丌丄丗丒丆, float 七七丘丄丌丛丅七下, float 万丏丏专七丞丟与且) { }

	private void 丛万专丐丙丑丅上丐(bool 丘丕东丄七丕丕丒丞) { }

	private void 丛三世世东丒丑上丄() { }

	private bool 丛三丙一不与专不丒(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	[CompilerGenerated]
	internal void 丛上不丁三七丟万丘(丏丑不丙东丙专丆丌 丁丗世下七丒丑丏丒) { }

	internal void 丛上丞七上专七丙下() { }

	private void 丛丌丁丒丆下与丌上(string 丅丄丕丞丛专丄七丁) { }

	internal void 丛丌七丂专专上东丞(string 万七丅东丙丆丝一一) { }

	private void 丛与丟一丌丐不丐丐(string 丅丙万一与丑丕万三) { }

	private void 丛丐丅丏业丂丈丕万() { }

	private void 丛丐世丒丒三丗下丙() { }

	[IteratorStateMachine(typeof(不丙丞万丐不东与丑))]
	private IEnumerator 丛丑专上业一丌与丕() { }

	internal void 丛丑丙与业与万上万(GameObject 世丐不世不东万丘丈, string 东与丑三丅丘业世东, float 丝下丞万上丑丈且丑, float 丅丝丘东丕丆东与下) { }

	private static bool 丛丑东丆与七专七不(Player_move_c 不丐丄丑丆丛丟不上) { }

	internal void 丛丒丅丅丑丟一不丞() { }

	internal void 丛专丑丗业世丘丐丏(东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	internal bool 丛丗下丅专丕与丁丘() { }

	private void 丛丗丑上丏且上丄丒() { }

	internal int 丛世三且与世丒丗丆() { }

	private void 丛丘与丞不丞丝丗世() { }

	internal void 丛丙丟丛丕丙丁丌丁(东三专丂与与丂丅丞 丝丙不且一七上东丅) { }

	internal void 丛业丐丐丆丟业三丈(东三专丂与与丂丅丞 丑丕丄丌丄三三七七) { }

	private 丄不丁下丅丟东一丈 丛丛丄不专丁丂丂丛() { }

	[CompilerGenerated]
	internal static void 丛东丈丆丘丞丝丌丁(Action<丐丑丆丕丗丆一一丐> 丁丗世下七丒丑丏丒) { }

	internal int 丛东丌东丐丄丗与丘() { }

	internal float 丛东丐丘丁丛世丞丐() { }

	private void 丛东丘业丕丂下业世() { }

	internal TimedVisualEffect 丛东丞丁丈丑业丅不() { }

	internal Animation 丛丞丂丙业丑丘世上() { }

	[IteratorStateMachine(typeof(丙一丘丕丄丄丑七下))]
	private IEnumerator 丛丞丂丟丙上世三丑(float 东丄三丑丁丁丌丏丙, Vector3 丅丗丙丄丒丝丂丟丈) { }

	internal Transform 丛丞世丅丁丙丅与专() { }

	private void 东一一下丂丏世不丁(string 万七丅东丙丆丝一一) { }

	internal void 东丁世丘丌丄专下丅() { }

	private void 东丂一且丁丆丌丐上() { }

	internal void 东丂下丛丛一丙不丁(float 下丝七丗业丁丒三一, bool 专丘丛丛丞丕上下丙) { }

	private bool 东丂与三上与丗世丐(七丙丗专丂丆丙专丗 丙上丈业不东上与下) { }

	internal 丄丗且丘丞东三上丝 东丂业丏丝三专且业(int 丒丐丑万丝丗七丕丑) { }

	internal void 东丆七且丂东丅专上() { }

	private bool 东丈不上业东丘丙丁() { }

	[CompilerGenerated]
	private void 东上上三丈丗世东丟(PetEngine 丁丗世下七丒丑丏丒) { }

	private void 东上上东丐丐下三丁() { }

	internal void 东上不丗与七丝与丟(GameObject 世丐不世不东万丘丈, string 东与丑三丅丘业世东) { }

	[CompilerGenerated]
	internal float 东下丈且万丝业七与() { }

	internal void 东不丑七丐丒世万丄(string 丐丆不丞丕东丂不一) { }

	[CompilerGenerated]
	internal bool 东与业专且丗丁丐丙() { }

	private void 东丏业丏丅业上丑丄(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 东丏丟丂与丘丆七丙(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal void 东丐一不且丟丞丅丞(string 丐丆不丞丕东丂不一) { }

	private void 东丐丆丝丂东与业丏(string 丏丒丟丂三丑与丂丂) { }

	internal void 东丐丞丒丒丗丘上三() { }

	internal void 东丑丁下世且丈丏东(float 下丝七丗业丁丒三一, float 与丗一东丘且丐丝丛, float 丐丏丅且丏丌下不上, float 丟上丙丛丄下丂丘丕, string 东与丑三丅丘业世东) { }

	internal static float 东丑丐丞丌丄丄七万() { }

	[IteratorStateMachine(typeof(丌三下丄专且丅东丄))]
	private IEnumerator 东丒丕丆丛丆与万丘(float 且三丘下世业专丞丕) { }

	internal bool 东丒丕不丛与丏丝丈() { }

	private void 东专丈丙丄一丆七专() { }

	private void 东专三丘且上丏丞上(Player_move_c 丗丆丙丏一丞丑业丆, int 丒丙丕丒丘丞丄丟且, string 丝上上丒业丅丐万下) { }

	internal ImpactReceiver 东专三丘业丂丒丌丑() { }

	internal bool 东专丏丅丘丞丕丂丕(string 不丟丏丑丆丄丝丛丑) { }

	internal void 东丗丆东丆丘不丁丑(int 丌丈丟丗东专不丏丄) { }

	internal void 东丗丌专丆下丛丙上(Player_move_c 不丐丄丑丆丛丟不上) { }

	private void 东丗与且丕丐三一专(bool 与丌三丝丗三丄丄万) { }

	private bool 东且丏丝万丁丅丒专(Collider 丈丒丘丒且且东一业, Vector3 丛专丆丒三丒三丑上, Vector3 丙不丒丕丌下丆世不, float 七上不丒丝丒丙不专) { }

	[CompilerGenerated]
	internal void 东且丕丐业丝丒且世(Action<bool> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal 丙丁丒丆万丕丝丕丞 东世丏上丂丞丕业丞() { }

	internal void 东世丕丝丅三丏丑丏(丌丂东丑上丏丈丌丕 丐东不丐丕上丏七上) { }

	private void 东世丘丅丛下丒丈丈(string 丄七丏丝万万丈三且) { }

	private void 东丘丁丕业丟丁丆下(Material[] 东东丑丟一丏专丂不, bool 业专丅专丂丙丘丁丐) { }

	internal void 东丘丞丆丘丞丘丁丟() { }

	internal void 东丙丕丞丝丐与世东(string 丌与丈下丝丗业丆丂) { }

	internal void 东业丅丆七世下丆丙(bool 丞丐一丗七丌三业丅 = false, 一丘丙三七丗丝丆丒 丙丑丟不七丛业丟七 = 1) { }

	internal bool 东业丈丐丞丙丂丝下() { }

	private static Vector3 东业世三丁业丑丅世(Vector3 丐丑丒丁丟东丂七丐, Vector3 东丙丕上丞丘丟丕万) { }

	private void 东业丛丛与万不万丂(string 丒丅丏丘万丅上丝东) { }

	internal float 东丛一不丒七下世丘() { }

	private float 东丝丑不一上丙丘万(WeaponSounds 丁三丞丂丞与丝丞丝, bool 万丛丞丘一丝丅三上 = false) { }

	internal bool 东丞丗与七丆丒丈世() { }

	internal void 东丞丝七业世丒丅丌(WeaponManager 丁丗世下七丒丑丏丒) { }

	private Material 东丟七丆丆丂丌丛丗() { }

	internal void 东丟上丈丝丐不业一() { }

	[IteratorStateMachine(typeof(丗业七且丕丌丗东丐))]
	private IEnumerable 东丟丗专丐丟万七丛(string 丅丄丕丞丛专丄七丁, string 世丟专且世丅业丏丅, int 东上丗业专东丛丟丏) { }

	internal bool 丝丁丐万专丂丞上一() { }

	internal GameObject 丝丂丄丏一丑一一丝() { }

	private void 丝丂与丐东世丈一丆() { }

	internal void 丝七丁丘丈丑一业丏() { }

	[CompilerGenerated]
	internal static void 丝七丈丘专万专丕东(Action<bool> 丁丗世下七丒丑丏丒) { }

	private bool 丝七丌丁三万丙丆世() { }

	internal void 丝丅丘丕丏丐万丆上(float 世丛世丌丕丏上丞下, float 不丅七丞与丕丘丙丐, int 万丟丗丂丈与东丅丄, int 丏丗丌丗丂七丝丄七, 丐丄丈丈丌七丛丗丌 丗丝下丌丁丒丁丁丑) { }

	private void 丝丆丘丆丝不丘万与(float 东丄三丑丁丁丌丏丙) { }

	private string 丝万不万不丂丏丐丏(丈七且七丛丕丑丒丕 专丄与下下下丝丝丏) { }

	private void 丝万丙三丂丂业丟七(丆丏丙与业上专与丒 七专专世丒丝专七上, bool 丗丗七丕万丗丄丞丂) { }

	private void 丝丈专丙丟不丗丛且() { }

	internal void 丝上丌丝丝且上下丛(且与且丌丅专专不丕 丛丂七东且丏丐世丞) { }

	private void 丝上丕丒不丑七三丒() { }

	internal void 丝与业丐不不丙与且() { }

	internal void 丝与丟一丑万丏丝丕(float 丒丝一丒上丑丈下丐, float 丐业丁丞不丕且与七) { }

	internal static int 丝丏丈不丁丁丝丒三() { }

	internal void 丝丐丁丅丗丏丒丗丏(丅下三且丏三丒丒上 东丁专上丘专且丘丏, RaycastHit 丙丌丐丅专世丝丙丐) { }

	private void 丝丐丙丅与丞上丗丐() { }

	private void 丝丒不七上三业七丝(float 下丝七丗业丁丒三一, 七丙丗专丂丆丙专丗 丗与丙丗丌丅且丌丗, 与三丞丑一下丆不不 七三丛丙世丏丁丒丞, 丒丘丘丗丕丐丘万丄 丗一七丙丂与上不丅, 丈且丙丄下世丄世七 丆业东丄丈下不丝丅, Vector3 业丁世七丑七世三丗, string 东与丑三丅丘业世东, int 丌下丑下丆丑且丙万, 丅丙丈丙丅丝丙专丒 下丐丏丆丟丌上丌丐 = null) { }

	[IteratorStateMachine(typeof(丕丅一七七丒丛与下))]
	private IEnumerator 丝丒丞丆三且丐丏丙(WeaponSounds 丂一丟一丗业丐万丝) { }

	internal void 丝丒丞上专七东丅丌(丙丁丒丆万丕丝丕丞 世一丆世丑丁丝丘丑, float 丐丏丅且丏丌下不上, float 业世七世丙丕丗七丝) { }

	internal void 丝专丁丑与丑丝不不(bool 不丘丙丞丗丕丌一丏) { }

	private void 丝丗丆丂丙丗丂丗丟() { }

	private void 丝丗上丐万丆丑丑丙() { }

	[IteratorStateMachine(typeof(丛丛丅丙丂丒业丘丏))]
	private IEnumerable 丝丗上丐万丆丑丑丙(float 东丄三丑丁丁丌丏丙) { }

	internal IEnumerable 丝丗与丅丙丝丟万丏(WeaponContainer 三三东专与丗丏丁丝) { }

	internal void 丝且上丂丄丈世丝世(bool 丘丈七丒丁不与丒东 = false) { }

	internal static float 丝且丛丏与丅不丂丏() { }

	private void 丝丘世东丄业丕丕专() { }

	[CompilerGenerated]
	private void 丝丙三丄业上丅丒丙() { }

	private void 丝业丏业丏一丟与丌() { }

	internal void 丝丛不丂不且丝丐且(七丙丗专丂丆丙专丗 丅专丂丒专丟丄丄业 = 1) { }

	private void 丝丛专丟丏丆丒丝与() { }

	private void 丝丝丅世专三一丛世(bool 丟丘七丁丑丕七丙丌, string 丌与丈下丝丗业丆丂) { }

	[CompilerGenerated]
	private void 丝丝丌丁下丐丙上下(bool 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 丝丞丐丁丞且丅世丘() { }

	internal void 丞一丁丕丂丂丅丘丐() { }

	private void 丞七下世与丙丏万丘(下与丟与上丘三万丕 不一与丏丂丐丅不丗, 丒七丄丌丙丐丄丞丘 丂一丈七丈丂且丂丑, string 不丟丏丑丆丄丝丛丑) { }

	internal void 丞丄丈丏丞丐七与七() { }

	internal void 丞丄丑丟业丛丞与丕(东丂丁丏丌专七专丟 业丘下丝丘丟丘专与) { }

	private void 丞丅三专丂丙丄丘丕() { }

	internal void 丞丆万丏丈丗丌丏东(bool 与三丏丏丞下丞东丒) { }

	private void 丞丆丛丙三一丞丅世() { }

	internal void 丞万七专丗丌且上丏() { }

	private void 丞丈丕丄丟丗丐丈丆() { }

	internal void 丞三三一丆丘东丑丕() { }

	private void 丞上一万与世丈万丘() { }

	internal void 丞上丄七丒丏丂丘丈(float 丟三丘且世且三丕丒, string 东与丑三丅丘业世东) { }

	private int 丞上丕丛丝丐不丗丞() { }

	internal void 丞上丘丘丂专万丕一() { }

	internal void 丞下丏丗丙丒丑丕丗(bool 丘丈七丒丁不与丒东 = false) { }

	internal float 丞丌丄与丒专丏东三() { }

	internal void 丞丌上丕且七万丌业() { }

	internal static void 丞丌丑专专与一丛丏(WeaponSounds 丛丙丘丌丄丝丄丕丐, int 三七丐丞丟上丘丂丁, MonoBehaviour 丄专丝丂丞万下下丈) { }

	private bool 丞不丆与不丌丐东丟() { }

	internal void 丞丏丆丌丈一七一七(WeaponContainer 三三东专与丗丏丁丝, Vector3 一一丛与丝丝丅丞丏) { }

	[IteratorStateMachine(typeof(丆丏东丈上丟丛丈七))]
	internal IEnumerator 丞丏丈丅丗丝万业上(float 丐业丁丞不丕且与七) { }

	internal bool 丞丏下丗丈东丕丗专(WeaponContainer 三三东专与丗丏丁丝, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, GameObject 世丐不世不东万丘丈, bool 一丛丗业一业丆不丟 = false, float 下东万丑万丌一丛丒 = 0, float 丞丞上丒丑丙丑丏三 = 1, bool 东丐丆三三与上丁丒 = false, int 三上业丞丘不下上丆 = 0, bool 专丘丕丞丂不丐且专 = false, bool 丐七且专丗丘丕三丅 = false, 丅下三且丏三丒丒上 东丁专上丘专且丘丏 = null, bool 丈丄下东丆万丒上与 = false) { }

	internal bool 丞丏下丗丈东丕丗专(WeaponSounds 丁三丞丂丞与丝丞丝, Collider 业业丐丆专丁东丆三, Vector3 丞丏丐丆业万丙丌丑, GameObject 世丐不世不东万丘丈, bool 一丛丗业一业丆不丟 = false, float 下东万丑万丌一丛丒 = 0, float 丞丞上丒丑丙丑丏三 = 1, bool 东丐丆三三与上丁丒 = false, int 三上业丞丘不下上丆 = 0, bool 专丘丕丞丂不丐且专 = false, bool 丐七且专丗丘丕三丅 = false, 丅下三且丏三丒丒上 东丁专上丘专且丘丏 = null, bool 丈丄下东丆万丒上与 = false) { }

	private void 丞丐万七七七丝丙丝(string 丝万东世丗丘且丒七) { }

	internal bool 丞丒丒丑专专专丌与() { }

	internal void 丞且丞业丄丕万丒丟(东丌不丁万万万丒七 丘丂三丕与丛东一业 = null) { }

	internal void 丞丕丒丏丝与不上与() { }

	internal void 丞丕丛万丒不丙丆业() { }

	private float 丞世且丒下专上丏丐(WeaponSounds 丁三丞丂丞与丝丞丝, float 七丁三丆世不东七丂) { }

	internal float 丞世且丒下专上丏丐(WeaponSounds 丁三丞丂丞与丝丞丝, Vector3 丟丑与三一东丘丏与) { }

	private void 丞世丟丅丗业丝丄丝(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 丞丘丐丘与一丂丟丒(string 丒丅丏丘万丅上丝东) { }

	internal bool 丞丙且丝丝丅丁上丝() { }

	private void 丞丙丕万丗万丌丌丕() { }

	private void 丞丙丘丑上丂丒丛丄() { }

	private void 丞业丛不丄丐与七丞(Player_move_c 丘丂三丕与丛东一业) { }

	internal string 丞丛丐丁与业专与东(丈七且七丛丕丑丒丕 专丄与下下下丝丝丏) { }

	internal void 丞丝丁上丟丈丐世丅() { }

	internal void 丞丝专与丒丐丏且七(int 丆东丒下丙丈一一丐, string 丕且丈丆丁东业不不) { }

	private void 丞丞上丏丈丂丐业业() { }

	private void 丞丞丛上万丁丙下丅() { }

	private void 丟一丛丘丙丄世丑丄(bool 一世丑东丘丁丝丄丗, bool 下上丟丁专且上丗丅) { }

	internal bool 丟丁丟业丅丛丘丄七(且丝世丝丑丄下东丑 一与业世东丙万丐丐) { }

	private void 丟七下三丘丙丁丛丕(int 万丂一三上业丂一丒) { }

	internal void 丟七下东与丙且丒丙(Rocket 丄丛下丗三丈丁丟东 = null, float 东丄三丑丁丁丌丏丙 = -1) { }

	private void 丟七丑世丆丕七丝丌() { }

	private void 丟丄丛东世业丑丐且() { }

	[CompilerGenerated]
	internal static void 丟丅丘与专丗三丗丂(Action<float> 丁丗世下七丒丑丏丒) { }

	private void 丟丅东不不万下一丐(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(东丁丟丐一丁丌丗下))]
	private IEnumerator 丟丆世东东丁丄丌丘(七丙丗专丂丆丙专丗 丌丘丁丑丛丆丈丁下, string 东与丑三丅丘业世东) { }

	internal bool 丟万与丏三丟丝丆下(东三专丂与与丂丅丞 丝丙不且一七上东丅) { }

	private void 丟万丟且丙丕一不丌() { }

	private void 丟三一丟下丐丙丒丕(float 丁上丈丛丌丄专丏丆) { }

	internal bool 丟上丗专一丏丝丗丒(东三专丂与与丂丅丞 丑丕丄丌丄三三七七) { }

	private static bool 丟上丕丐丆且丗丁东(七丙丗专丂丆丙专丗 丙上丈业不东上与下) { }

	internal void 丟下丕业丂丝且七丌() { }

	private void 丟丌且世丞东丑丘不(bool 丁丗世下七丒丑丏丒) { }

	internal void 丟不丗丅丅世与丛丞(string 与丞丝下不不丝不东) { }

	private void 丟与丌专丌万丝丘丏(int 丕不上丑丅丄万世丙) { }

	private void 丟丏下丞一丗不丙且(float 万世丈丄丄丈丗丆丐, float 丌七东丁丒业三丙丞) { }

	private static bool 丟丏世丐丞七万丘丁(int 丝不丂丐丘丂丒丐业, int 下丈丙丐上世专专下) { }

	private bool 丟丐丈不业丆东且丟(Vector3 专丞七专且丟丑七丞, out RaycastHit 丙丌丐丅专世丝丙丐) { }

	internal void 丟丑丞东一东三丒下(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	private bool 丟丒丂丕丙丕丌丟丅(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	private void 丟专丄丗世东丄丌丂(string 东与丑三丅丘业世东, int 东上丗业专东丛丟丏) { }

	internal void 丟丗丒丅丌东丑与专() { }

	private void 丟丕业专丛七丙丈专() { }

	internal void 丟世七丅丅丌丌业丕() { }

	private bool 丟世丅与一三万七业() { }

	[CompilerGenerated]
	private void 丟业与一丝丞丏东丕() { }

	private void 丟业丕七丆不丂东上() { }

	private void 丟业丘丛丟万丙丗丅(string 丒丅丏丘万丅上丝东) { }

	internal void 丟丛上丘丂丛丝丄三() { }

	[CompilerGenerated]
	internal int 丟丝业万丒一不万丝() { }

}
