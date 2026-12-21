//Type is in global namespace

internal sealed class Player_move_c : VTableHolder, 丂丘东丈三丏专丈专, 业不且丄上丆且丑丒, 丑丁丏丝丗丁丛丈丈, 东丛东丁世丈丒万与
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Material> <>9__1150_2; //Field offset: 0x8
		public static Action<Boolean> <>9__1960_0; //Field offset: 0x10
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

		internal void 丅丟丄丛世丙且丅丙(Transform t) { }

		internal int 三丄万丙丗丄三一七(RaycastHit a, RaycastHit b) { }

		internal void 丌丐丄一丐丕丝丄万(Material m) { }

		internal void 与丕丒丕丗上丁下三(Transform t) { }

		internal int 专丌七丐丙与专丌丙(RaycastHit a, RaycastHit b) { }

		internal int 专丛一丞与专丄下丗(RaycastHit a, RaycastHit b) { }

		internal void 世与丄与丞丅万丄丏(Transform t) { }

		internal void 世丐万丑下且丂丝丙(Transform t) { }

		internal void 丘专丙万与丅丞一且(Transform t) { }

		internal bool 丛丅丕下且业丄丞世(万丗丟丌丏丏丏丈丘 maker) { }

		internal void 丛上丙丘三七丛丈丂(bool success) { }

		internal void 东丆丌丗丗丛世专丞(Transform t) { }

	}

	public class BonusAttackAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal BonusAttackAdditionalOptions(float 丘东丕上丁丑丄丘业, float 丄且丙丐上丞丅且丅) { }

	}

	public class BonusSpeedAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal BonusSpeedAdditionalOptions(float 丘东丕上丁丑丄丘业, float 丄且丙丐上丞丅且丅) { }

	}

	public class EffectAdditionalOptions
	{
		[SerializeField]
		internal int SenderPixelID; //Field offset: 0x10
		[SerializeField]
		internal float Time; //Field offset: 0x14

		public EffectAdditionalOptions() { }

		internal string 万丞业一丄丝丝丆专() { }

	}

	public class ElectricShockAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float Coeff; //Field offset: 0x18

		internal ElectricShockAdditionalOptions(float 丘东丕上丁丑丄丘业, float 丄且丙丐上丞丅且丅) { }

	}

	public class MultiplierEffectAdditionalOptions : EffectAdditionalOptions
	{
		[SerializeField]
		internal float multiplier; //Field offset: 0x18

		internal MultiplierEffectAdditionalOptions(float 丛丂丏与上丛丟丒丐, float 丄且丙丐上丞丅且丅, int 丝丟世丕丟丝一一七) { }

	}

	[CompilerGenerated]
	private sealed class 一丄丄丑丄不丘丘丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds wpnSounds; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private Animation <weaponAnim>5__2; //Field offset: 0x30
		private float <timeMaxWaiting>5__3; //Field offset: 0x38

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
		public 一丄丄丑丄不丘丘丑(int <>1__state) { }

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
	private sealed class 一丌世东丞丂丞丟丕 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float cooldown; //Field offset: 0x30
		public float <>3__cooldown; //Field offset: 0x34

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
		public 一丌世东丞丂丞丟丕(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 一丐丂上丅丕丒丂丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 一丐丂上丅丕丒丂丛(int <>1__state) { }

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

	public struct 一世专丁丑丅不一丅
	{
		internal string 丝丌丕丒七丞丗世丒; //Field offset: 0x0
		internal string 丟丅丌世业一丈不丏; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 一丝丝三七丏丂丐七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float time; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 一丝丝三七丏丂丐七(int <>1__state) { }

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
	private sealed class 丁七丑丟丙丄七东三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds weapon; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丁七丑丟丙丄七东三(int <>1__state) { }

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
	private sealed class 丁上一东下业七专丘 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public 丞丟东丕丞下一丛丘 currentWeapon; //Field offset: 0x28
		public Animation currentWeaponAnimation; //Field offset: 0x30
		public int shootsCount; //Field offset: 0x38
		private int <i>5__2; //Field offset: 0x3C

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
		public 丁上一东下业七专丘(int <>1__state) { }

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
	private sealed class 丁丘专丛丂丏丅丌东 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丁丘专丛丂丏丅丌东(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丁东三不上上万丏丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public WeaponContainer weaponContainer; //Field offset: 0x28
		public bool isUltimateNow; //Field offset: 0x30
		private int <seriesGunFlashIdx>5__2; //Field offset: 0x34
		private WeaponSounds <_curWeaponSounds>5__3; //Field offset: 0x38
		private int <i>5__4; //Field offset: 0x40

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
		public 丁东三不上上万丏丒(int <>1__state) { }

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

	internal enum 丂丕七丏专丘丒丘丛 : int
	{
		Default = 0,
		Red = 1,
		MarineOps = 2,
		Green = 3,
	}

	[CompilerGenerated]
	private sealed class 丂丘世且丗一丆业万 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28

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
		public 丂丘世且丗一丆业万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public sealed class 七上丕丞丗丁世万专 : MulticastDelegate
	{

		public 七上丕丞丗丁世万专(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke() { }

	}

	[CompilerGenerated]
	private sealed class 七下三丂三专丂丝丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private Animation <anim>5__2; //Field offset: 0x28
		private int <punchesCount>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x34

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
		public 七下三丂三专丂丝丌(int <>1__state) { }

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

	public enum 七专不丕丅丄丌丌丙 : int
	{
		Health = 0,
		Armor = 1,
	}

	public enum 七且丁丛东丂丗丘业 : int
	{
		Equip = 0,
		Regeneration = 1,
		Bonus = 2,
		InjuryHeal = 3,
		Weapon = 4,
	}

	public enum 七东三丆世七上丕与 : int
	{
		None = 0,
		Health = 1,
		Armor = 2,
		Injured = 3,
		Mech = 4,
	}

	[CompilerGenerated]
	private sealed class 丄丄丟丏东专丌丝万 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丄丄丟丏东专丌丝万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丄三丑世丕丅与不东 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string gliderName; //Field offset: 0x28
		public string <>3__gliderName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<丘万世丅丂且万丐丅> <request>5__2; //Field offset: 0x40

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
		public 丄三丑世丕丅与不东(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丄业丏丙丝丕丌三丆 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丄业丏丙丝丕丌三丆(int <>1__state) { }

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
	private sealed class 丅专上丈丑上丆不丅 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丅专上丈丑上丆不丅(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丅丞丒上专丟丏丝东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丅丞丒上专丟丏丝东(int <>1__state) { }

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
	private sealed class 丆一丗世丅丁丅东丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float timer; //Field offset: 0x28
		private float <normalizedTime>5__2; //Field offset: 0x2C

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
		public 丆一丗世丅丁丅东丕(int <>1__state) { }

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
	private sealed class 丆丈丗丐上丘不丞丅 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丆丈丗丐上丘不丞丅(int <>1__state) { }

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
	private sealed class 丆与丅丒丏丛一一与 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丆与丅丒丏丛一一与(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public struct 丆与丛丂三业且丘万
	{
		internal List<RaycastHit> 下一丐三专丐丟丌丐; //Field offset: 0x0
		internal bool 丂上丄专丑丁三东业; //Field offset: 0x8
		internal float 丁丄丒丅七不丐丌丗; //Field offset: 0xC
		internal Ray 上丞下丕丞丛丒丝丒; //Field offset: 0x10
		internal Vector3 丑丌丝与且丏丗世不; //Field offset: 0x28

	}

	[CompilerGenerated]
	private sealed class 丆且丌不下丟丘丅丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public int iconIndex; //Field offset: 0x28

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
		public 丆且丌不下丟丘丅丑(int <>1__state) { }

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
	private sealed class 丆丕不丑丗丑丈丏丏 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丆丕不丑丗丑丈丏丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 万上丈丝丒丗丕丂丈 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 万上丈丝丒丗丕丂丈(int <>1__state) { }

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

	public enum 万丐万丁丞丌丕世且 : int
	{
		None = 0,
		DefaultType = 1,
		AltType = 2,
	}

	[CompilerGenerated]
	private sealed class 万丛丌且不下下丏丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 万丛丌且不下下丏丑(int <>1__state) { }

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

	public enum 万东丙丛丅丑上丗专 : int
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

	[CompilerGenerated]
	private sealed class 丈专丙一七丌专丏七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int rayNum; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private string <markerName>5__2; //Field offset: 0x30
		private ResourceRequest <request>5__3; //Field offset: 0x38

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
		public 丈专丙一七丌专丏七(int <>1__state) { }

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
	private sealed class 丈东丌专丄与专世丐
	{
		public 丟丐丐东三丙丏丛丗 effect; //Field offset: 0x10

		public 丈东丌专丄与专世丐() { }

		internal bool 丂丛世三丕万丁丅丄(EffectSound x) { }

	}

	public enum 三三丈丄专丁丌丅丐 : int
	{
		Ammo = 0,
		Health = 1,
		Armor = 2,
		Grenade = 3,
	}

	[CompilerGenerated]
	private sealed class 三专七与业下丙万丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 三专七与业下丙万丑(int <>1__state) { }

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

	public enum 三且不丈丄专丘丁丏 : int
	{
		None = 0,
		Health = 1,
		Injured = 2,
		Mech = 3,
	}

	[CompilerGenerated]
	private sealed class 三丛丗丆丛一丑丁一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <lerpTime>5__2; //Field offset: 0x28
		private float <currentTime>5__3; //Field offset: 0x2C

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
		public 三丛丗丆丛一丑丁一(int <>1__state) { }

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
	private sealed class 三丛世丂丌上丏丒丛
	{
		public int weaponIndex; //Field offset: 0x10

		public 三丛世丂丌上丏丒丛() { }

		internal bool 丁丛丙专丏丘下东丘(丞丟东丕丞下一丛丘 ww) { }

	}

	[CompilerGenerated]
	private sealed class 三东且丄不专一与丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20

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
		public 三东且丄不专一与丛(int <>1__state) { }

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
	private sealed class 上七丌丞不七丕丛丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 上七丌丞不七丕丛丄(int <>1__state) { }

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
	private sealed class 上丑丈三世且丙业丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <timeToInvise>5__2; //Field offset: 0x28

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
		public 上丑丈三世且丙业丑(int <>1__state) { }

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
	private sealed class 上丞丑上丆丙业且丌
	{
		public Texture damageTexture; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18

		public 上丞丑上丆丙业且丌() { }

		internal void 七丛丅丛丄丝下丘丝(Material m) { }

		internal void 上七一丏不丌丑业丗(Material m) { }

		internal void 业丁东丁丞丟丒不东(Material m) { }

		internal void 东丞丅与世丏丛世东(Material m) { }

		internal void 丝丘丂丘丛丈一丈丒(Material m) { }

	}

	[CompilerGenerated]
	private sealed class 下丆上丏丆三丕丂丟
	{
		public string weaponName; //Field offset: 0x10

		public 下丆上丏丆三丕丂丟() { }

		internal bool 丛万七丁下七丈世丂(丞丟东丕丞下一丛丘 x) { }

	}

	[CompilerGenerated]
	private sealed class 下丐一且上下东丐丐 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private WeaponSounds hand; //Field offset: 0x30
		public WeaponSounds <>3__hand; //Field offset: 0x38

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
		public 下丐一且上下东丐丐(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 下丑下且一丑下万世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c targetPlayer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		public float timeToMark; //Field offset: 0x30
		private float <normalizedTime>5__2; //Field offset: 0x34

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
		public 下丑下且一丑下万世(int <>1__state) { }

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
	private sealed class 下业丝万且丒丐丑万 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string trailName; //Field offset: 0x28
		public string <>3__trailName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<丘万世丅丂且万丐丅> <request>5__2; //Field offset: 0x40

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
		public 下业丝万且丒丐丑万(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 下丝丄丁丑业丑丝丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float standartFov; //Field offset: 0x28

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
		public 下丝丄丁丑业丑丝丞(int <>1__state) { }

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
	private sealed class 丌丂丙丒下上七丙丒 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丌丂丙丒下上七丙丒(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丌丌丆丏丂丏东丌下 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丌丌丆丏丂丏东丌下(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丌丒丝七丁丏一七世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public bool isFinished; //Field offset: 0x28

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
		public 丌丒丝七丁丏一七世(int <>1__state) { }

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
	private sealed class 不丁丟不丂与业专丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 不丁丟不丂与业专丒(int <>1__state) { }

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

	public struct 不世东三丛丈与与一
	{
		internal Vector3 七万丁丞丒丒丘丛万; //Field offset: 0x0
		internal string 丕丘专丝万丟丂丐丟; //Field offset: 0x10

	}

	[CompilerGenerated]
	private sealed class 与七丝丞三三丂万上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 与七丝丞三三丂万上(int <>1__state) { }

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
	private sealed class 与不丘丄世丘丘丅七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float fireFlashTime; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 与不丘丄世丘丘丅七(int <>1__state) { }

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
	private sealed class 与丘丏丏三丅七丄且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public bool poison; //Field offset: 0x28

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
		public 与丘丏丏三丅七丄且(int <>1__state) { }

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
	private sealed class 丏丁丛丕丅丕三世三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private WeaponSounds <weapon>5__2; //Field offset: 0x28
		private int <time>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x34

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
		public 丏丁丛丕丅丕三世三(int <>1__state) { }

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
	private sealed class 丏上与丒业七丗丞业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float t; //Field offset: 0x28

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
		public 丏上与丒业七丗丞业(int <>1__state) { }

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
	private sealed class 丏丟下丌东丑七一丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float t; //Field offset: 0x28
		private WeaponSounds <w>5__2; //Field offset: 0x30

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
		public 丏丟下丌东丑七一丗(int <>1__state) { }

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

	public enum 丐丆丙万专丞丕丄世 : int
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
	}

	[CompilerGenerated]
	private sealed class 丐丒丁东业上丁且七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丐丒丁东业上丁且七(int <>1__state) { }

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
	private sealed class 丐丕丅专丌下与专丝 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丐丕丅专丌下与专丝(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丑三丐七不丘下与丈 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		private 七丌万不七丕丌且丈 <skin>5__3; //Field offset: 0x60
		private string <prefabPath>5__4; //Field offset: 0x68
		private 三且丒丙下万专丐世 <weaponRequest>5__5; //Field offset: 0x70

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
		public 丑三丐七不丘下与丈(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丑丒一一丞三丏丗三 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private WeaponSounds weapon; //Field offset: 0x28
		public WeaponSounds <>3__weapon; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private int <punchesCount>5__2; //Field offset: 0x40
		private int <i>5__3; //Field offset: 0x44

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
		public 丑丒一一丞三丏丗三(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丑丙世世丞业丌丂丝
	{
		public ItemRecord rec; //Field offset: 0x10

		public 丑丙世世丞业丌丂丝() { }

		internal bool 丒丌不丐万丝七丗且(丞丟东丕丞下一丛丘 w) { }

	}

	private enum 丑丛丅丟丞丕与丐丈 : int
	{
		None = -1,
		NotActivated = 0,
		WaitingForAttack = 1,
		Attacking = 2,
	}

	[CompilerGenerated]
	private sealed class 丒丅丗丈丙丅丞业丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float <endWaitTime>5__2; //Field offset: 0x30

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
		public 丒丅丗丈丙丅丞业丝(int <>1__state) { }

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
	private sealed class 丒与上七世丗丂丏丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float tm; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		public string name; //Field offset: 0x30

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
		public 丒与上七世丗丂丏丏(int <>1__state) { }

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
	private sealed class 丒丕丗丄丝丈与且丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public float delay; //Field offset: 0x28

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
		public 丒丕丗丄丝丈与且丕(int <>1__state) { }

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

	public struct 丒丟丑丅一丐一丞且
	{
		internal 丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏; //Field offset: 0x0
		internal string 万万下丅丝丈不丞丗; //Field offset: 0x8
		internal int 丕业业丟丙万一丏丁; //Field offset: 0x10

		internal 丒丟丑丅一丐一丞且(丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏, string 万万下丅丝丈不丞丗, int 丕业业丟丙万一丏丁) { }

	}

	public struct 专七丘与丕丂丅丛三
	{
		internal 万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈; //Field offset: 0x0
		internal float 丌丞不且下下下丞丏; //Field offset: 0x4
		internal float 东丑七且丙东丕一丝; //Field offset: 0x8
		internal int 世丁东丄丘丈与丐丙; //Field offset: 0xC
		internal string 丕丘专丝万丟丂丐丟; //Field offset: 0x10
		internal 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛; //Field offset: 0x18
		internal bool 不世丘丅七丞与丗丏; //Field offset: 0x1C

		internal 专七丘与丕丂丅丛三(万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈, float 专专与丆丄丐丕丟丕, float 东丕不丆与业一丗丕, float 东丑七且丙东丕一丝, int 世丁东丄丘丈与丐丙, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, bool 不世丘丅七丞与丗丏) { }

		internal 专七丘与丕丂丅丛三(float 东丕不丆与业一丗丕, WeaponContainer 丈专丂七专丑业与丈) { }

		internal 专七丘与丕丂丅丛三(float 东丕不丆与业一丗丕, WeaponSounds 三丞丂丆三业专丂丈) { }

		internal 专七丘与丕丂丅丛三(float 东丕不丆与业一丗丕, WeaponInfoForPoison 三丞丂丆三业专丂丈) { }

	}

	[CompilerGenerated]
	private sealed class 专东丆不世下丂业且 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 专东丆不世下丂业且(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 专东下业丌下上丌七 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 专东下业丌下上丌七(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 且丅东丗下丐丄丄丏 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private 丘丝上丒不丕丈丈专 <>8__1; //Field offset: 0x30
		private float <armRaceChangeWeaponTime>5__2; //Field offset: 0x38
		private float <armRaceWaitTime>5__3; //Field offset: 0x3C
		private string <prefabPath>5__4; //Field offset: 0x40
		private 三且丒丙下万专丐世 <weaponRequest>5__5; //Field offset: 0x48
		private float <weaponUpSpeed>5__6; //Field offset: 0x50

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
		public 且丅东丗下丐丄丄丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 且上且丛不丘丘与三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public WeaponSounds wpnSounds; //Field offset: 0x28
		private float <timeMaxWaiting>5__2; //Field offset: 0x30
		private Animation <weaponAnim>5__3; //Field offset: 0x38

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
		public 且上且丛不丘丘与三(int <>1__state) { }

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

	public enum 且与与与丒专丒丈丘 : int
	{
		XRay = 0,
		IRay = 1,
	}

	public struct 且丑不丈丟且业七专
	{
		internal string 丁业丞万丌丄丘丕上; //Field offset: 0x0
		internal float 丄且丙丐上丞丅且丅; //Field offset: 0x8
		internal int 与丆业丂丝丆东丘丞; //Field offset: 0xC
		internal int 专七不七丄丂丛丄丞; //Field offset: 0x10
		internal bool 丗丏不万丛丅丂丙业; //Field offset: 0x14
		internal Texture 三丐丞下丒下与丑丒; //Field offset: 0x18
		internal string 万专万丄丐业世丐东; //Field offset: 0x20
		internal string 丂不丟业与三七上丂; //Field offset: 0x28
		internal string 世七丈下丗丄丂丗丄; //Field offset: 0x30

	}

	[CompilerGenerated]
	private sealed class 且业丅万丐丆丝丅丐 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private string weaponName; //Field offset: 0x30
		public string <>3__weaponName; //Field offset: 0x38
		private Int32[] modulesTypes; //Field offset: 0x40
		public Int32[] <>3__modulesTypes; //Field offset: 0x48
		private Single[] modulesModifiers; //Field offset: 0x50
		public Single[] <>3__modulesModifiers; //Field offset: 0x58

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
		public 且业丅万丐丆丝丅丐(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 且丞上下丆丙丆丗不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float curseTimer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float <normalizedTime>5__2; //Field offset: 0x30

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
		public 且丞上下丆丙丆丗不(int <>1__state) { }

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

	public struct 丕三东且丝丂三上专
	{
		internal string 不丗万三专丙七与丘; //Field offset: 0x0
		internal int 丙且上七丘丛丞丛丏; //Field offset: 0x8
		internal string 丆丄不丏与丆专丝丘; //Field offset: 0x10
		internal string 七且丒不丑且丘丙丘; //Field offset: 0x18
		internal int 丄丕业丐丏一丛不专; //Field offset: 0x20
		internal string 与丏丂万一丌不万丂; //Field offset: 0x28
		internal Color 丕丘丏一丙丂丄丆不; //Field offset: 0x30

		internal 丕三东且丝丂三上专(string 不丗万三专丙七与丘, int 一七一世三世丁丄丟, string 丆丄不丏与丆专丝丘, string 七且丒不丑且丘丙丘, int 丑丑丅下东七丏丛一, string 与丏丂万一丌不万丂, Color 丕丘丏一丙丂丄丆不) { }

	}

	[CompilerGenerated]
	private sealed class 丕丗丂丂丐丏不专业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丕丗丂丂丐丏不专业(int <>1__state) { }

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
	private sealed class 丕世丗丝万丕丟丅下 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30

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
		public 丕世丗丝万丕丟丅下(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丕丝丝丁丈专下下万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丕丝丝丁丈专下下万(int <>1__state) { }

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
	private sealed class 世丗丐丄专且丛丏丝 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private 三且丒丙下万专丐世 <request>5__2; //Field offset: 0x28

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
		public 世丗丐丄专且丛丏丝(int <>1__state) { }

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
	private struct 世业丂与丞丑且丁丙
	{
		public 丞丟东丕丞下一丛丘 weapon; //Field offset: 0x0
		public ItemRecord itemRecord; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 世丝丟世丝专东丌丄
	{
		public bool survivalDeathInMutation; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18

		public 世丝丟世丝专东丌丄() { }

		internal void 不业业丈丝世七丘三() { }

	}

	[CompilerGenerated]
	private sealed class 丘丈丁丕丏与丗丒丟
	{
		public float stencil; //Field offset: 0x10

		public 丘丈丁丕丏与丗丒丟() { }

		internal void 丂丈下丝丐丙丝丏丏(Material m) { }

		internal void 下丘世上丙且丂丝一(Material m) { }

		internal void 丑一且东丕上丐丏上(Material m) { }

	}

	private class 丘丏下七万丗一七丛
	{
		internal 专东与丐丛丈丌丏丙 丗丛与丝丂丟业上丗; //Field offset: 0x10
		private int 且丐丝丏丟丑丌且丄; //Field offset: 0x18
		internal float 丛丐万丂丕丗丅世一; //Field offset: 0x1C
		internal 专七丘与丕丂丅丛三 丂不万丛不且七且一; //Field offset: 0x20
		internal bool 丞丟丘丅丕丝丐丌丌; //Field offset: 0x40

		internal int 三丗丕丑丆一丆七丒
		{
			internal get { } //Length: 4
			internal set { } //Length: 11
		}

		internal 丘丏下七万丗一七丛(专东与丐丛丈丌丏丙 丗丛与丝丂丟业上丗, 专七丘与丕丂丅丛三 东丗东与万万丆东丐) { }

		internal void 丏与丁业丘七丗专业(专七丘与丕丂丅丛三 东丗东与万万丆东丐) { }

		internal void 世丅上丏丑世丝丅丗(int 丒丂丐丘丂三丅丐丕) { }

		internal int 东且三万丁万丗万一() { }

	}

	[CompilerGenerated]
	private sealed class 丘丗丁东下丄丞上丁 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameObject currentObject; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丘丗丁东下丄丞上丁(int <>1__state) { }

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
	private sealed class 丘丝丁一丂七下与丕 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private string <thisMethod>5__2; //Field offset: 0x28
		private IEnumerator <startSteps>5__3; //Field offset: 0x30
		private int <i>5__4; //Field offset: 0x38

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
		public 丘丝丁一丂七下与丕(int <>1__state) { }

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
	private sealed class 丘丝上丒不丕丈丈专
	{
		public ItemRecord record; //Field offset: 0x10

		public 丘丝上丒不丕丈丈专() { }

		internal bool 与丂七丌丙丟专丒与(丞丟东丕丞下一丛丘 x) { }

	}

	[CompilerGenerated]
	private sealed class 丙专丘业丁丝丒万丛 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Vector3 dropPosition; //Field offset: 0x24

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
		public 丙专丘业丁丝丒万丛(int <>1__state) { }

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
	private sealed class 丙东丌万丏业丐丒丝 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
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
		public 丙东丌万丏业丐丒丝(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 业三丘丈丘丕上专丆
	{
		public bool active; //Field offset: 0x10
		public Player_move_c <>4__this; //Field offset: 0x18
		public Color xrayColor; //Field offset: 0x20

		public 业三丘丈丘丕上专丆() { }

		internal void 一丂丂与丌世丗丒下(Material m) { }

		internal void 一丅丄丆丁与丝上丑(Material m) { }

		internal void 丂丕丗丞丟万丑世一(Material m) { }

		internal void 丅世世七丙丂丒丌一(Material m) { }

		internal void 与三丝下七与丛丟丂(Material m) { }

	}

	[CompilerGenerated]
	private sealed class 业丟丟三丏丏丟不丏 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 业丟丟三丏丏丟不丏(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public enum 丛丅丟且上丝东丒丞 : int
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
	private sealed class 丛世丄丂七万东丞丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丛世丄丂七万东丞丗(int <>1__state) { }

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

	public struct 丛东丘丒丐丘丂一东
	{
		internal 丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏; //Field offset: 0x0
		internal float 东丒丟丙上丞丌三上; //Field offset: 0x4
		internal Player_move_c 丈丌与东不丁丌丏东; //Field offset: 0x8
		internal EffectAdditionalOptions 且业丏丅下丄专丅丕; //Field offset: 0x10

		internal 丛东丘丒丐丘丂一东(丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏, float 丄且丙丐上丞丅且丅, int 丈丌与东不丁丌丏东 = -1, EffectAdditionalOptions 业丐丂万三东丑丐丘 = null) { }

		internal 丛东丘丒丐丘丂一东 丆业且且三世丏丒丝(float 丄且丙丐上丞丅且丅) { }

		internal 丛东丘丒丐丘丂一东 丆业且且三世丏丒丝(float 丄且丙丐上丞丅且丅, int 丈丌与东不丁丌丏东) { }

	}

	[CompilerGenerated]
	private sealed class 东一丂丝丁丈丒丘丟 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28
		public Player_move_c <>4__this; //Field offset: 0x30
		private Rocket _rocket; //Field offset: 0x38
		public Rocket <>3___rocket; //Field offset: 0x40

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
		public 东一丂丝丁丈丒丘丟(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 东一且专丁丄不丅丄 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private string avatarName; //Field offset: 0x28
		public string <>3__avatarName; //Field offset: 0x30
		public Player_move_c <>4__this; //Field offset: 0x38
		private IEnumerator<丘万世丅丂且万丐丅> <request>5__2; //Field offset: 0x40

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
		public 东一且专丁丄不丅丄(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 东七万七下世丕丑丝 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private WeaponSounds weapon; //Field offset: 0x30
		public WeaponSounds <>3__weapon; //Field offset: 0x38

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
		public 东七万七下世丕丑丝(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 东丅且丅丙丂七专与 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private float delay; //Field offset: 0x24
		public float <>3__delay; //Field offset: 0x28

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
		public 东丅且丅丙丂七专与(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 东丟丝三丗丂世丑一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 东丟丝三丗丂世丑一(int <>1__state) { }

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
	private sealed class 丝丒丏丒不丙上丈一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		public string weaponName; //Field offset: 0x28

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
		public 丝丒丏丒不丙上丈一(int <>1__state) { }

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
	private sealed class 丝丝七丈丌专三丄一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丝丝七丈丌专三丄一(int <>1__state) { }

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
	private sealed class 丞万丅丑东下丄丐东 : IEnumerable<Object>, IEnumerable, IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private float delay; //Field offset: 0x30
		public float <>3__delay; //Field offset: 0x34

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
		public 丞万丅丑东下丄丐东(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丞丌下东丛三丙专三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20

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
		public 丞丌下东丛三丙专三(int <>1__state) { }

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
	private sealed class 丞丌且丅丟丗一丄丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponSounds boom; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x30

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
		public 丞丌且丅丟丗一丄丄(int <>1__state) { }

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
	private sealed class 丞丗且丈丛丄丅七丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private float <delay>5__2; //Field offset: 0x28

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
		public 丞丗且丈丛丄丅七丟(int <>1__state) { }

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
	private sealed class 丞丟丒业丑三丏丄且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private bool <checkPassed>5__2; //Field offset: 0x28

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
		public 丞丟丒业丑三丏丄且(int <>1__state) { }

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
	private sealed class 丟一上丑丆一丒丒不 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Player_move_c <>4__this; //Field offset: 0x20
		private 三且丒丙下万专丐世 <request>5__2; //Field offset: 0x28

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
		public 丟一上丑丆一丒丒不(int <>1__state) { }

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

	public enum 丟下丆三丈三丞丆三 : int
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
	private sealed class 丟丏丕丘下东且业一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float timer; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28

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
		public 丟丏丕丘下东且业一(int <>1__state) { }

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
	private sealed class 丟丗丄不丈三丆万丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 且与三东万丆世丅世 activeEffectType; //Field offset: 0x20
		public Player_move_c <>4__this; //Field offset: 0x28
		private PlayerEffectSettings <settings>5__2; //Field offset: 0x30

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
		public 丟丗丄不丈三丆万丌(int <>1__state) { }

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

	private const float 丗丌丝丟丁且万万丝; //Field offset: 0x0
	private const float 丐下一丈上丆丈与三; //Field offset: 0x0
	private const float 丘上不七丐丟丕业丌; //Field offset: 0x0
	private const float 丈世丏丆上丑丂丂丞; //Field offset: 0x0
	internal const int 丞丞下丑丂丘丞丁丞; //Field offset: 0x0
	private const string 三七与万丛上不专丒; //Field offset: 0x0
	private static int 丆丕丌丄丛下丛丐与; //Field offset: 0x0
	private const string 丂丛丅丟丑一丑丛丁; //Field offset: 0x0
	private const string 与且丒丝与下丒丕丝; //Field offset: 0x0
	private const string 丛丁丄丛丝东丛丒世; //Field offset: 0x0
	private const float 丒世丁上丅丟丘七丆; //Field offset: 0x0
	private const float 丂丈丗丒丁业且丌丁; //Field offset: 0x0
	internal const int 丝丏丑丐丒丑与不与; //Field offset: 0x0
	private const float 丕丄丑万上丝与丘业; //Field offset: 0x0
	private const string 丁丝丐与丂丛业丙上; //Field offset: 0x0
	private const float 专且丗丙丒丘丆下丌; //Field offset: 0x0
	private const string 丏专丕丄七丂丘丅丄; //Field offset: 0x0
	private const float 丙专上丗丞不丙丒丌; //Field offset: 0x0
	internal const int 三丌丂一丕丅且不丌; //Field offset: 0x0
	private const byte 三丏丄东丑丒丌七不; //Field offset: 0x0
	private static int 专丌丒下且不丙丁不; //Field offset: 0x4
	[CompilerGenerated]
	private static Action<PetInfo> 七丝丐七丙专丙七下; //Field offset: 0x8
	internal static float 丏丟丅与业与东下专; //Field offset: 0x10
	private static readonly string 丙丁丕丁丙丛丘丙万; //Field offset: 0x18
	private static readonly string 不丙上丅丆专与丒且; //Field offset: 0x20
	private static readonly string 不丏丁丞丁丑万上丄; //Field offset: 0x28
	private static readonly string 世丛且丂丛七丘专丏; //Field offset: 0x30
	private static readonly string 丘一丘下下丅丕七丛; //Field offset: 0x38
	private static readonly string 丛东丝丙三丈丗东丏; //Field offset: 0x40
	private static readonly string 不丝丁东丐上丁丈丆; //Field offset: 0x48
	private static readonly string 丘丂不东七上丙丏丑; //Field offset: 0x50
	private static readonly string 丟丌丏丝下丑丞三万; //Field offset: 0x58
	private static readonly string 世万丒与丞丗东三三; //Field offset: 0x60
	private static readonly string 丏丗业丏丗七丁丝丏; //Field offset: 0x68
	private static readonly string 丌七七丘丒不丝业丗; //Field offset: 0x70
	private static readonly string 业丟丕万专七丙上上; //Field offset: 0x78
	private static readonly string 丏丆世丐丄丝丒丂丙; //Field offset: 0x80
	private static readonly string 七七丞丒不万专丘丗; //Field offset: 0x88
	private static readonly string 丕丞业丝业丟丞丒不; //Field offset: 0x90
	private static readonly string 丝丄丙东东与丟丝丅; //Field offset: 0x98
	private static readonly string 丘世丄与三丌丆世丄; //Field offset: 0xA0
	private static readonly string 业丄丁世丏丌丆一丛; //Field offset: 0xA8
	private static readonly string 丕上万且与丈与七丆; //Field offset: 0xB0
	private static readonly string 丏下丟丒丟丁下不丕; //Field offset: 0xB8
	private static readonly string 东丐丂丗万与丒丁世; //Field offset: 0xC0
	private static readonly string 丟世下与丛丟丝丌丄; //Field offset: 0xC8
	private static readonly string 一丕丂丂丗丝丐下丟; //Field offset: 0xD0
	private static readonly string 丗丂七丞丁丁丒丕七; //Field offset: 0xD8
	private static readonly string 丝丗丈上丌丕万丟丄; //Field offset: 0xE0
	private static readonly string 东丝丐丆丈万一丟世; //Field offset: 0xE8
	private static readonly string 丝丂丗丗业丞丕丌丛; //Field offset: 0xF0
	private static readonly string 丘且丗与三且一丛丈; //Field offset: 0xF8
	private static readonly string 丁专丄丗丑一丆丟丈; //Field offset: 0x100
	private static readonly string 丑丂丞不丆丒七丒下; //Field offset: 0x108
	private static KeyValuePair<Int32, String> 丘东与世丏丌丂丞丄; //Field offset: 0x110
	private static readonly StringBuilder 丑丛丁丗丑丄丑丙丗; //Field offset: 0x120
	private static bool 七丑丙丑丈丐丂三丆; //Field offset: 0x128
	private static string 丛丅丘丛丆丐一世丂; //Field offset: 0x130
	private static string 丞且丑丛丛万且丟一; //Field offset: 0x138
	private static string 一丅丁丆七与与丕丆; //Field offset: 0x140
	private static Shader 世丞丑丑丑丟且丄丌; //Field offset: 0x148
	internal static readonly Vector3 丐与丌不专丒下丅与; //Field offset: 0x150
	internal static readonly Vector3 下上丛专丌丝丟丁东; //Field offset: 0x15C
	[CompilerGenerated]
	private static bool <丏丕丌业三丈下不不>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private static bool <丙丒丗丗七丒东丝上>k__BackingField; //Field offset: 0x169
	[CompilerGenerated]
	private static Action 丁七七丅丛与且丞丑; //Field offset: 0x170
	[CompilerGenerated]
	private static Action<Single> 丛专丟与七世万丅丁; //Field offset: 0x178
	[CompilerGenerated]
	private static Action<Player_move_c> 丙丂下且丁不东丐七; //Field offset: 0x180
	[CompilerGenerated]
	private static Action 丑丄万丕丟且丄丆丈; //Field offset: 0x188
	internal static string 丙且东东丕丄丒下丂; //Field offset: 0x190
	private static readonly int 专丑丅万且上丒丗上; //Field offset: 0x198
	[CompilerGenerated]
	private static Action<Player_move_c> 丛丂丁与丙丕丟丗丈; //Field offset: 0x1A0
	private static readonly Predicate<万丗丟丌丏丏丏丈丘> 专与丑万丘丟丈丁丟; //Field offset: 0x1A8
	private static readonly ProfilerMarker 丝丐丙丈丕下下七万; //Field offset: 0x1B0
	private static bool 丐不丐丆丒一丏丂世; //Field offset: 0x1B8
	[CompilerGenerated]
	private static Action<一世专丁丑丅不一丅> 丞丙丕丛丌不丐专专; //Field offset: 0x1C0
	internal static float 丑丌丅丟东丁丟上丂; //Field offset: 0x1C8
	internal static float 丟丄丑一东三丏丌丒; //Field offset: 0x1CC
	[CompilerGenerated]
	private static Action 世丟世丟丄丅三丗丝; //Field offset: 0x1D0
	internal static 丅丂丈丄丆丟专丟万 丝不丅丟丝丄与丏且; //Field offset: 0x1D8
	internal static 丅丂丈丄丆丟专丟万 丒丂世东三不丞丒丘; //Field offset: 0x1E0
	internal static 丅丂丈丄丆丟专丟万 三丑东一不丘丒上与; //Field offset: 0x1E8
	[CompilerGenerated]
	private static Action 上七丙丁专上三丙丒; //Field offset: 0x1F0
	[CompilerGenerated]
	private static Action<Int32> 七东丆专不世业上丑; //Field offset: 0x1F8
	internal static Dictionary<String, Single> 丘丝下丈丗下丙丘专; //Field offset: 0x200
	internal static Dictionary<String, Single> 丏三丄世万不丕世东; //Field offset: 0x208
	[CompilerGenerated]
	private static Action<Boolean> 丈丕与丈丘不且世丈; //Field offset: 0x210
	private static float 丂丙与七丏丞东丑三; //Field offset: 0x218
	private static float 丐下丏丒三不丘丞丞; //Field offset: 0x21C
	private static float 丙东丅丙专专丐丂丁; //Field offset: 0x220
	private static float 丆不一三三丑丕世丌; //Field offset: 0x224
	public static float detectAimRayLength; //Field offset: 0x228
	private static List<专东与丐丛丈丌丏丙> 一万下丁七一丄丂下; //Field offset: 0x230
	private static string 一丐丐且丏一丄三丘; //Field offset: 0x238
	private static string 三丄丕与一丌丈不丞; //Field offset: 0x240
	internal static string 与三丝丘丑万与丒丌; //Field offset: 0x248
	internal static string 万下丟丛丈业丘丌丕; //Field offset: 0x250
	internal static string 三丁丐专且与丛专丂; //Field offset: 0x258
	private static string 丏丈丞丛三丆丂丌丒; //Field offset: 0x260
	private static string 丘丙丘七三丏专下丄; //Field offset: 0x268
	private 三丗丝专丈丙与丂三 丌万丝专丒与业丈下; //Field offset: 0x30
	[SerializeField]
	internal bool useNewWeaponSystem; //Field offset: 0x38
	private 丕不丙丂丆七三不丁 丑丗丘丏且丐丅丒七; //Field offset: 0x40
	private 丝专不东丞丌丑丙丛 东丝丁东万丕丄丑东; //Field offset: 0x48
	internal GameObject 丟七丌万丝丑与丑丏; //Field offset: 0x50
	internal float 丘丄专丕丗下丗丞世; //Field offset: 0x58
	internal string 丅世三七专七丆丑丅; //Field offset: 0x60
	[CompilerGenerated]
	private GliderSettings <丕丕且七且专丌丟丏>k__BackingField; //Field offset: 0x68
	internal string 专丅丛万专与丏丆丆; //Field offset: 0x70
	private string 丏专丌三丛一丆丕且; //Field offset: 0x78
	private RoyaleAvatar 丒专万万丁丁丕丕丟; //Field offset: 0x80
	public List<GameObject> currentRoyaleAvatarBackElements; //Field offset: 0x88
	private bool 丄下业丑丛丄与与丏; //Field offset: 0x90
	internal GameObject 丟丆七丏丗丟业丆丌; //Field offset: 0x98
	internal bool 业丛丏且东下丟丙丛; //Field offset: 0xA0
	internal GameObject 三不丞丈丙丄万丘一; //Field offset: 0xA8
	private float 丏一丏丌丗丄不三七; //Field offset: 0xB0
	private float 世与万丌专且不丒世; //Field offset: 0xB4
	private Mesh 丟丈下与且东丅丄丟; //Field offset: 0xB8
	private Mesh 丒丗丕丄丑丅丂丟丕; //Field offset: 0xC0
	private Mesh 丁丐万七丛丗丏世丅; //Field offset: 0xC8
	private Transform[] 下丈丘且丒与丁下丘; //Field offset: 0xD0
	private Transform[] 丅不丟业七丄丕世丟; //Field offset: 0xD8
	private Transform[] 上世上东丈万世丞丗; //Field offset: 0xE0
	[SerializeField]
	private SkinnedMeshRenderer defaultArmsMeshRenderer; //Field offset: 0xE8
	private Coroutine 丘丒与丄东丌丄世下; //Field offset: 0xF0
	private Coroutine 下丂丛丐丅七丛丏丑; //Field offset: 0xF8
	public RuntimeAnimatorController defaultAnimatorController; //Field offset: 0x100
	private bool 七丙丌一丂丈丏与丙; //Field offset: 0x108
	private Coroutine 丘业丄丅丌与与东七; //Field offset: 0x110
	private bool 丁丛且丕专万业丌丆; //Field offset: 0x118
	private Transform 丟丂丙丑丂丟丈东丄; //Field offset: 0x120
	private Coroutine 丟丑丝丟东丏丑丞丕; //Field offset: 0x128
	private KeyValuePair<Int32, String> 丒丄且丝丝丂丑七专; //Field offset: 0x130
	private int 丄丁丑丂丈丅与丅丂; //Field offset: 0x140
	private readonly Dictionary<String, Int32> 东与丝业丂丛丄七七; //Field offset: 0x148
	private readonly Dictionary<String, Int32> 丁世丑下丑丙东丟东; //Field offset: 0x150
	[CompilerGenerated]
	private int <丞丆上七丈一丈下丗>k__BackingField; //Field offset: 0x158
	private Dictionary<String, PlayerMechBody> 丅且丄东丙丅且世丂; //Field offset: 0x160
	public EmojiChat battleEmojiHolder; //Field offset: 0x168
	private readonly Vector3 丆三丐与且上上专丑; //Field offset: 0x170
	private readonly Vector3 丈丘丌丆专丞丅丙丞; //Field offset: 0x17C
	public BoxCollider headCollider; //Field offset: 0x188
	public Transform headColliderPivot; //Field offset: 0x190
	public AudioClip healthUpSounds; //Field offset: 0x198
	public AudioClip ammoUpSound; //Field offset: 0x1A0
	[SerializeField]
	private GameObject[] royalePlayerBodyObjects; //Field offset: 0x1A8
	public Collider _aimCollider; //Field offset: 0x1B0
	public Collider _bodyAimCollider; //Field offset: 0x1B8
	public Collider _headAimCollider; //Field offset: 0x1C0
	internal 丑丁丏丝丗丁丛丈丈 与不东三七丝丛万丝; //Field offset: 0x1C8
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
	private readonly List<Renderer> 且丕与丘丗丏丝丅且; //Field offset: 0x218
	private readonly HashSet<Renderer> 三三丞专丒业丌丆丐; //Field offset: 0x220
	private float 上万丅丁丙三丄丏丕; //Field offset: 0x228
	private float 丏东丐丙丅丂不丒丐; //Field offset: 0x22C
	private bool 丒专下业丅下不七业; //Field offset: 0x230
	private bool 丌丆丕专丂丌丐上丛; //Field offset: 0x231
	private bool 丕三丈丘丞丁丘上七; //Field offset: 0x232
	private bool 丞丙东丞丈丗丏且丐; //Field offset: 0x233
	private Color 丑丌不丆且丁丞世世; //Field offset: 0x234
	private Color 丒丒丈专丛丁丙东一; //Field offset: 0x244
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
	public 丟东东丐下丌丈丆丕 WeaponShieldEffect; //Field offset: 0x3B8
	public GameObject likePrefab; //Field offset: 0x3C0
	public GameObject teammateDamageBuffParticles; //Field offset: 0x3C8
	private bool 丝丏七丑且丑丟丒丁; //Field offset: 0x3D0
	public PlayerConsumables consumables; //Field offset: 0x3D8
	internal string 丕丟丄丟丞丞丂丗丗; //Field offset: 0x3E0
	private GameObject 三上东专丐丄下万丟; //Field offset: 0x3E8
	[CompilerGenerated]
	private GameObject <丁且丈丅丙业三丘三>k__BackingField; //Field offset: 0x3F0
	private Coroutine 业专丞一上丞不丟丏; //Field offset: 0x3F8
	public bool isHideInHideFromMonster; //Field offset: 0x400
	private TimedVisualEffect 丅专业一丂丐且丅三; //Field offset: 0x408
	private ParticleSystem[] 丘丂丁丌三业业丙丆; //Field offset: 0x410
	private List<ParticleSystem[]> 丏万三丙业丏且一专; //Field offset: 0x418
	private Animation 且七七丘七丈丟丄丞; //Field offset: 0x420
	public Transform wingsPonint; //Field offset: 0x428
	private GameObject 下不上丒丛丑世丐下; //Field offset: 0x430
	private List<ParticleSystem> 业业一上业且丙丙东; //Field offset: 0x438
	public Transform jetPackPoint; //Field offset: 0x440
	private GameObject 下下丐丆一丙丑世万; //Field offset: 0x448
	internal Stopwatch 丄与丝丁丆丈丂专丂; //Field offset: 0x450
	private GameObject 丘丌东且世万专世与; //Field offset: 0x458
	private BearMechBody 七万丏丗丕不丕丑丒; //Field offset: 0x460
	public GameObject mechBearPoint; //Field offset: 0x468
	public AudioSource mechBearExplosionSound; //Field offset: 0x470
	public Transform myCameraContainer; //Field offset: 0x478
	public PlayerSynchStream myPersonNetwork; //Field offset: 0x480
	public Transform myPlayerTransform; //Field offset: 0x488
	public Transform myWeaponTransform; //Field offset: 0x490
	public PlayerScoreController myScoreController; //Field offset: 0x498
	public GameObject nickLabelContainer; //Field offset: 0x4A0
	public TextMesh nickLabel; //Field offset: 0x4A8
	private TextMeshBounds 丌业丟丗丘专三丝三; //Field offset: 0x4B0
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
	internal Material[] 不丝东丏世丝东丗丈; //Field offset: 0x588
	internal Material[] 七世不东东丅万丁丂; //Field offset: 0x590
	internal Material[] 丘不丘丈丄与万东三; //Field offset: 0x598
	internal Material[] 丒丅专丄丆上丞丝东; //Field offset: 0x5A0
	internal Shader[] 下丈丌上丞下丂丑丄; //Field offset: 0x5A8
	internal Int32[] 丄业丂丝丐丐三不丑; //Field offset: 0x5B0
	internal Material[] 丏丕丅丛丈丕不丈丝; //Field offset: 0x5B8
	internal Shader[] 丟丕与丌与丁丘专丕; //Field offset: 0x5C0
	internal Int32[] 万与丑三业丈世丞丙; //Field offset: 0x5C8
	internal Material[] 七丏丕丅丐丛丏丄丛; //Field offset: 0x5D0
	internal Material[] 且专丒丕丏丏丅万丌; //Field offset: 0x5D8
	internal Material[] 丝丘业丁丘丁丝丈丈; //Field offset: 0x5E0
	internal GameObject 且丈且丏一东与万东; //Field offset: 0x5E8
	internal float 业不丘上丛专丞丂丝; //Field offset: 0x5F0
	internal bool 丂与三东丄上万丛丈; //Field offset: 0x5F4
	internal bool 丕丄丄且丁不上万丂; //Field offset: 0x5F5
	internal StoreKitEventListener 上丕丂丕丅丙东上丛; //Field offset: 0x5F8
	[CompilerGenerated]
	private Action<String> 丈万丈丙丂丐丄且与; //Field offset: 0x600
	internal GameObject 丟丁不丈下丂丙与丆; //Field offset: 0x608
	internal Texture 丘三下业丌丑七丌万; //Field offset: 0x610
	internal int 专不丏丄丐丌丅丈丝; //Field offset: 0x618
	internal int 丘丛三一不世专七丟; //Field offset: 0x61C
	internal int 丑世且丞丞丛丛东丒; //Field offset: 0x620
	internal int 不与七丕丏一丁丒丄; //Field offset: 0x624
	internal int 世丕丄丅丟丟万丁丏; //Field offset: 0x628
	internal Vector3 丑七下世丞下丛丛丄; //Field offset: 0x62C
	internal float 丗丟且不且不一七丆; //Field offset: 0x638
	internal float 丂丅七丕丒丂丈丌七; //Field offset: 0x63C
	internal int 下丈下一丌万丟丆七; //Field offset: 0x640
	internal GameObject 专丙丆上丛丏丛七丌; //Field offset: 0x648
	internal int 上且丐下丕丕丅丗不; //Field offset: 0x650
	private string 丐下世丂丏丝业世丒; //Field offset: 0x658
	internal int 丑下专丗丘丅丐丗丛; //Field offset: 0x660
	internal float 丁丐丁下丆丕丄丄丅; //Field offset: 0x664
	internal FlagController 上丏下丘东专东丞东; //Field offset: 0x668
	internal FlagController 丟不丈丄一丒丟丆丟; //Field offset: 0x670
	internal FlagController 万一丄一上与丗丛专; //Field offset: 0x678
	internal List<WeaponBonusItem> 丙丄丈丞丁丝丟丈上; //Field offset: 0x680
	[SerializeField]
	internal List<EffectBones> effectObjects; //Field offset: 0x688
	internal List<Int32> 丛万丘丌丙丙丏丅丒; //Field offset: 0x690
	internal HashSet<PickUpObject> 业业丐不丙下丆丟丒; //Field offset: 0x698
	internal List<ChestBatleRoyale> 三丘丛丌丆丕丑丙三; //Field offset: 0x6A0
	internal Transform 丈丛业丄丕丌丟丟业; //Field offset: 0x6A8
	internal InGameGUI 丈丂丄丐丁丑专丌东; //Field offset: 0x6B0
	public float delayForHideChargeBar; //Field offset: 0x6B8
	internal float 丘业丕丈七七丛丘三; //Field offset: 0x6BC
	internal bool 三丈业东丄丏一不丄; //Field offset: 0x6C0
	internal bool 三与世丝丘业东三丑; //Field offset: 0x6C1
	internal bool 下丄丄丞丛下丟丏丏; //Field offset: 0x6C2
	private bool 丛丘万丝丘丏东三下; //Field offset: 0x6C3
	internal bool 丟一丄三丒丒丆七一; //Field offset: 0x6C4
	internal bool 丁且丘世专丏一丌专; //Field offset: 0x6C5
	internal bool 丘丘且万丛世下丙七; //Field offset: 0x6C6
	internal bool 不丘专丛丄丑丘丅一; //Field offset: 0x6C7
	internal bool 丘丅万丂不专丈且丒; //Field offset: 0x6C8
	[CompilerGenerated]
	private float <一丒万丈七一丆丐丐>k__BackingField; //Field offset: 0x6CC
	private bool 丄丘下丝一且丙丄一; //Field offset: 0x6D0
	internal bool 且丅东丈丟与三世专; //Field offset: 0x6D1
	internal bool 丙丑丈三丕丐东丟丘; //Field offset: 0x6D2
	internal bool 与丙丐丌三丛丂丁三; //Field offset: 0x6D3
	internal bool 丙丏且丅一丟东丛丕; //Field offset: 0x6D4
	internal bool 一丒与丛丝丈丄七丂; //Field offset: 0x6D5
	internal bool 丒丁丙丌丕丛万丘万; //Field offset: 0x6D6
	private bool 丕丗一丐万丙丞下丁; //Field offset: 0x6D7
	internal bool 丈专丟丄丕丒世且丈; //Field offset: 0x6D8
	private bool 丘丑丕上丅且丞丘丌; //Field offset: 0x6D9
	private bool 丟专丅不世东且专业; //Field offset: 0x6DA
	internal bool 万丐丝三且丁七世丐; //Field offset: 0x6DB
	internal bool 丂丘专丕丞东丕三丆; //Field offset: 0x6DC
	internal bool 世一专丕万丛丞丏丛; //Field offset: 0x6DD
	internal bool 丁一万丂七与丗一丌; //Field offset: 0x6DE
	internal bool 丄万丆丕业丆七丌丑; //Field offset: 0x6DF
	internal bool 丙丑与七丟丆丆丑丗; //Field offset: 0x6E0
	internal bool 丐丟世不且下丘丅专; //Field offset: 0x6E1
	internal bool 丙丄三丘丅丟一七丞; //Field offset: 0x6E2
	internal bool 丟丗丙上丄丏世丈万; //Field offset: 0x6E3
	internal bool 七世丕丝丝丆东丂丂; //Field offset: 0x6E4
	internal bool 丈七东专业丏三丗丘; //Field offset: 0x6E5
	private bool 三上丁东丙丘丌三下; //Field offset: 0x6E6
	internal bool 不万丛丝丗不丄一世; //Field offset: 0x6E7
	internal 丕三东且丝丂三上专[] 专丛丅丘丄丐丆丙不; //Field offset: 0x6E8
	internal float 丑不丛业不与三丂不; //Field offset: 0x6F0
	[HideInInspector]
	internal Vector3 专下丐丑丟且丐与丗; //Field offset: 0x6F4
	[HideInInspector]
	internal bool 下与不万丘丝丑世上; //Field offset: 0x700
	[HideInInspector]
	internal Quaternion 丞丘丌与上丕下世专; //Field offset: 0x704
	internal float 世丟丐丝丄下丑丞丒; //Field offset: 0x714
	internal 丅丂丈丄丆丟专丟万 业丁不丈丒丛丗业丞; //Field offset: 0x718
	internal List<且丑不丈丟且业七专> 丙丒丏丟丂丞万丘丌; //Field offset: 0x720
	internal int 不丗丑三七丙世三丕; //Field offset: 0x728
	internal Transform 丄三一丌丗丞丈丗七; //Field offset: 0x730
	internal GameObject 世七丞丐丐丟丝且与; //Field offset: 0x738
	private bool 丐丄丁丟丝下一与丄; //Field offset: 0x740
	private WeaponContainer 且一丘丝丟专三丗一; //Field offset: 0x748
	private WeaponSounds 丈丒七丛一丏丘丗丄; //Field offset: 0x750
	internal 七与七丐丛丌丄丝丁 且丕不一上丂丐不丅; //Field offset: 0x758
	internal 万丗丕丅下丙丏不丛 与丄丐丄丂丄丐三上; //Field offset: 0x760
	internal 万丕三下丞丛世丄丑 世丝且业丑丕丈丄丒; //Field offset: 0x768
	[CompilerGenerated]
	private int <丝且七丁世上丗专丗>k__BackingField; //Field offset: 0x770
	internal PlayerDamageable 丙丒丅丗丗丅丗丗不; //Field offset: 0x778
	internal FlagController 丟丟万丏东丒丏丗丅; //Field offset: 0x780
	internal string 万七世上丕丐丟与业; //Field offset: 0x788
	internal NetworkStartTable 丘七丁丆东丗丐丒三; //Field offset: 0x790
	internal int 不丐丐专丗丂且专万; //Field offset: 0x798
	[SerializeField]
	internal SkinName mySkinName; //Field offset: 0x7A0
	internal GameObject 丈丗丌丄丗丝与东丘; //Field offset: 0x7A8
	internal string 业丟丕丅丁丗不丏与; //Field offset: 0x7B0
	internal NetworkStartTableNGUIController 丒且丒万丄丌丏且丕; //Field offset: 0x7B8
	internal string 丗与丝七丐丒一丄丒; //Field offset: 0x7C0
	internal Player_move_c 丕丗丝丒一丏丟一丝; //Field offset: 0x7C8
	internal Texture 万上万丈丈丕丌丁丅; //Field offset: 0x7D0
	internal Player_move_c 业丈丐三丌丘丏丙丄; //Field offset: 0x7D8
	internal GameObject 丘不丅丐丛万丏丈丛; //Field offset: 0x7E0
	internal int 上丄丝三丘丟下丒业; //Field offset: 0x7E8
	internal int 丐丙七丄丁一丝与丅; //Field offset: 0x7EC
	internal int 丂业丗万丑不丙丗丆; //Field offset: 0x7F0
	internal bool 一且一与七世丗丛丈; //Field offset: 0x7F4
	internal bool 丟丅丘丅三万一三丞; //Field offset: 0x7F5
	internal bool 万丗丄丛丙万丞上丁; //Field offset: 0x7F6
	internal float 丂下东且丙专丁东七; //Field offset: 0x7F8
	internal bool 世专不与与丈丘三丝; //Field offset: 0x7FC
	internal bool 丗丕世丄丂与丌丛丙; //Field offset: 0x7FD
	internal int 丘丏三丈丆丐丗丒丑; //Field offset: 0x800
	internal int 下丈丂一业与且下丝; //Field offset: 0x804
	internal PixelView 丗丂与丅下丙丂丕丕; //Field offset: 0x808
	internal float 丂万一丝且丕丞三丈; //Field offset: 0x810
	internal float 丏丛丒业万与万三专; //Field offset: 0x814
	internal string 下丟丂丑业丆丒且东; //Field offset: 0x818
	internal bool 丟丒丛三东专丕丞丐; //Field offset: 0x820
	internal Single[] 丕丞丐丝丌七丕三丁; //Field offset: 0x828
	internal float 世丄丈丕丈七丘丝丏; //Field offset: 0x830
	internal float 丈丝丄丕丒丆下丒不; //Field offset: 0x834
	internal float 丏丛丝丁东丆万丅丘; //Field offset: 0x838
	internal float 丆丘且丂丁丅丄万丝; //Field offset: 0x83C
	internal TrainingController 东七不丒东丝丑一上; //Field offset: 0x840
	internal string 丞丝丑丑丘且专上不; //Field offset: 0x848
	internal int 东上万与专万世丒不; //Field offset: 0x850
	internal visibleObjPhoton 丛丌丒上东丁业三丅; //Field offset: 0x858
	internal bool 丈东世丟东丌万一丌; //Field offset: 0x860
	internal ZombiManager 丒丐丕丐丕丛丝不不; //Field offset: 0x868
	internal GameObject[] 丞不丏丘且丙世丅丞; //Field offset: 0x870
	internal List<SetPosInArmor> 丏丝丕丂丅东世丐丗; //Field offset: 0x878
	private WeaponManager 丄丟丅不丛丁丐且丄; //Field offset: 0x880
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x888
	private bool 丙世且丟七上不三丝; //Field offset: 0x890
	private Single[] 下丗下万丏丄丂丑且; //Field offset: 0x898
	private float 业丏东不世且丌丂丕; //Field offset: 0x8A0
	private Single[] 东丒丌丏东且丂丙丂; //Field offset: 0x8A8
	private Coroutine 丑专丄不丕一世丏丄; //Field offset: 0x8B0
	private bool 丐专不一万丄下丗一; //Field offset: 0x8B8
	private bool 七丟且丞丞丘丝丝丌; //Field offset: 0x8B9
	private GameObject 业丄丅丒丁丛丗丌丈; //Field offset: 0x8C0
	private PortalForPlayerController 且丗丒丑丑七丒丐万; //Field offset: 0x8C8
	private bool 下丏东丅专丛与下丙; //Field offset: 0x8D0
	private bool 丈三丙世丟丄丈专丏; //Field offset: 0x8D1
	private 丅丂丈丄丆丟专丟万 业丗丒业与上丐东丄; //Field offset: 0x8D4
	private 丅丂丈丄丆丟专丟万 上丗下不下丟丘丒丁; //Field offset: 0x8DC
	private readonly 七三丈丅三七丂丈一 七丏上丁丅下丒丕东; //Field offset: 0x8E8
	private float 丙不七且丘三世丕丛; //Field offset: 0x8F0
	private int 丘丟丙丗丅丐东三丏; //Field offset: 0x8F4
	private int 与一且丂丈且丂丅业; //Field offset: 0x8F8
	private bool 丗丈丁丕下不七且丟; //Field offset: 0x8FC
	private Pauser 丝丂三东丝丗丙丝丏; //Field offset: 0x900
	private List<ParticleSystem[]> 不且东七丙丁丌丟丏; //Field offset: 0x908
	private float 三丏与丄丕专丟丈丘; //Field offset: 0x910
	private string 丘丛专丒且丟下丛丏; //Field offset: 0x918
	private string 不丙世丅丛丛丑丅丛; //Field offset: 0x920
	private float 丆下上丐一丆东丁世; //Field offset: 0x928
	private float 业一丄丞且丄丞丈丒; //Field offset: 0x92C
	private float 丒三三丈业丟丟东丄; //Field offset: 0x930
	private GameObject 丕七且丟且丕七上丁; //Field offset: 0x938
	private GameObject 丘丗下丆丛一不丁丂; //Field offset: 0x940
	private GameObject 不丗丑丝丝不一丒丙; //Field offset: 0x948
	private string 丄一丌万丛丌丏丏丝; //Field offset: 0x950
	private string 丛丟不丆七三丏丗三; //Field offset: 0x958
	private Vector3 丌与丟与丟下丄上丄; //Field offset: 0x960
	private Quaternion 丑世丏丏不三世与下; //Field offset: 0x96C
	private bool 丐丛丏丄丂与丝丙一; //Field offset: 0x97C
	private string 丈丈丄丘丞丝丞丐丙; //Field offset: 0x980
	private string 万万丏专且万丙不万; //Field offset: 0x988
	private int 丞丈丅丕丗下上丟丒; //Field offset: 0x990
	private Int32[] 且与丘丐丙下丆丘丈; //Field offset: 0x998
	public Dictionary<String, Int32> counterSerialsWeapons; //Field offset: 0x9A0
	public Dictionary<String, Int32> counterHeadshotsSerialsWeapons; //Field offset: 0x9A8
	private int 丝丕丑专丑三丗丕丂; //Field offset: 0x9B0
	private int 三丆世一丈丐上丈且; //Field offset: 0x9B4
	private 丞业丛丛丂丛丗世一 丘丌七丄丂三不丟丒; //Field offset: 0x9B8
	private string 业上丘丆万上丑丘万; //Field offset: 0x9C0
	private int 丒丁专丙且丐上七丘; //Field offset: 0x9C8
	private 丞丟东丕丞下一丛丘 三丟丛丞业丗业丄专; //Field offset: 0x9D0
	private GameObject 丐丈丂丒世丂三丐万; //Field offset: 0x9D8
	private ExperienceController 丝丄丛丂丏一七东丗; //Field offset: 0x9E0
	internal int 丄业丘专丘与丆三丗; //Field offset: 0x9E8
	private int 丛丟丄世丟世三且业; //Field offset: 0x9EC
	private readonly String[] 业一丙丏专世万丗丏; //Field offset: 0x9F0
	private bool 业丑丘一不丟丌丁丟; //Field offset: 0x9F8
	private 丅丂丈丄丆丟专丟万 七丐世丄东丏下丑丅; //Field offset: 0x9FC
	[SerializeField]
	private ImpactReceiver _impactReceiver; //Field offset: 0xA08
	private float 丁且三丐丙七丌丗丒; //Field offset: 0xA10
	private string 丑丒丅丄丆丏丒不专; //Field offset: 0xA18
	private string 丐丆业丟丘东七丒丕; //Field offset: 0xA20
	private string 丅下丘丛丟丐丐丝万; //Field offset: 0xA28
	private string 业与万专专丏丆丁业; //Field offset: 0xA30
	private string 世丈万丅业丂丈丗万; //Field offset: 0xA38
	private string 丛丕世丆丘万上万丆; //Field offset: 0xA40
	private bool 七七万业一丄丗丅一; //Field offset: 0xA48
	private bool 丛丈丕丅丝专世丑丟; //Field offset: 0xA49
	private bool 丁不万丅丝万上丏丄; //Field offset: 0xA4A
	private bool 丕与丟不丒丑丛三七; //Field offset: 0xA4B
	private bool 丁丙世丌与丟丟三一; //Field offset: 0xA4C
	private bool 专丟丛万与世且且丒; //Field offset: 0xA4D
	private bool 七不丄三丅丅丆丘丞; //Field offset: 0xA4E
	private bool 一不丟万丕丌丄与东; //Field offset: 0xA4F
	private bool 丛丅丕丅不丕与东丐; //Field offset: 0xA50
	private bool 不丟丌上丁丝一与一; //Field offset: 0xA51
	private bool 丟丝世世一业不业与; //Field offset: 0xA52
	private bool 东丈丄丞丏丝丒与丌; //Field offset: 0xA53
	private Vector3 丆丅丕丒三丝不丟且; //Field offset: 0xA54
	private float 丏丄丞一丅与丌丁七; //Field offset: 0xA60
	private NJGMapItem 丝丗丟丑丛丘丅丅丒; //Field offset: 0xA68
	private bool 丂丝丑丑丐专丒丄丕; //Field offset: 0xA70
	private GameObject 下丑与丈丘一下一且; //Field offset: 0xA78
	private float 丂丞丈丁丞丙不三丁; //Field offset: 0xA80
	private 丅丂丈丄丆丟专丟万 专不丐世丝丟丈丏丙; //Field offset: 0xA84
	private 丅丂丈丄丆丟专丟万 丒上世上丘且三且丑; //Field offset: 0xA8C
	private int 上丟丝不丞丘且丄丞; //Field offset: 0xA94
	private float 一丞与丌三世万丐丄; //Field offset: 0xA98
	private float 丁丅丌与丑丝丆万丌; //Field offset: 0xA9C
	private Color[] 丂丗丑东丅万业上与; //Field offset: 0xAA0
	private int 万丁丕丑丌丙丛丆丁; //Field offset: 0xAA8
	private Shader[] 丆丞丌丒不丒丘丌上; //Field offset: 0xAB0
	private Material 下业与一丞丂丁丛丟; //Field offset: 0xAB8
	private Material[][] 不丕丒丂丟丝世丙丐; //Field offset: 0xAC0
	private MinMaxGradient[] 与丘专丘丛丝不不不; //Field offset: 0xAC8
	private List<MinMaxGradient[]> 丟丕业丙丘丕丈丕专; //Field offset: 0xAD0
	private int 与丑丑丗丝丛东丞丂; //Field offset: 0xAD8
	private List<丛东丘丒丐丘丂一东> 丝丏万丄丏丕丑丛丅; //Field offset: 0xAE0
	internal List<GameObject> 丆丒丛不且丑丟丗丛; //Field offset: 0xAE8
	internal string 丝万丗丈万丑丝丟且; //Field offset: 0xAF0
	private Coroutine 上丈丐万丐丛不丞不; //Field offset: 0xAF8
	private Coroutine 丑丑七与万丙上上世; //Field offset: 0xB00
	private int 丛与万下丆丕丙丛丁; //Field offset: 0xB08
	private List<Rocket> 丏丅丒丗与丗丟丁丕; //Field offset: 0xB10
	private int 七丁下三丂东丆三下; //Field offset: 0xB18
	private bool 丌丂丒丅与丘丘丄丛; //Field offset: 0xB1C
	private int 丘丄三东万丅丑丕万; //Field offset: 0xB20
	private Coroutine 万丁丌丑七七丈一丝; //Field offset: 0xB28
	[SerializeField]
	private float shoulderZoomCamDistance; //Field offset: 0xB30
	[SerializeField]
	private float shoulderZoomCamSpeed; //Field offset: 0xB34
	[SerializeField]
	private float shoulderZoomFovChangeSpeed; //Field offset: 0xB38
	private bool 丈七与专丂三丆丏下; //Field offset: 0xB3C
	private bool 丛下三丌丌丁与丞丄; //Field offset: 0xB3D
	private bool 丐丏一丞丈丒丆丂世; //Field offset: 0xB3E
	private bool 丙丘丈丙丅业丁丁丗; //Field offset: 0xB3F
	private bool 丄万丛不丞世上丟丙; //Field offset: 0xB40
	private Shader 丈下专丟下且七丙世; //Field offset: 0xB48
	private Vector3 世丅一丐丐丆丏丌业; //Field offset: 0xB50
	internal float 世丂丕上专专业丐丒; //Field offset: 0xB5C
	private float 丞丂一丄世不丟七七; //Field offset: 0xB60
	private float 专丒一东丂世丁三万; //Field offset: 0xB64
	private float 下与丞专三丄丘丛丞; //Field offset: 0xB68
	private float 丛下且丘丒丅不丂丝; //Field offset: 0xB6C
	private float 且丏丙三丘丟丐丁丁; //Field offset: 0xB70
	private float 丞丟一丑丞不丒七下; //Field offset: 0xB74
	private Dictionary<String, Int32> 丂丆丆丆丛丏丕七丑; //Field offset: 0xB78
	private Color 丗丆一丟不万丘且下; //Field offset: 0xB80
	private Color 东与七丌丄丅丏丝丂; //Field offset: 0xB90
	[SerializeField]
	private Vector3 sniperZoomWeaponPositionFPS; //Field offset: 0xBA0
	[CompilerGenerated]
	private bool <丝三东丅万丞三丄专>k__BackingField; //Field offset: 0xBAC
	[CompilerGenerated]
	private float <丐世万丞不丞丐丝丂>k__BackingField; //Field offset: 0xBB0
	[CompilerGenerated]
	private int <丘东与丌下世下一丘>k__BackingField; //Field offset: 0xBB4
	internal Dictionary<Int32, Single> 丐且丑且万丈三一业; //Field offset: 0xBB8
	internal int 万不一丁丌七上丘丟; //Field offset: 0xBC0
	private bool 丑丆丗丐丄丌丟丄世; //Field offset: 0xBC4
	private bool 下丑世丐丕丈三丅丆; //Field offset: 0xBC5
	internal PlayerBotController 丘丒丁专不下丏丞丝; //Field offset: 0xBC8
	private AudioSource 丐丏七丐丐丛丆丟丝; //Field offset: 0xBD0
	private AudioSource 丑丆丙且丆丟下与丅; //Field offset: 0xBD8
	private List<Int32> 丅不丏丗三丞上且丑; //Field offset: 0xBE0
	private bool 上七七丂丕丅且不下; //Field offset: 0xBE8
	private float 东世万丑丏丌不业丄; //Field offset: 0xBEC
	private bool 丁丂专业丈与业三七; //Field offset: 0xBF0
	private float 丈丐丘不丂不丛世丆; //Field offset: 0xBF4
	private float 七丒业万丙丏丟丙丙; //Field offset: 0xBF8
	private bool 丘世一专丝丐丛不专; //Field offset: 0xBFC
	private Vector3 丌万上世业丑丂丆不; //Field offset: 0xC00
	private Coroutine 丙丗丏业且万丒世一; //Field offset: 0xC10
	[CompilerGenerated]
	private bool <下丗丙不丒丗丛丗下>k__BackingField; //Field offset: 0xC18
	private bool 丝业丛上三丒丝丌丏; //Field offset: 0xC19
	[CompilerGenerated]
	private bool <丕业丐专丏丕丞丘丕>k__BackingField; //Field offset: 0xC1A
	[CompilerGenerated]
	private PetEngine <丂东丏专丏丂业东丕>k__BackingField; //Field offset: 0xC20
	[CompilerGenerated]
	private GraffitiManager <丛丄丙丒丛东丕专三>k__BackingField; //Field offset: 0xC28
	internal int 丗业丆丝且不业丅丐; //Field offset: 0xC30
	internal int 丑不七业丌且丄丄不; //Field offset: 0xC34
	[CompilerGenerated]
	private BattleRoyalZoneChecker <专丆与一丘世丟七一>k__BackingField; //Field offset: 0xC38
	private float 丄丗丝丘丆上丄上且; //Field offset: 0xC40
	public Dictionary<Int32, Int32> weaponsKills; //Field offset: 0xC48
	private Dictionary<String, Int32> 丐东丑下万丐丅与东; //Field offset: 0xC50
	internal bool 丙不万一丌丞丗与与; //Field offset: 0xC58
	internal 丛丆丒丗专丙万丟丁 七万下丂丟业丅三三; //Field offset: 0xC60
	public 丞丟东丕丞下一丛丘[] charWeapon; //Field offset: 0xC68
	public 丞丟东丕丞下一丛丘 charWeaponCurrent; //Field offset: 0xC70
	public 丞丟东丕丞下一丛丘[] extractionWeapon; //Field offset: 0xC78
	public 丞丟东丕丞下一丛丘 extractionWeaponCurrent; //Field offset: 0xC80
	private bool 万与丕丕丟不丑丝丞; //Field offset: 0xC88
	private bool 丁丈上一与丈丞丂丐; //Field offset: 0xC89
	private bool 上丘万丏一丕丝东万; //Field offset: 0xC8A
	private Coroutine 丑丈丒丑丆世下丁丗; //Field offset: 0xC90
	[CompilerGenerated]
	private 七上丕丞丗丁世万专 专丝丅专丕丐丕丛下; //Field offset: 0xC98
	[CompilerGenerated]
	private Action<Boolean> 三丆万丒丆丟丟且丟; //Field offset: 0xCA0
	private bool 与丏下专丗丅丏丞丅; //Field offset: 0xCA8
	private Coroutine 丈丅丈丌专丂丆丛丑; //Field offset: 0xCB0
	private Coroutine 一丑丒丙丝丈丁丕丟; //Field offset: 0xCB8
	[CompilerGenerated]
	private EventHandler<EventArgs> 丑丛丕与丄不丆专丘; //Field offset: 0xCC0
	internal 万丐万丁丞丌丕世且 业丕丒丐且三丑下丅; //Field offset: 0xCC8
	private Coroutine 业且下丂丝丅丁丏七; //Field offset: 0xCD0
	private Coroutine 三丌丙丒丘与丝下世; //Field offset: 0xCD8
	private bool 丂上世丒丐丝丌丐丐; //Field offset: 0xCE0
	private bool 丝三三与丕不世业万; //Field offset: 0xCE1
	private Coroutine 东七丏下丅世丗丟丟; //Field offset: 0xCE8
	private AudioSource 丅且丁一丗下丟丈丏; //Field offset: 0xCF0
	internal bool 丏丌丘下上丒丄专丗; //Field offset: 0xCF8
	internal float 丌丟不上丕一丕丆丌; //Field offset: 0xCFC
	internal float 丛东丏下一且丌一东; //Field offset: 0xD00
	internal float 下丕一丝丁丕且三丕; //Field offset: 0xD04
	private Coroutine 丑丛丈丂丏丌下与丅; //Field offset: 0xD08
	private string 七丄与三上三业七上; //Field offset: 0xD10
	private 万丝三丐丙下丅万丌 七东丁东丄丗丝丝丌; //Field offset: 0xD18
	private float 不东一丟业专专丈不; //Field offset: 0xD20
	private float 与且万丌丟不丑下丞; //Field offset: 0xD24
	private float 丄且专世丙丞下丈业; //Field offset: 0xD28
	private float 丙丙丝东一丄上丝丕; //Field offset: 0xD2C
	private float 丝一丞且丐丕丈世丑; //Field offset: 0xD30
	private float 三丑业上东世丈一不; //Field offset: 0xD34
	[SerializeField]
	private AudioClip[] monsterRoar; //Field offset: 0xD38
	[SerializeField]
	private AudioClip killedByMonster; //Field offset: 0xD40
	[SerializeField]
	private List<丕上丆且丂丂下万不> monsterMutations; //Field offset: 0xD48
	private Vector3 丒三丂丂丄且丗丂丅; //Field offset: 0xD50
	private Quaternion 丆丌三丝丈丈七与丝; //Field offset: 0xD5C
	[HideInInspector]
	public bool isMoving; //Field offset: 0xD6C
	private bool 不丝万丑丙上丐丐专; //Field offset: 0xD6D
	private bool 七丁丑丌下丈丐丞业; //Field offset: 0xD6E
	public float currentDelayTimer; //Field offset: 0xD70
	internal bool 丒上业丝世丄丛东丝; //Field offset: 0xD74
	internal bool 丄丌丆丛丞且丅不丝; //Field offset: 0xD75
	private bool 丏下丂丘七丗丘丈丕; //Field offset: 0xD76
	public bool IsWeaponDelay; //Field offset: 0xD77
	public float WeaponDelayTimeForFireButton; //Field offset: 0xD78
	internal HashSet<Player_move_c> 丗丗业一丆丟丏七丕; //Field offset: 0xD80
	internal 专东与丐丛丈丌丏丙 丟丁丅丙业丁一丒丞; //Field offset: 0xD88
	private Coroutine 丏丄丒丑丌专丑三丌; //Field offset: 0xD90
	internal bool 丗不不丐丏丂不世七; //Field offset: 0xD98
	internal WorldPosIndicationItem 丗专不业丅丙丅三丞; //Field offset: 0xDA0
	private Color 与丄丕丘世丘七丞三; //Field offset: 0xDA8
	private Material 三丒专世丁丑且丆丙; //Field offset: 0xDB8
	private Material 不东七丏上丛丏丌丏; //Field offset: 0xDC0
	private Material 丄丘世丁丞丌丁丌丟; //Field offset: 0xDC8
	public Material nickLabelDefaultMaterial; //Field offset: 0xDD0
	public Material nickLabelThroughWallMaterial; //Field offset: 0xDD8
	private Renderer 丒丛丐丄东丅丌丌丈; //Field offset: 0xDE0
	internal bool 东丑丕丟一丛丝丄丌; //Field offset: 0xDE8
	private float 万丕丗丙上专丌丙七; //Field offset: 0xDEC
	private 丞专丏上下丑世世专 不不丁万与七丘丐东; //Field offset: 0xDF0
	private Vector3 三下丒丞丛世丑丗丅; //Field offset: 0xDF4
	internal float 丄丞一三丂丘丑业七; //Field offset: 0xE00
	private int 不且丕丁丗且且专丐; //Field offset: 0xE04
	private int 丂丌丕专万且丒丆七; //Field offset: 0xE08
	private float 业丏不世丟丘丘七丗; //Field offset: 0xE0C
	private readonly Dictionary<且与三东万丆世丅世, Coroutine> 丂东业丕且丂丘丟丏; //Field offset: 0xE10
	private readonly Dictionary<且与三东万丆世丅世, PlayerEffectSettings> 丕下下七专且万丌丛; //Field offset: 0xE18
	private Coroutine 丆丁丐上上丗东一丆; //Field offset: 0xE20
	public float gadgetReflectorCoeff; //Field offset: 0xE28
	private Coroutine 丙世专丄丘丙上丗丄; //Field offset: 0xE30
	private InvisExcludeConfig 三丄专丕丅丑丙七丁; //Field offset: 0xE38
	private List<丒丟丑丅一丐一丞且> 丈丒丒上丏丘丑丟三; //Field offset: 0xE40
	private List<丒丟丑丅一丐一丞且> 且丗丝东业下一丏丝; //Field offset: 0xE48
	private Vector3[] 丏丅丗丂专丒且丄丒; //Field offset: 0xE50
	private Quaternion[] 东丛丝业丙世专丅丒; //Field offset: 0xE58
	private Quaternion[] 下一丈丂丞东下不下; //Field offset: 0xE60
	private bool 丈东丒丛丐丘专丟业; //Field offset: 0xE68
	private int 丘业丒万业不丌丒丞; //Field offset: 0xE6C
	private float 丑下丆下业丌丄丑丙; //Field offset: 0xE70
	private float 丕丒专与七丘上丏业; //Field offset: 0xE74
	private float 丙万与丐一一丟丒丂; //Field offset: 0xE78
	private float 丑丕丆丙丙丁丌且丙; //Field offset: 0xE7C
	private int 专下丙东丈丈丟丄丗; //Field offset: 0xE80
	private float 三丗丌丄三丒丁丑不; //Field offset: 0xE84
	public AudioClip mushroomActivationSound; //Field offset: 0xE88
	public AudioClip mushroomShotSound; //Field offset: 0xE90
	private float 丗丛丁丄丕丙下丑丞; //Field offset: 0xE98
	private bool 丒东上丐丈丌且业丘; //Field offset: 0xE9C
	private float 丁一万丕七丄丂与东; //Field offset: 0xEA0
	internal string 丛丑丝三丐专丈丙丆; //Field offset: 0xEA8
	internal string 丏三一七丈与专三丆; //Field offset: 0xEB0
	private RayAndExplosionsStackItem 丏丒丝丌且丁且丏专; //Field offset: 0xEB8
	private GadgetAudioComponent 不丑丞丕丝丗丛世上; //Field offset: 0xEC0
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
	private bool 丑东且丑丐丂丆上七; //Field offset: 0xF20
	private GameObject 东丙丆不丞万丛丌丑; //Field offset: 0xF28
	private GameObject 丄且丁与万丌丕丕丙; //Field offset: 0xF30
	private GameObject 丁上业丗丌丝不与丆; //Field offset: 0xF38
	private GameObject 业丁丑不丏世丝丛丑; //Field offset: 0xF40
	private GameObject 丈三丐丙丄世丟丑丕; //Field offset: 0xF48
	private GameObject 丛丛丘与丐丄一且丂; //Field offset: 0xF50
	private GameObject 不丄丅一且丝丆世丏; //Field offset: 0xF58
	private GameObject 丈且丕丐一丐丑丏丄; //Field offset: 0xF60
	private GameObject 丈丑丂丞万丄上不丙; //Field offset: 0xF68
	private GameObject 不东不丏丒丂与丂丒; //Field offset: 0xF70
	private GameObject 三丆丝丕丌丙三且专; //Field offset: 0xF78
	private GameObject 丒丑丂与丈上丒丈丞; //Field offset: 0xF80
	private GameObject 丆丛丒不丑七丝且丂; //Field offset: 0xF88
	internal bool 丝一丏丗丄专与丏业; //Field offset: 0xF90
	internal bool 丗丆丞丗丏丛丘丂丐; //Field offset: 0xF91
	internal Vector3 丁且万丙丟下丟丘丒; //Field offset: 0xF94
	private PlayerMechBody 丈丐丘丘丌丕丅丗丕; //Field offset: 0xFA0
	private PlayerMechBody 丅丈丐且且丟丗丞丕; //Field offset: 0xFA8
	private PlayerMechBody 丑与丂下丘且丛丈丌; //Field offset: 0xFB0
	private PlayerMechBody 上丈丄业一上且丟丘; //Field offset: 0xFB8
	private PlayerMechBody 且丐丂丛下丛丁业丟; //Field offset: 0xFC0
	private PlayerMechBody 东丄丁丄丞世丙不下; //Field offset: 0xFC8
	[HideInInspector]
	internal PlayerMechBody 丛丁七世与世丏世丆; //Field offset: 0xFD0
	private 万丕三下丞丛世丄丑 丟丏丑丄丒丂专丕业; //Field offset: 0xFD8
	[HideInInspector]
	internal 丞业丛丛丂丛丗世一 丟专丆丘三丕业不世; //Field offset: 0xFE0
	[CompilerGenerated]
	private bool <下丘丆丟专丟且丅丏>k__BackingField; //Field offset: 0xFE8
	[CompilerGenerated]
	private bool <丌丞下三七丕东东一>k__BackingField; //Field offset: 0xFE9
	internal bool 丒三丝丈丞不丄七丏; //Field offset: 0xFEA
	internal bool 丅且丏丌上一丕丟丈; //Field offset: 0xFEB
	internal bool 丈丗丌下丞东丄不丞; //Field offset: 0xFEC
	[CompilerGenerated]
	private bool <万丘丁丝且丈丛下丙>k__BackingField; //Field offset: 0xFED
	[CompilerGenerated]
	private float <丒丙三丝与业丑丐丙>k__BackingField; //Field offset: 0xFF0
	internal Action 上丁丆七丘丆万丟东; //Field offset: 0xFF8
	internal Action 丝三不与世丗丒不业; //Field offset: 0x1000
	internal bool 丄丌世丕丐丙世丗下; //Field offset: 0x1008
	private Coroutine 上世专丈不丁且七丙; //Field offset: 0x1010
	private bool 丈丑丁丝东丁丞业丒; //Field offset: 0x1018
	internal float 丑且丂丁一上丕丐丐; //Field offset: 0x101C
	private GameObject 业丅一三丂与丕丄下; //Field offset: 0x1020
	private bool 丙丁且丒丘丏丁下丟; //Field offset: 0x1028
	private long 丐丗业丒世专丐丄下; //Field offset: 0x1030
	private Coroutine 万七下丛丝七丐东业; //Field offset: 0x1038
	[CompilerGenerated]
	private Action<丂万丐丐上丒一丌丈> 丁丂丏一万丂且且丑; //Field offset: 0x1040
	[CompilerGenerated]
	private Action<东丛东丁世丈丒万与> 丐丝丌丑丐丆不东万; //Field offset: 0x1048
	[CompilerGenerated]
	private Action<丕丒万丌丄丟三丟丘> 丅丒上丛丒丒丛丂丌; //Field offset: 0x1050
	private 丟丞专丕丕与三三业 东丏丑万丙丄专上丞; //Field offset: 0x1058
	private 丟丞专丕丕与三三业 万三丂丄丞丗万一上; //Field offset: 0x1060
	private 丟丞专丕丕与三三业 万丙丏七丘专世专上; //Field offset: 0x1068
	internal bool 丙丟丆丏丘专三丛丘; //Field offset: 0x1070
	internal bool 上丏丛丌丁三丕下丕; //Field offset: 0x1071
	private bool 三丏丂丟丘丆丘一丈; //Field offset: 0x1072
	internal float 丕七一丞丕专专丈专; //Field offset: 0x1074
	internal float 丂万丒且不丘丁丅七; //Field offset: 0x1078
	internal 与丝丝丒丟一丅丝丝 上世丏一丙上丄丒丅; //Field offset: 0x1080
	private float 丟丁丕丌丌丕丄丐丁; //Field offset: 0x1088
	private int 丗丁业丐丑丆与世丙; //Field offset: 0x108C
	private int 丑丐万丘七丑且丂丗; //Field offset: 0x1090
	internal bool 丌七下专三世专丕上; //Field offset: 0x1094
	internal bool 与上丄一丙丅丑七丐; //Field offset: 0x1095
	private float 丆世丌丞丏东丏与丅; //Field offset: 0x1098
	private float 与丑丑三丌丌且丅丘; //Field offset: 0x109C
	private float 丂丄丌不丆上丗三七; //Field offset: 0x10A0
	private bool 万世丟丙丗下丑且上; //Field offset: 0x10A4
	private float 丁三上丌丝丞丑不上; //Field offset: 0x10A8
	internal bool 丙丗丗丏东丐东业丟; //Field offset: 0x10AC
	internal bool 下丆丙丗东且专业下; //Field offset: 0x10AD
	internal bool 专丒与丁丌且丙丐丐; //Field offset: 0x10AE
	internal bool 丕丙万世丄丛世丙七; //Field offset: 0x10AF
	private float 丈丑丞丅丟丄丝丛且; //Field offset: 0x10B0
	private float 与丛且丞世丕上丅专; //Field offset: 0x10B4
	internal bool 专丙丅丞且万七不丌; //Field offset: 0x10B8
	private float 丙丟丑丌一丈丝丌丆; //Field offset: 0x10BC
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
	private bool 丅下丟丏丗丘丄且东; //Field offset: 0x10E8
	private bool 丞下丛丟专丂三丞且; //Field offset: 0x10E9
	private bool 万丛一丙东丕万丘丄; //Field offset: 0x10EA
	private bool 业丁三一丄一丈丒与; //Field offset: 0x10EB
	private bool 丘一丏丁丗世专丂丆; //Field offset: 0x10EC
	private bool 东丁丑丏三丄不不万; //Field offset: 0x10ED
	private float 东业丅丛丁丁丛丞东; //Field offset: 0x10F0
	private float 丁七上世丕丞丁丝三; //Field offset: 0x10F4
	private float 丝且东丘丕丁丌丐丘; //Field offset: 0x10F8
	internal Player_move_c 世丈专丒不丕丛丅与; //Field offset: 0x1100
	[SerializeField]
	internal Player_move_c healingByPlayer; //Field offset: 0x1108
	private float 专丈丏下七万下丗丐; //Field offset: 0x1110
	public float lastDamageTime; //Field offset: 0x1114
	private float 丒丘丄丑与三丙丂丑; //Field offset: 0x1118
	internal bool 丒一丂丘丑上丗下丏; //Field offset: 0x111C
	private bool 专丙丘且业丄业东业; //Field offset: 0x111D
	[CompilerGenerated]
	private Action 七丄上丘丒丏丅与世; //Field offset: 0x1120
	private float 丕丁丕一丙业一一一; //Field offset: 0x1128
	private float 丆丏世下丂万丘东丙; //Field offset: 0x112C
	private float 与下且丙七丁丂丞世; //Field offset: 0x1130
	private bool 一丗丄丗丕丘丟东上; //Field offset: 0x1134
	private 不世东三丛丈与与一 丂业七丂丞丗丑世丅; //Field offset: 0x1138
	internal Action 丄不丑丂下丒丄七不; //Field offset: 0x1150
	private CancellationTokenSource 丞丄丏业万丘丏丅与; //Field offset: 0x1158
	private Vector3 丘东三丝且专丂丝专; //Field offset: 0x1160
	private Quaternion 东丁且东丐丄万丕世; //Field offset: 0x116C
	private List<丅丐不丈丐下丒丝丈> 世丑丝七三丝丈下丈; //Field offset: 0x1180
	internal Vector3 与丄下丌丏专一丗丙; //Field offset: 0x1188
	private float 丌丘与七丈丛丂七与; //Field offset: 0x1194
	private ProgressBarView 不世丒一三丁丞丞丗; //Field offset: 0x1198
	private bool 专丈三丄业世丗世丞; //Field offset: 0x11A0
	[CompilerGenerated]
	private Action 丄丆丟且三三丈与丗; //Field offset: 0x11A8
	private int 丙丆一丗与七丗东丟; //Field offset: 0x11B0
	internal Vector3 世丕丘丂丌丆丙丁且; //Field offset: 0x11B4
	private float 不丒丛且丝七一丐丞; //Field offset: 0x11C0
	internal float 丞丄一丕下丗丞丒丅; //Field offset: 0x11C4
	private Ray 丌世且世世丌丛专七; //Field offset: 0x11C8
	public Coroutine SeriesShootCoroutune; //Field offset: 0x11E0
	internal Dictionary<String, Rocket> 丐丐丏丑专丞专丂一; //Field offset: 0x11E8
	private Random 专丁三丞下丝丗一丅; //Field offset: 0x11F0
	[SerializeField]
	private float distanceToChangeRayRayDirection; //Field offset: 0x11F8
	internal Dictionary<String, Int32> 三丟且下丕丁世丞丙; //Field offset: 0x1200
	internal bool 丆三上下丙丐丙丝丟; //Field offset: 0x1208
	internal List<String> 丈丏且丑三丘丟三上; //Field offset: 0x1210
	private bool 专丞丙丌上丟丒世东; //Field offset: 0x1218
	private bool 丁万三专丘业丗东丗; //Field offset: 0x1219
	private bool 与专丑丈且与不丞万; //Field offset: 0x121A
	private int 丐丐东丄丛丗专丝与; //Field offset: 0x121C
	private float 业下业丗丏业东丐与; //Field offset: 0x1220
	private float 丏下丝与丑丌丅丝七; //Field offset: 0x1224
	private bool 一丙丂与丄丆丞上丗; //Field offset: 0x1228
	internal readonly string 丂丞业业东丕七丛上; //Field offset: 0x1230
	internal readonly string 一丛与且世丟丑丕专; //Field offset: 0x1238
	internal readonly string 七七丅且丗丄七丂丏; //Field offset: 0x1240
	private GameObject 丟丂东丄与丘业世下; //Field offset: 0x1248
	private GameObject 丙丕且一下三丒丞上; //Field offset: 0x1250
	private GameObject 丄丅一丏丙丅与下丂; //Field offset: 0x1258
	internal Dictionary<String, GameObject> 丂丏丛下万丞且一丐; //Field offset: 0x1260
	private List<丘丏下七万丗一七丛> 上一丄下七丕丑上丕; //Field offset: 0x1268
	private bool 不万世万丅丛丞七丅; //Field offset: 0x1270
	private float 丐丕丑丞七丁丌丗丒; //Field offset: 0x1274
	internal bool 专丌三丟丅丐一东丂; //Field offset: 0x1278
	internal float 三丞一丟丐丄下万丁; //Field offset: 0x127C
	private float 丂丙丟世丈丟丄下丒; //Field offset: 0x1280
	private float 业丗世七丕丗丕丄丘; //Field offset: 0x1284
	private Coroutine 丗丛七一丐丆丆丕一; //Field offset: 0x1288
	private bool 与三不丝丟丈丑世不; //Field offset: 0x1290
	private CancellationTokenSource 丈一专丟万三丕三丌; //Field offset: 0x1298
	private bool 丒世不七专丆丒丝下; //Field offset: 0x12A0
	private Coroutine 丕丙丐丂世丌丕一世; //Field offset: 0x12A8
	public bool isWantedInExtraction; //Field offset: 0x12B0
	private float 丗上世三丛丆三丌东; //Field offset: 0x12B4
	private int 丒丒丄世丈丝与与丈; //Field offset: 0x12B8
	private int 三且上丒丑丕丄丟业; //Field offset: 0x12BC
	private 丞丟东丕丞下一丛丘 丗丌世丙与丁下丕丑; //Field offset: 0x12C0
	private 丞丟东丕丞下一丛丘 丈丐丑丄一丄丄丙丆; //Field offset: 0x12C8
	private float 丏丟丆丙丞丌丄且丆; //Field offset: 0x12D0
	private bool 且丐丑丏丁丄丑一丈; //Field offset: 0x12D4
	private bool 与丙万丞东与丘丂丌; //Field offset: 0x12D5
	private float 丄丗与丙丞丈丂丕丅; //Field offset: 0x12D8
	private bool 丕且丅丈丞丝东丗三; //Field offset: 0x12DC
	private double 丑丘丘丄丈三丑七丟; //Field offset: 0x12E0
	private 丁三丒不丗丑不不丏 万世丆丏丙世业丝丏; //Field offset: 0x12E8
	private GameObject 丌不不丘丁丑万丅丘; //Field offset: 0x12F0
	private string 丂丒专丞世丗丏业万; //Field offset: 0x12F8
	private 丑三丈丞丌丂丗丅丛 专业下丙丑丞一丝丁; //Field offset: 0x1300
	private Coroutine 业万世且七丝丙三丞; //Field offset: 0x1308
	private bool 业丙不丝丏丞三丛丏; //Field offset: 0x1310
	private float 七丒丈丘三丛丅世丁; //Field offset: 0x1314
	private float 丘不三且丁丟丑不丝; //Field offset: 0x1318
	private float 七丆世丅与万下丅丕; //Field offset: 0x131C
	private Coroutine 三丗丝一业世且东丒; //Field offset: 0x1320
	private bool 丛一丛东丗丄丐丙丌; //Field offset: 0x1328
	private float 丘丑下丌不上丙下一; //Field offset: 0x132C
	private List<万丗丟丌丏丏丏丈丘> 万丁丄万丆丛与上下; //Field offset: 0x1330
	[SerializeField]
	internal Transform cameraRotationBroadcast; //Field offset: 0x1338
	private RaycastHit 业丕丆丕丟丄下东上; //Field offset: 0x1340
	private bool 东丏丆三上与上丟专; //Field offset: 0x136C
	private bool 与万丏不丛丑丈三丟; //Field offset: 0x136D
	private Coroutine 丗丁丈业丌丄世丒世; //Field offset: 0x1370
	private bool 丄丄一丄七丐丞且丞; //Field offset: 0x1378
	private HashSet<专东与丐丛丈丌丏丙> 丙丂丝一丕丅丙丆丒; //Field offset: 0x1380
	private float 下三丟丗专七丐丆不; //Field offset: 0x1388
	internal bool 三丝丏丕世丂万丟丆; //Field offset: 0x138C
	internal bool 丙丝不业不且丈丗丂; //Field offset: 0x138D
	private Coroutine 世东三不不丂且丙丏; //Field offset: 0x1390
	private Coroutine 丂丘丞丘丛丕丒丌一; //Field offset: 0x1398
	private Coroutine 业与不丟七下一上丁; //Field offset: 0x13A0
	private Coroutine 一东丙万丘丁上丆丁; //Field offset: 0x13A8
	internal bool 世丏丞丄万丄与丐丕; //Field offset: 0x13B0
	internal bool 丈丗丙丏不专丟七且; //Field offset: 0x13B1
	internal float 与东丆且丁丑三丗万; //Field offset: 0x13B4
	internal float 不三丗丏丕下丑丗与; //Field offset: 0x13B8
	internal float 丘丞万七业丈上丘丒; //Field offset: 0x13BC
	private Coroutine 丐三东且丕丄一万三; //Field offset: 0x13C0
	private bool 丏丝下与丑丕丂与丆; //Field offset: 0x13C8
	private bool 丂与丅上丆丒丘不业; //Field offset: 0x13C9
	private float 不丐专丂丛且丝与丂; //Field offset: 0x13CC
	private List<专东与丐丛丈丌丏丙> 且专专丕丞丞丅且万; //Field offset: 0x13D0
	internal bool 专丈三丟东丈丂丞丙; //Field offset: 0x13D8
	private Coroutine 丟丟丄专且丆丟一三; //Field offset: 0x13E0
	internal float 上三丑丈丛万丆丗丙; //Field offset: 0x13E8
	private int 东万专丗丟丌三世丐; //Field offset: 0x13EC
	private int 丅业下丅万丏丁一丟; //Field offset: 0x13F0
	private Coroutine 丈丏不丈上丗不世七; //Field offset: 0x13F8
	private bool 丑丗且东下专丄丁专; //Field offset: 0x1400
	private string 七七丝丈万丁丟丑东; //Field offset: 0x1408
	private Coroutine 一业丞丄与丛丈丌丘; //Field offset: 0x1410
	private FreezerRay[] 东业丌丛丗三上不业; //Field offset: 0x1418
	private WeaponSounds 丅丗丟丞丝七丐丌丒; //Field offset: 0x1420
	private float 一丌且丛丝丛丘丑世; //Field offset: 0x1428
	public SupportAimController aimController; //Field offset: 0x1430
	private float 丘丈丏丄丌一丅丌万; //Field offset: 0x1438
	private float 专丗下与七三世丟丞; //Field offset: 0x143C
	private float 丛丛丛丈东丞丕丂丞; //Field offset: 0x1440
	private bool 且下丞七丑丛丈丆丈; //Field offset: 0x1444
	private bool 世三丂丆丞丁丑专丝; //Field offset: 0x1445
	private 丁丘不世不丐丅丒业 丆专丒且且丁万丑丝; //Field offset: 0x1448
	private float 丗专丟上丂丑丅丂丝; //Field offset: 0x1450
	private bool 三丗丏丂不丁专且丁; //Field offset: 0x1454
	private bool 上不丅丐丌丝万丏万; //Field offset: 0x1455
	private bool 丕专丑丟丒上丕与丘; //Field offset: 0x1456
	private 丑丛丅丟丞丕与丐丈 下丝且丆一丒丗丟丅; //Field offset: 0x1458
	private 丑丁丏丝丗丁丛丈丈 丙专东丕丒三丆丕与; //Field offset: 0x1460
	private float 世与丕世丐世丅且丛; //Field offset: 0x1468
	private bool 丟与三丟丟丘丅上丁; //Field offset: 0x146C
	public Player_move_c currentTargetMoveC; //Field offset: 0x1470
	[CompilerGenerated]
	private 专东与丐丛丈丌丏丙 <下与丛丅与丆丏丈丑>k__BackingField; //Field offset: 0x1478
	private Coroutine 丑丕丑丅丕丞与专七; //Field offset: 0x1480

	public override event Action<丂万丐丐上丒一丌丈> 丁丂丏一万丂且且丑
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action 丁七七丅丛与且丞丑
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal event Action 七丄上丘丒丏丅与世
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal static event Action<Int32> 七东丆专不世业上丑
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action<PetInfo> 七丝丐七丙专丙七下
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal event Action 丄丆丟且三三丈与丗
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	public override event Action<丕丒万丌丄丟三丟丘> 丅丒上丛丒丒丛丂丌
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal event Action<String> 丈万丈丙丂丐丄且与
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal static event Action<Boolean> 丈丕与丈丘不且世丈
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal event Action<Boolean> 三丆万丒丆丟丟且丟
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal static event Action 上七丙丁专上三丙丒
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	public override event Action<东丛东丁世丈丒万与> 丐丝丌丑丐丆不东万
	{
		[CompilerGenerated]
		 add { } //Length: 186
		[CompilerGenerated]
		 remove { } //Length: 186
	}

	internal static event Action 丑丄万丕丟且丄丆丈
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal event EventHandler<EventArgs> 丑丛丕与丄不丆专丘
	{
		[CompilerGenerated]
		internal add { } //Length: 186
		[CompilerGenerated]
		internal remove { } //Length: 186
	}

	internal event 七上丕丞丗丁世万专 专丝丅专丕丐丕丛下
	{
		[CompilerGenerated]
		internal add { } //Length: 162
		[CompilerGenerated]
		internal remove { } //Length: 162
	}

	internal static event Action 世丟世丟丄丅三丗丝
	{
		[CompilerGenerated]
		internal add { } //Length: 245
		[CompilerGenerated]
		internal remove { } //Length: 245
	}

	internal static event Action<Player_move_c> 丙丂下且丁不东丐七
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action<Player_move_c> 丛丂丁与丙丕丟丗丈
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action<Single> 丛专丟与七世万丅丁
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	internal static event Action<一世专丁丑丅不一丅> 丞丙丕丛丌不丐专专
	{
		[CompilerGenerated]
		internal add { } //Length: 264
		[CompilerGenerated]
		internal remove { } //Length: 264
	}

	public Vector3 一丅与丟上与丆丄丈
	{
		 get { } //Length: 1996
	}

	internal static float 一不下万东万不万下
	{
		internal get { } //Length: 366
	}

	internal bool 丁丂世丏丂丐与丘丞
	{
		internal get { } //Length: 253
	}

	public bool 丁不丑万丒世丙丅丏
	{
		 get { } //Length: 148
	}

	internal int 丁专丟与与上丞丟丟
	{
		internal get { } //Length: 14
		internal set { } //Length: 72
	}

	internal GameObject 丁丗业一丕丗丗丆专
	{
		internal get { } //Length: 357
	}

	internal GameObject 丂丅丂丄丐丆丅丛丗
	{
		internal get { } //Length: 537
	}

	public override float 丂下丅丆专七丅丗丏
	{
		 get { } //Length: 9
	}

	public GameObject 丂不丆丕专丐与丕丁
	{
		 get { } //Length: 30
	}

	internal PlayerMechBody 丂与七丝丈上万万一
	{
		internal get { } //Length: 257
	}

	public override bool 丂丑丏丛丟丛丒丄丌
	{
		 get { } //Length: 104
	}

	internal PlayerMechBody 丂丒业下业丑上丅丄
	{
		internal get { } //Length: 257
	}

	public GameObject 七万世丂且与不丅世
	{
		 get { } //Length: 30
	}

	internal static int 七上丞丝且上丅丟一
	{
		internal get { } //Length: 522
	}

	public Transform 七不丗丝世丛业与且
	{
		 get { } //Length: 30
	}

	internal ImpactReceiver 七丑丙一丈丞东七丙
	{
		internal get { } //Length: 194
	}

	internal float 七且丆丂丛万丛丗丏
	{
		internal get { } //Length: 9
	}

	internal int 七世丟丂丟不专七与
	{
		internal get { } //Length: 7
		internal set { } //Length: 1697
	}

	internal bool 七丝丞丅不丙下七万
	{
		internal get { } //Length: 125
		internal set { } //Length: 89
	}

	public Animation 丄东七与丘上丛丗业
	{
		 get { } //Length: 30
	}

	internal GameObject 丄丝一万丆丑丏丆三
	{
		internal get { } //Length: 357
	}

	internal float 丅七丗丑下世且且丄
	{
		internal get { } //Length: 174
	}

	internal bool 丅丈业七业东丄丕业
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal GameObject 丅三丛丛下丙丙丙下
	{
		internal get { } //Length: 360
	}

	internal int 丅上世丏不丞丏专丐
	{
		internal get { } //Length: 7
		internal set { } //Length: 184
	}

	internal Pauser 丅丒丗丈世业一丘丏
	{
		internal get { } //Length: 8
	}

	public SkinnedMeshRenderer 丅专丆丕丆东一万丈
	{
		 get { } //Length: 30
	}

	internal PlayerMechBody 丅且丄世丂上丘与专
	{
		internal get { } //Length: 254
	}

	internal Transform 丅且丒万丄七丄专业
	{
		internal get { } //Length: 54
	}

	public override int 丅丞丝且丌专丅三丕
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	internal Transform 丆丈丟下丏丗下丟下
	{
		internal get { } //Length: 8
	}

	private short 丆上且专丝下不丕丟
	{
		private get { } //Length: 6
	}

	private bool 丆丘丌且不丆下上丐
	{
		private get { } //Length: 395
	}

	internal bool 丆丘丕丝丄丛丞丏丆
	{
		internal get { } //Length: 8
	}

	internal GameObject 丆业下世丘丅丘丟丟
	{
		internal get { } //Length: 360
	}

	public override Vector3 丆东丁丟三丒丛丐万
	{
		 get { } //Length: 179
	}

	internal bool 万丁东丄业丄丆丑不
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 万丂丁丒世丒且丁丛
	{
		internal get { } //Length: 9
		internal set { } //Length: 184
	}

	internal bool 万丄丕丑丁专丆丛丛
	{
		internal get { } //Length: 8
		internal set { } //Length: 178
	}

	public override Collider 万丆丌上丞丒丟丄业
	{
		 get { } //Length: 8
	}

	internal bool 万三三与一丟丂不七
	{
		internal get { } //Length: 113
	}

	internal Transform 万三丗与丒丗丄业丌
	{
		internal get { } //Length: 8
	}

	public float 万与丟丕丙万丈丒专
	{
		 get { } //Length: 108
	}

	internal GameObject 万丒丑丌东丟丅丌业
	{
		internal get { } //Length: 357
	}

	internal 万丝三丐丙下丅万丌 万丝三丐丙下丅万丌
	{
		internal get { } //Length: 8
	}

	internal GameObject 丈丄丛丑丐丞丁东不
	{
		internal get { } //Length: 321
	}

	internal BattleRoyalZoneChecker 丈不上世上丕丂丏丟
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal int 丈丕专丅丞丂丙与丙
	{
		internal get { } //Length: 7
	}

	internal bool 丈世专七丞丛丛丞丅
	{
		internal get { } //Length: 500
	}

	internal bool 丈丛业下丒丒上与丗
	{
		internal get { } //Length: 19
	}

	public bool 三万丄与下丟专丐一
	{
		 get { } //Length: 8
		 set { } //Length: 766
	}

	internal bool 三万与丂丝不丛三不
	{
		internal get { } //Length: 8
	}

	internal float 三三丗专丅不丝专丝
	{
		internal get { } //Length: 32
		internal set { } //Length: 377
	}

	internal static float 三上万丕丑丏丙七丐
	{
		internal get { } //Length: 388
	}

	internal string 三与丟丅丝丐丟七上
	{
		internal get { } //Length: 8
	}

	internal GameObject 三丐丌丟上丛丌世丛
	{
		internal get { } //Length: 360
	}

	internal GameObject 三专不世丆丌不丗丈
	{
		internal get { } //Length: 321
	}

	internal 三丗丝专丈丙与丂三 三丗丝专丈丙与丂三
	{
		internal get { } //Length: 106
	}

	internal 丞丟东丕丞下一丛丘 三丟丙下丞丌且世丗
	{
		internal get { } //Length: 134
	}

	internal static bool 上丁丗丂丘丒丙丂不
	{
		internal get { } //Length: 82
		internal set { } //Length: 437
	}

	internal GameObject 上丂与丕丐世丅丆七
	{
		internal get { } //Length: 357
	}

	internal bool 上三丝万一世丟业丙
	{
		internal get { } //Length: 568
	}

	internal BearMechBody 上丛丕丁丐下丗丌七
	{
		internal get { } //Length: 554
	}

	internal bool 上东且上三丁丅丁万
	{
		internal get { } //Length: 187
	}

	internal GameObject 下一丂三丙一丘丂万
	{
		internal get { } //Length: 360
	}

	internal GameObject 下丂业丑与丘丌上七
	{
		internal get { } //Length: 345
	}

	internal PetEngine 下丄丂丂专且专世丛
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public override Collider 下万丝专丁且三世丁
	{
		 get { } //Length: 8
	}

	public float 下与丒世丏丒丟丌万
	{
		 get { } //Length: 216
	}

	internal bool 下丑丄东丘丟且不丛
	{
		internal get { } //Length: 185
	}

	internal bool 下业丏丘三丏丂丅丂
	{
		internal get { } //Length: 8
		internal set { } //Length: 780
	}

	internal bool 下丝丗东丈丝丘丆不
	{
		internal get { } //Length: 8
	}

	internal Animation 下丝丞七三丆丝东三
	{
		internal get { } //Length: 134
	}

	internal float 丌丁丕丘丌丟丐丞丌
	{
		internal get { } //Length: 241
	}

	public override Vector3 丌丄丒东丛世丒丏与
	{
		 get { } //Length: 62
	}

	internal GraffitiManager 丌丒丏丟下上丄专且
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal bool 丌丕不丘丆丐上丌丈
	{
		internal get { } //Length: 105
		internal set { } //Length: 124
	}

	internal BaseCamera 丌丞丆万上三丏七丑
	{
		internal get { } //Length: 45
	}

	internal GliderSettings 不丄东丈东与丒丒丄
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Transform 不丆不丐丐下丘丗丞
	{
		 get { } //Length: 30
	}

	internal GameObject 不三与丆万且专丒业
	{
		internal get { } //Length: 357
	}

	internal bool 不丌丝丟丄丈丙与丁
	{
		internal get { } //Length: 8
		internal set { } //Length: 218
	}

	internal int 不专丄丞丟丞丒且丒
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal float 不世与丝上丛丛上丂
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal static float 不丘丑七专业业丁丌
	{
		internal get { } //Length: 366
	}

	internal 专东与丐丛丈丌丏丙 不丛丗东丝丛丝一丗
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public GameObject 不丝世世业丏丈三且
	{
		 get { } //Length: 30
	}

	internal bool 不丝丛与世丆丌丕专
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal int 不丞丐丂丛丛丕万丟
	{
		internal get { } //Length: 14
		internal set { } //Length: 15
	}

	internal float 不丟丂丒且丌丒世丁
	{
		internal get { } //Length: 32
		private set { } //Length: 265
	}

	internal int 与丂丆七丒不丗且丗
	{
		internal get { } //Length: 41
	}

	internal GameObject 与丈丛业丆七丂丌丄
	{
		internal get { } //Length: 360
	}

	internal AudioSource 与丏业万丞上与丐丏
	{
		internal get { } //Length: 8
	}

	public override float 与丕丌丟丐丙丙丒丛
	{
		 get { } //Length: 46
	}

	internal Single[] 与丘上丄丘丂丌且专
	{
		internal get { } //Length: 8
	}

	private Material 与丟丂三与丛与与七
	{
		private get { } //Length: 315
		private set { } //Length: 287
	}

	private AudioSource 丏三丈丈三丟丞东三
	{
		private get { } //Length: 305
	}

	internal bool 丏下丒丐且丟丂不丑
	{
		internal get { } //Length: 141
	}

	public float 丏丗丐上万丗丗丏万
	{
		 get { } //Length: 904
	}

	public Animation 丏丗东东与专业世丘
	{
		 get { } //Length: 30
	}

	private AudioSource 丏丛不业丕丅丁丅丞
	{
		private get { } //Length: 191
	}

	private GameObject 丏丞丄丐丘东丒下丗
	{
		private get { } //Length: 208
	}

	private float 丐七丆丏丆三丙丕丌
	{
		private get { } //Length: 84
	}

	internal 不世东三丛丈与与一 丐丄丗丂下丗世丆丌
	{
		internal get { } //Length: 27
	}

	internal float 丐三丄丛丏丝丏丐丟
	{
		internal get { } //Length: 623
	}

	public override Vector3 丐上丝丅丒世三丕丛
	{
		 get { } //Length: 62
	}

	private bool 丐丏三一丗丅东世丄
	{
		private get { } //Length: 492
	}

	internal int 丐丐一丙丟丅丝丐一
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal int 丑一不丄丐与丙丈丌
	{
		internal get { } //Length: 90
	}

	internal bool 丑丂万丆丛丈不丁世
	{
		internal get { } //Length: 8
	}

	internal List<ParticleSystem> 丑七一不丐三业东丟
	{
		internal get { } //Length: 160
	}

	internal Single[] 丑丅丁丑丈上丗一万
	{
		internal get { } //Length: 8
	}

	internal PortalForPlayerController 丒上三丝丅七与丑世
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal GameObject 丒专上丗下上丐丒丄
	{
		internal get { } //Length: 8
	}

	internal GameObject 丒丗万丗丒丄丅丐世
	{
		internal get { } //Length: 360
	}

	internal int 丒丗丗丌丙七三东丂
	{
		internal get { } //Length: 7
		internal set { } //Length: 184
	}

	private bool 丒丘不丁专上丂东丞
	{
		private get { } //Length: 265
	}

	internal bool 丒业万丑丕丆业上丅
	{
		internal get { } //Length: 102
	}

	public SynhRotationWithGameObject 丒丟丐上丙与且丘三
	{
		 get { } //Length: 30
	}

	private bool 专丁世七丆下丕丙丁
	{
		private get { } //Length: 891
	}

	internal static int 专万丁不丐丒丏上丑
	{
		internal get { } //Length: 186
	}

	private Material 专万与三丏丁丟丆下
	{
		private get { } //Length: 181
	}

	public override Transform 专万业丒丐丂丄万丐
	{
		 get { } //Length: 8
	}

	internal bool 专丈七丙丈丒丁且丒
	{
		internal get { } //Length: 129
	}

	internal Animation 专丏丝下丒丌下专丝
	{
		internal get { } //Length: 173
	}

	internal bool 专丗丆丈丏三丆丝丏
	{
		internal get { } //Length: 420
	}

	internal bool 专丗丏不下丌丁丆上
	{
		internal get { } //Length: 163
	}

	private bool 专丞专丕丝专三七丏
	{
		private get { } //Length: 18
	}

	internal float 丗一三丅丗丑丛万丗
	{
		internal get { } //Length: 32
		internal set { } //Length: 33
	}

	internal GameObject 丗七丐一业丁丕丘一
	{
		internal get { } //Length: 342
	}

	internal bool 丗丈丅丅专七一丑三
	{
		internal get { } //Length: 8
		internal set { } //Length: 13
	}

	internal GameObject 丗丈世东丘丂丟丑丒
	{
		internal get { } //Length: 357
	}

	private bool 丗上万业丁丈丈丟丑
	{
		private get { } //Length: 241
	}

	private GadgetAudioComponent 丗上世丕七丅丙丞丗
	{
		private get { } //Length: 390
	}

	public private GameObject 丗与丟七丄丂丑丗丞
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal Coroutine 丗丐丗业丝丙丆丒丘
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	public RoyaleAvatar 丗丑且且丁丞七丟与
	{
		 get { } //Length: 8
	}

	internal bool 丗丙东丄丞丅世万下
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal WeaponSounds 且丁丆下丒丄丆丆上
	{
		internal get { } //Length: 134
	}

	internal bool 且三一专东丅世丌丛
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal int 且丞丏一丗丏丈专丕
	{
		internal get { } //Length: 14
	}

	internal static bool 丕下丙丟上不丌万丒
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		internal set { } //Length: 87
	}

	internal 丕不丙丂丆七三不丁 丕不丙丂丆七三不丁
	{
		internal get { } //Length: 106
	}

	internal 七三丈丅三七丂丈一 丕与丂上丑丄专丈丘
	{
		internal get { } //Length: 8
	}

	internal bool 丕丒丑丘万万丄丁丞
	{
		internal get { } //Length: 8
	}

	public bool 丕丕上丑丕丞丐丅一
	{
		 get { } //Length: 148
	}

	internal PlayerMechBody 丕业丈专丐专丁世专
	{
		internal get { } //Length: 257
	}

	internal WeaponManager 丕业上丆丝世丒丕丒
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	private bool 丕业丐丞丑丞万世七
	{
		private get { } //Length: 150
	}

	internal float 丕丟丏丕丗丛丙业丕
	{
		internal get { } //Length: 9
	}

	internal bool 世丁上丗业且丆丟丘
	{
		internal get { } //Length: 8
	}

	public override Transform 世丏丛丄丘业三且丞
	{
		 get { } //Length: 8
	}

	public override bool 世且不丏丌万东丁丒
	{
		 get { } //Length: 3
	}

	private bool 世业且丘丐七不万世
	{
		private get { } //Length: 90
		private set { } //Length: 147
	}

	private bool 丘一世丕丕丝丘丞与
	{
		private get { } //Length: 558
		private set { } //Length: 7
	}

	private GameObject 丘丂丝丞丛东丏三一
	{
		private get { } //Length: 8
		private set { } //Length: 188
	}

	internal int 丘丅丈一上丝丑丄丘
	{
		internal get { } //Length: 7
		internal set { } //Length: 7
	}

	private bool 丘丑丞丅业丁丞下丁
	{
		private get { } //Length: 1061
	}

	internal bool 丘丒上丗丏丟专丑且
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal static bool 丘专丘业丅丘专丙丒
	{
		[CompilerGenerated]
		internal get { } //Length: 82
		[CompilerGenerated]
		internal set { } //Length: 87
	}

	internal int 丘丗丕丌七丂丑丂与
	{
		internal get { } //Length: 14
		internal set { } //Length: 72
	}

	internal GameObject 丘丗业丝丙丐专丟世
	{
		internal get { } //Length: 318
	}

	internal Coroutine 丘且丒丌万丄丑七丙
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	internal GameObject 丙丌且七丂世丌不丐
	{
		internal get { } //Length: 321
	}

	private GameObject 丙与且丐丘丆丑丒丐
	{
		private get { } //Length: 122
	}

	internal bool 丙世丌且与且业东丕
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	private float 丙世丕丒且丈丂丅丗
	{
		private get { } //Length: 372
	}

	public override Vector3 丙丙不业丆下上不丗
	{
		 get { } //Length: 62
	}

	public override bool 丙丛七丐丂丌丂世丆
	{
		 get { } //Length: 165
	}

	internal GameObject 业七丘专丌丛丞上东
	{
		internal get { } //Length: 360
	}

	internal bool 业丄丅丏专丁丈丂丞
	{
		internal get { } //Length: 8
		internal set { } //Length: 217
	}

	internal 丞丟东丕丞下一丛丘 业丅且且丐不丌三业
	{
		internal get { } //Length: 206
	}

	internal float 业万且不丂丘专上七
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		internal set { } //Length: 9
	}

	internal static bool 业丈下丟丂丞七丁丞
	{
		internal get { } //Length: 357
	}

	public float 业丈且丂丛丂七丟丗
	{
		 get { } //Length: 216
	}

	internal bool 业丏丑丝丄丈丕丞丌
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private float 业且丐丕业七一丙丂
	{
		private get { } //Length: 64
	}

	internal bool 业世丂丆丘丆上丐丝
	{
		internal get { } //Length: 8
	}

	internal float 业丝一丛与东万世丞
	{
		internal get { } //Length: 9
	}

	private bool 丛与与丏三不丘东丟
	{
		private get { } //Length: 221
	}

	internal float 丛丑且不丁丙丝丘丐
	{
		[CompilerGenerated]
		internal get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	internal bool 丛东且一丑下上丙世
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	internal float 丛丟丙不下丘丕丅业
	{
		internal get { } //Length: 9
		internal set { } //Length: 9
	}

	public AudioClip 东上丟丙世三不丄丏
	{
		 get { } //Length: 30
	}

	internal bool 东丌专丛丅丞丐丝上
	{
		internal get { } //Length: 22
	}

	internal WeaponContainer 东丑专三丐丒丌丌丄
	{
		internal get { } //Length: 8
	}

	public override 丌丁丐丛丁世丄丆丂 东丕丘丄丕丅专业丄
	{
		 get { } //Length: 25
	}

	internal PlayerMechBody 东丙世下丆丌丄丄七
	{
		internal get { } //Length: 254
	}

	internal float 东业丌不下丄且丛丏
	{
		internal get { } //Length: 27
	}

	private int 丝丄一丌丅丘丟丕且
	{
		private get { } //Length: 1094
	}

	public override Collider 丝丄丌专且一东上且
	{
		 get { } //Length: 8
	}

	internal float 丝与三丘丁丂下且丙
	{
		internal get { } //Length: 9
	}

	internal 丝专不东丞丌丑丙丛 丝专不东丞丌丑丙丛
	{
		internal get { } //Length: 106
	}

	internal 丑丁丏丝丗丁丛丈丈 丝且不专业且七业丏
	{
		internal get { } //Length: 8
		private set { } //Length: 156
	}

	internal PlayerMechBody 丝且丘丞丑丆丅丒专
	{
		internal get { } //Length: 329
	}

	internal bool 丝且业世丘七丁业丑
	{
		internal get { } //Length: 253
	}

	internal bool 丝丕世一丅且丏丟丁
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 丞丅下东专世丌丑上
	{
		internal get { } //Length: 165
	}

	public override Transform 丞丈丗下上丕丈七丕
	{
		 get { } //Length: 8
	}

	public float 丞丌丂丕专万且一业
	{
		 get { } //Length: 108
	}

	internal static int 丞丌丌不丅丐丙丅东
	{
		internal get { } //Length: 102
	}

	internal bool 丞丐丐丄丒上丁专丗
	{
		internal get { } //Length: 89
	}

	internal bool 丞且丑东丛业丆丐丘
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public SkinnedMeshRenderer 丞丕丅丌万丝丏丆丄
	{
		 get { } //Length: 30
	}

	internal TimedVisualEffect 丞东丒万万丛万七下
	{
		internal get { } //Length: 8
		internal set { } //Length: 19
	}

	private Material 丟一丁业业丟丒专丂
	{
		private get { } //Length: 181
	}

	internal bool 丟丄七丌丑丄丟万丏
	{
		internal get { } //Length: 8
	}

	internal WeaponSounds 丟丙下且丈丗丆丙与
	{
		[Obsolete("myCurrentWeaponSounds can return not right result. Use GetMyCurrentWeapon() instead.")]
		internal get { } //Length: 261
		internal set { } //Length: 382
	}

	public Transform 丟丞世专上丆七丑丟
	{
		 get { } //Length: 8
	}

	private static Player_move_c() { }

	internal Player_move_c() { }

	public void ActivateRedLightExplosion() { }

	public void ActivateWeaponReloadExplosion(string 东丂丟丘丆丛丆丞专) { }

	[CompilerGenerated]
	public override void add_OnDamagedByMe(Action<丂万丐丐上丒一丌丈> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void add_OnHealedByMe(Action<丕丒万丌丄丟三丟丘> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void add_OnHidedFromView(Action<东丛东丁世丈丒万与> 丒丂丐丘丂三丅丐丕) { }

	private void Awake() { }

	public void BoostKiller() { }

	public void CharGiveWeapon(int 丅丐丝与一丌丛丑丒) { }

	public void CheckDamageBoostForHeadshotKillStatic() { }

	public bool CheckPassengerInCar() { }

	public void ExtractionGiveWeapon(int 丅丐丝与一丌丛丑丒) { }

	private void FixedUpdate() { }

	public void GadgetHandsEffectStartFire(float 世专丏丘丌下业与丄) { }

	public override Collider get_aimCollider() { }

	public Vector3 get_bazookaPointShoot() { }

	public Transform get_bearHeadColliderPivot() { }

	public override Collider get_bodyAimCollider() { }

	public override Vector3 get_BotTargetAimCenter() { }

	public override float get_BotTargetCurrentSpeed() { }

	public override bool get_BotTargetIsDead() { }

	public override 丌丁丐丛丁世丄丆丂 get_BotTargetMeaning() { }

	[CompilerGenerated]
	public override int get_BotTargetPriority() { }

	public override Transform get_BotTargetTransform() { }

	public override Vector3 get_BotTargetVelocity() { }

	public float get_charDmgCoef() { }

	public float get_charHeadshotCoef() { }

	public RoyaleAvatar get_CurrentRoyaleAvatar() { }

	public override Vector3 get_currentTargetVelocity() { }

	public override float get_DamageIndicationHeightOffset() { }

	public float get_getCurrentMultiplicatorDamageCoeff() { }

	public float get_getCurrentMultiplicatorHpCoeff() { }

	public override Collider get_headAimCollider() { }

	public bool get_isAimedByPlayer() { }

	public override bool get_IsAiming() { }

	public bool get_isCurrentWeaponCharMain() { }

	public bool get_isCurrentWeaponCharSecond() { }

	public override bool get_isTargetDead() { }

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

	public override Vector3 get_MyTransformPosition() { }

	public override Transform get_SumDamagesIndicatorPlaceHolder() { }

	public override Transform get_targetTransform() { }

	[CompilerGenerated]
	public GameObject get_TeammateShieldEffect() { }

	public Animation get_wingsBearAnimation() { }

	public GameObject get_wingsPointBear() { }

	public float GetAutoFireDistance() { }

	public int GetNumShootInDouble() { }

	public int GetNumShootInDoubleWithoutChange() { }

	[IteratorStateMachine(typeof(丕世丗丝万丕丟丅下))]
	public IEnumerable GrenadeStartFire(float 世专丏丘丌下业与丄) { }

	public void HideScoresAndKillStreak() { }

	public bool IsTargetBehindThickWall(Transform 丗丛与丝丂丟业上丗, float 丈三与丄与丛上丈丌) { }

	public void MakeInvisibleForSeconds(float 东世丂丗丄丏丁不丝) { }

	public void MakeInvisibleForSecondsLocal(float 东世丂丗丄丏丁不丝) { }

	public void MakeInvisibleForSecondsRPC(float 东世丂丗丄丏丁不丝) { }

	public void MaxBackpackAmmo() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	internal void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public override void RegisterTargetForBot() { }

	[CompilerGenerated]
	public override void remove_OnDamagedByMe(Action<丂万丐丐上丒一丌丈> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void remove_OnHealedByMe(Action<丕丒万丌丄丟三丟丘> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override void remove_OnHidedFromView(Action<东丛东丁世丈丒万与> 丒丂丐丘丂三丅丐丕) { }

	public void SendChat(string 丁业丞万丌丄丘丕上, bool 万且丟丟业且一三业, string 世七丈下丗丄丂丗丄) { }

	public void SendPortalOnline(int 丅丁丌一下七丆万丁, Vector3 七万丁丞丒丒丘丛万, Quaternion 专丐丆七丘丗丘丅丛, int 丝与丞丅丆上东丄丘, bool 丝不丅丟与东七丗丘 = false) { }

	public void SendWantedExtraction(bool 且上丁丈丙丗世丁上, 万不丝丐丝丘丈且丌 丝丐丛东丌丈业丂与) { }

	public void SendWantedExtraction(bool 且上丁丈丙丗世丁上, PhotonTargets 东世丂丗丄丏丁不丝) { }

	[CompilerGenerated]
	public void set_BotTargetPriority(int 丒丂丐丘丂三丅丐丕) { }

	public void set_isAimedByPlayer(bool 丒丂丐丘丂三丅丐丕) { }

	public void SetDefaultAnimatorController() { }

	public void SetPortalRPC(int 东一丒丛一丄世不丆, int 丅丁丌一下七丆万丁, Vector3 七万丁丞丒丒丘丛万, Quaternion 专丐丆七丘丗丘丅丛, int 丝与丞丅丆上东丄丘, bool 丝不丅丟与东七丗丘 = false) { }

	public void SetPortalRPC(int 东一丒丛一丄世不丆, int 丅丁丌一下七丆万丁, Vector3 七万丁丞丒丒丘丛万, Quaternion 专丐丆七丘丗丘丅丛) { }

	public void SetRoyaleAvatarToPlayerBody() { }

	public void SetThermalVisible(bool 世丐丏丛东丈丒与万) { }

	public void ShowChat() { }

	[IteratorStateMachine(typeof(丘丝丁一丂七下与丕))]
	private IEnumerator Start() { }

	public void SuperShootEnd() { }

	public void SyncCountKillsOnWeaponRPC() { }

	public void SyncGadgetReflectorCoeff() { }

	public void SyncTeammateRegenByMe(七专不丕丅丄丌丌丙 丟丒丄丏丞世且世丁) { }

	public void TrySetLandingTrails() { }

	public void TryThrowCurrentGadget() { }

	public override void UnregisterTargetForBot() { }

	private void Update() { }

	public void UpdateAvatarVisuals() { }

	public void UpdateBackpackAmmo() { }

	public void UpdateRoyaleAvatarBackElementsVision() { }

	private NetworkStartTable 一一世丑不丛东丑丐() { }

	private void 一丂丁丟丐丌专丒专(RoyaleAvatar 丆丗三丙一丈业丙丂, bool 丅丗丂专丂丒与丞丒, bool 上丘丝七丙丝丐丄丌, bool 七专丝丝丛丄丙丘丕) { }

	private void 一丄丐东丕世丈且丒(string 丈丙丂下不丈丗丌专) { }

	private void 一丄且丐下丝世丞三(丐丆丙万专丞丕丄世 丗丄丙丐丌七业丘丒, bool 世丙丑丆丅丌万丟下) { }

	private void 一丆丑丏与三丅丗丆() { }

	internal void 一万世且丘丘上丌丗(bool 丒丂丐丘丂三丅丐丕) { }

	internal bool 一三丁且丌丁七丌丏() { }

	internal void 一三丙丛丛丛丟丛丝(int 丒丂丐丘丂三丅丐丕) { }

	internal void 一下丄业丘丄丒七丝(bool 专丙且一专世丒丄丐, int 东丘丅丑丌三万丅丗) { }

	internal void 一下丘丄丁丁与丕丌(float 丐丝丘一丑且丗丛七, float 上丆丈丗且丝丙丞七, int 丟丝万业业上丒丟丈, int 丏丟丂丅丟丄丝不丆, 丁丅丏一丒丟不丑丙 三丗丝丁丌丝且丂万) { }

	internal void 一丌七丆丆专丅专丕() { }

	private void 一与上丐万丘丛万不(CategoryNames 丌丌下一丒不丒丌业) { }

	internal bool 一丏丄一丌丑上丟丛() { }

	internal GameObject 一丏丆上世丛万三丌() { }

	internal void 一丏丞丆丘下丌丕丑(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, float 丕丆专一专与丝丄万, float 丝与丗丒丑且丕不丆) { }

	internal void 一丏丞丆丘下丌丕丑(GameObject 丗丛与丝丂丟业上丗, float 丕丆专一专与丝丄万, float 丝与丗丒丑且丕不丆) { }

	internal float 一丐一七专万丕丕丌() { }

	internal void 一丐丑丞丈丌丏三与(int 丂世丙不丄丕一业下) { }

	internal void 一丒业丕丞丈丁三专(string 丅三丏专丌东丘世东, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛 = 1) { }

	internal bool 一专丁丏上三丛七丏(float 丙丕丝上丛专且丕丘, 万东丙丛丅丑上丗专 丛丞七不上丘丒丆上, bool 业业丅三且丘丗且与 = false) { }

	private void 一专丘与东世下丗不(bool 世丙丑丆丅丌万丟下, 丐丆丙万专丞丕丄世 丙丘万业东丌丙与不) { }

	private void 一丗丂东七丘丐专丅(丟下丆三丈三丞丆三 丄丑且丛丝丏不下丘, 七东三丆世七上丕与 东丌丌丏丏万三下丌, 三且不丈丄专丘丁丏 业东丌上丁下丆专七, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, string 丕丘专丝万丟丂丐丟, int 与一业丞丂且丆丘丌) { }

	private void 一且且丁且丟世丏丈() { }

	internal void 一且业丕丟一丟丞丅(float 下丐丝丈丄丌丏丘丏) { }

	internal bool 一世下丏丅专丂丟丅() { }

	internal void 一丘万上七丛丗丞丅(bool 上世东丘一丒丙丏丂 = false) { }

	internal 三丗丝专丈丙与丂三 一丘且丅丈丘世与丏() { }

	private void 一丙丞七三丞丙丏丈(string 丄丅丈丕世丈业丞一) { }

	private void 一业丟丒专丄万丞丈() { }

	internal bool 一丛丆丝丏下丈丐丗() { }

	private void 一丛三业丂丄三丛丝(string 丕丘专丝万丟丂丐丟, float 业世丞世丅七丝丑专, float 丆与丒丐东丙丌丅丏) { }

	[CompilerGenerated]
	internal static void 一丛丕丒丙不万上丄(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	internal void 一东丆丂丙万丒东上(bool 丐丈世丟丐东丌不丝 = false, 万丐万丁丞丌丕世且 且上丏业丂丅丕丕上 = 1) { }

	private void 一东东丞且万丞丞丅() { }

	internal void 一丝丑七一专与丄与(string 丅丐丝与一丌丛丑丒 = "") { }

	private void 一丞万丘丏丞丆丕丅() { }

	private void 一丞东丞专丝下丏专(string 不丗万三专丙七与丘, string 丁业丞万丌丄丘丕上, string 七且丒不丑且丘丙丘) { }

	internal void 一丟七丄丏丅一一丌(bool 丁丐丐且与业丏丕丙, Vector3 上下万一丌东丄七且, Quaternion 与七丒一丗专万丗丐, 丘下丞丞一一丈丒丟 丏丂业三东丘丙丐丐 = 0) { }

	private void 丁丁丁丆丟丆丂万世(float 专且丙七三世丅东三) { }

	[CompilerGenerated]
	private float 丁丁东丟丑丛丘上丙() { }

	[CompilerGenerated]
	internal static void 丁丄东七丟丟丙万丞(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丁丅一丄不丂丝丑七() { }

	private bool 丁丅七七专丗丄专丝(string 丆万丘丑七专丆七且) { }

	private PlayerGliderSettings 丁丆丈丅丌上丂丗业(东丈世丞专丆丛一与 丝专丐丗丈一东丏三) { }

	private void 丁丆丐丛三专万丕世() { }

	private void 丁丆丑丑丐丙上丏丝(丛丅丟且上丝东丒丞 丟丆丆丐丝丙万丑且) { }

	private void 丁丈一丗丒且丒丐七(bool 丂丕丝丘与丌丌上丞) { }

	private int 丁丈丕丅丝与一丐丘(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal void 丁三丈丌下丙丏丑东() { }

	[CompilerGenerated]
	internal static void 丁上丁丑丞七丙一七() { }

	private void 丁上丗不丅业丄丂不(不丐丕丌丑丕万东丈 丌且丁丘丈丗丅丒丅, 丘且丄丗三万丘丑丗 丑丈丈丂丄丟东丁丄) { }

	private void 丁上丗不丌丈专七万() { }

	internal void 丁下丄丂丏丘上丏丟(万丕三下丞丛世丄丑 上世七丁丅丁万与丝, int 世丟下丝万丆丂且与, int 世三专丘万下丕丝世) { }

	internal void 丁下丄丂丏丘上丏丟(string 丅丐丝与一丌丛丑丒, int 世丟下丝万丆丂且与, int 世三专丘万下丕丝世) { }

	internal void 丁下丌上世上丛万丙(string 丁业丞万丌丄丘丕上, float 丄且丙丐上丞丅且丅, int 与丆业丂丝丆东丘丞, int 丅一一业丂丂且东下, string 世七丈下丗丄丂丗丄) { }

	internal void 丁下丐东丑丈与丄丞(bool 丙丆万一丁且丕丆丌) { }

	internal void 丁下丞七丄下与下下(WeaponContainer 丈专丂七专丑业与丈, RaycastHit 丒丑与丅丕丒上上一) { }

	internal void 丁丌丆丝三丐丒三与() { }

	internal void 丁不丈丆万上丛丟东() { }

	private FlashFire 丁不专专东丄丛丅下(int 东丘丅丑丌三万丅丗) { }

	internal GameObject 丁与丅丈丁丛业丂丞() { }

	private void 丁丏丞丟丁丘丑丞万() { }

	internal void 丁丐一丅丈业丈丏丟() { }

	[CompilerGenerated]
	internal static void 丁丐丙丄丂丁丄丆七(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丁丑丕丝业上上世一() { }

	internal void 丁专丁丅丄丝丟丞丕(bool 丑丟丌丘不与专丌下, 万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private int 丁专丈丈丒丅三七丑(int 丒丂丐丘丂三丅丐丕) { }

	internal bool 丁专丐丘丌业上丙与() { }

	private float 丁丗世且丙丙上丐丞(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal 丆与丛丂三业且丘万 丁且万丂且丈丞下专(Ray 丏丞东丆下一丐上丙, bool 七丘丏丈一丗丒丗丄 = true, float 丏丛丕丕丅丒丂世丏 = 150, bool 专且与三业丂丞丒下 = false) { }

	[IteratorStateMachine(typeof(一丄丄丑丄不丘丘丑))]
	private IEnumerator 丁世世万丐丑不丘丏(WeaponSounds 丞丙丟世万丐丂一专) { }

	private void 丁丘丆丅下七不丁不(string 七丘丏丝万业丞丏七, CategoryNames 世专丞专专世专丆业, string 万不丑一丞七丞东丏) { }

	internal 七三丈丅三七丂丈一 丁丘万上专丏丗丟东() { }

	[IteratorStateMachine(typeof(丆丈丗丐上丘不丞丅))]
	private IEnumerator 丁业一丘丏下丗且丐() { }

	internal void 丁业丘丟下七丆丙丅(float 业丑丞三丒丘丟业与, float 丄且丙丐上丞丅且丅) { }

	internal void 丁业丝丈上丟丑一丕(世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0) { }

	internal bool 丁丛不丆东丅丄丈下(WeaponContainer 丈专丂七专丑业与丈) { }

	private void 丁丛业丞与下丙七丏(string 不丁丑丆丕一丐丌东, string 上与业上与丙上七上, int 东专丝世世三丙丄丙) { }

	private void 丁东丐七丞丟丑专丗(Vector3 丕丅丌丕丂丛丏世丞, bool 丏丕专下七丑丝一七) { }

	private void 丁丝下下上丅东三七() { }

	private void 丁丝丙三三丕丈丄丈(string 丕丘专丝万丟丂丐丟) { }

	[IteratorStateMachine(typeof(丒丅丗丈丙丅丞业丝))]
	private IEnumerator 丁丟业丒丅与三与世(float 世专丏丘丌下业与丄) { }

	internal bool 丂丄与丒上与丐与且(string 丅丐丝与一丌丛丑丒) { }

	private void 丂万丅丐丞丝三世丟() { }

	internal void 丂丈三丛丘丙丈丈丘(bool 丒丂丐丘丂三丅丐丕) { }

	internal float 丂丈丙丄丛上下丑丁() { }

	[IteratorStateMachine(typeof(万丛丌且不下下丏丑))]
	private IEnumerator 丂三东丐万一丗不东(float 且丞丅业下下世丛丆) { }

	private void 丂上上世世世一东七() { }

	internal int 丂下万丞一丑七丘丟() { }

	private void 丂丌一东东下丒且丒() { }

	private void 丂丌丆丂上丞下万丈(bool 东丈上丞不丈世一丆, bool 丛丅一一七丟丁万丂, 丑丁丏丝丗丁丛丈丈 丒七丄下下丄丒七一 = null) { }

	internal void 丂不丞专丌东专上丅(RoyaleAvatar 丆丗三丙一丈业丙丂, List<Transform> 丘丘丝丏上东丛丕一) { }

	internal GameObject 丂丏专丄丁下丌万不() { }

	[CompilerGenerated]
	internal float 丂丐七丘世三上东专() { }

	private void 丂丐丌三不丙丞丟丆() { }

	private void 丂丑丏专万七丁丈丁(WeaponSounds 三丞丂丆三业专丂丈, bool 丒三丂七上丏丅丐丙 = false) { }

	private bool 丂专丒丛业丆三三丑(float 丆丕业七丂丟丑丂丕, int 丐且且丘丐丐与丕丌, 丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏) { }

	internal void 丂丕丆丗下一与丌三(Vector3 丟上下不一业东万上, float 丝下世三丈丞丙丟业, float 丌丆下丘丘丛丙专丟, float 东丘世丘丞丌丐丝下, float 三三三丈丌七七丛丞, float 三丝与丗丐丅丛丏丞, float 专丄丈丞丏丈丌丌三, float 丘丈丌上丆丄丝丝专, float 丆东丕丄丑七世丏业, float 专且丄丏丕世丘七丘) { }

	private void 丂丕丈丙丒丄丏丐丕() { }

	private void 丂世上与专下丅丘七(bool 丒丂丐丘丂三丅丐丕) { }

	internal bool 丂世与丐万丐丘丒世() { }

	private void 丂丘专不丆丕丝丐七() { }

	private void 丂丙丅丐丕下业丒丕(Vector3 丈万一丗丕专丌丌丑, Quaternion 丗丈东丟七三丞丟且, int 丑丄丄世丏丘世丁专 = 0, string 丕丘专丝万丟丂丐丟 = "", bool 不万丘丕丑七上专丕 = false, Vector3 丙丐下东丅且不七丙 = null) { }

	private void 丂丙三与世东丟丘下(string 与丏丛一不丆七丅丞) { }

	internal void 丂丙与丁丌丆上与业(WeaponContainer 丈专丂七专丑业与丈) { }

	internal static void 丂丙且丟丙丕且一丙(GameObject 丅丆丏丄七丂丑世七, int 丏丂万丑丞丞丙专专) { }

	internal void 丂业与丗丏不丐丝丑(GameObject 丗丛与丝丂丟业上丗, string 丕丘专丝万丟丂丐丟, float 丄且丙丐上丞丅且丅, float 丛丂丏与上丛丟丒丐) { }

	private void 丂业世丁丁丆世东丏() { }

	[CompilerGenerated]
	internal static void 丂丛丄业专世丑丂东(Action<Single> 丒丂丐丘丂三丅丐丕) { }

	private void 丂丛丙专下丈丐三且(int 丛世三丘且丝世丞丘, int 万丆下丛丕丄专不丘) { }

	private void 丂东丄丅丐丙三东丗(string 丕业丗丞专丞专世丞) { }

	internal 丞丟东丕丞下一丛丘 丂丝且丝丈业丘丘上(int 丄三东丂丘丅丅丄一) { }

	private bool 丂丞丐上丑东丘丝丟(bool 丄丅世丄丏丗下丞三 = false) { }

	internal void 丂丟丑专丙丒丂丒丅(Vector3 丕丅丌丕丂丛丏世丞, bool 丏丕专下七丑丝一七, 万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private void 七一业专丘丏丁丗丌(bool 与丏丐且丆专丐丗丏) { }

	internal void 七丁丞丝三七丙丟上(GameObject 丗丛与丝丂丟业上丗, 专七丘与丕丂丅丛三 东丗东与万万丆东丐) { }

	internal string 七丂且丅丟丆东与与() { }

	private void 七七丞不丈且且业丐(int 丏丌丅丒丏一一丞东, Transform 丟上下不一业东万上, float 丏丛丕丕丅丒丂世丏) { }

	private void 七丄与专丞不丞且丕() { }

	private void 七丄丑丙丕丁丘丐三(Renderer 丕一不万丞三丗丛业) { }

	internal bool 七丄丘丟丟业与丘丌(Ray 丏丞东丆下一丐上丙, out RaycastHit 一丑丙丐丕不丆丙丁, float 丆与丁不三专世丄丄, int 丒丘丐东专且下丝上, 上专业万上七丟丂专 丑丘丅东丒丌下丞万) { }

	private void 七万七专三丈业丆丛(int 丅一一业丂丂且东下) { }

	private void 七万不丂下丗东东与(int 丈丑丒丝世上丂丑业, int 丈三丕上七丛丏丞丗) { }

	private bool 七万丟不丌不丂丐上() { }

	internal static int 七丈业不且丅一丟丏() { }

	internal List<ParticleSystem> 七丈业丝丆丝丂世丁() { }

	private void 七上丗丏丌下丝三丏() { }

	private void 七下丕丂丟东丗下丙(string 丁业丞万丌丄丘丕上) { }

	private bool 七不丆丙丅丁丅丁丏() { }

	[CompilerGenerated]
	private void 七与世丘万丟丒丈业(bool 丒丂丐丘丂三丅丐丕) { }

	internal float 七丏且丗丟丈万丞丙() { }

	private void 七丐一丏丁丟丆丟丑() { }

	[CompilerGenerated]
	internal static void 七丐丞七一丐丝业专(bool 丒丂丐丘丂三丅丐丕) { }

	private void 七丒丗丂丟丛丛不丅(int 东丘丅丑丌三万丅丗, float 世专丏丘丌下业与丄) { }

	private bool 七丗世丙下丈丂丆下() { }

	internal void 七且丒七丈丈丟不丅() { }

	internal void 七世丗丒不丛丆不丟() { }

	internal void 七世丝东万丑东三丝(PlayerDamageable 丂丛丗丆丅丏丕丁丕, WeaponSounds 丆丌丝不世东不上七, Vector3 丆丂业丕丑专丌丅万) { }

	private void 七丙不丅丈世且丅丟() { }

	internal float 七丙丛丒丐丒丏且七() { }

	internal GameObject 七业丁丐丛丞东丑丞() { }

	private void 七丛东七丑丝丗一三() { }

	[CompilerGenerated]
	internal float 七丞丙丟丏丅丗不丅() { }

	private float 七丞丞丈丕七丑丅丅() { }

	[IteratorStateMachine(typeof(且丞上下丆丙丆丗不))]
	private IEnumerator 七丟丘丙世万丏下丆(float 专丟丞丗丙丞丂七下) { }

	internal TimedVisualEffect 丄一上丑丟一丕万上() { }

	private void 丄一丑东丈上一丗丆(string 丗丅丂丆丐七丛上丐) { }

	private bool 丄一世专与丌丟丑且(bool 丁丅丆丁丘七丟专丗) { }

	internal 丞丟东丕丞下一丛丘 丄一世丙丐丕丂丏丌(万丕三下丞丛世丄丑 丏丟丈不下一丏三丘) { }

	private void 丄丂上三丂下七与丘(float 世专丏丘丌下业与丄) { }

	private void 丄丂丏丈丆丑丂丘丅() { }

	internal void 丄七丈丟丆丄丌万东(Vector3 丙丂世丆业与与丝丞, string 不三丒丑丛丁丈下丈, float 丂丆丌丑丏丞丐丁丏) { }

	internal float 丄七上丌丟丟丏丟丟() { }

	internal bool 丄丄东丝丒丈万丒丐(万丅上丏丈世丙丝丗 丗世三一丌丆丛丁丈) { }

	internal void 丄丅丏丄丌丆丄丙丂(string 丅丐丝与一丌丛丑丒) { }

	private void 丄丅丐东丁上丒丑丌(int 丄三东丂丘丅丅丄一) { }

	internal void 丄丅丑丅丅七丞丗丄() { }

	private void 丄丅丝业七一丅丄七(Player_move_c 专丅丂丕丌丅丕不丗 = null, bool 丂丕丄丗丒一上丙丈 = false) { }

	internal void 丄丅丞丌且丘丝丟丙(不世东三丛丈与与一 丙丏丈丙丁不丌丅万) { }

	private void 丄丆一一丐丐丅万世() { }

	internal GameObject 丄丆丄丈业丒丏世丆() { }

	internal void 丄丆丑专丄与丒东专(GameObject 丗丛与丝丂丟业上丗, string 丕丘专丝万丟丂丐丟, float 丏东丄丆上丁丗且业, float 丛丂丏与上丛丟丒丐) { }

	private void 丄万丁东丘丟一东不(bool 世丙丑丆丅丌万丟下) { }

	[CompilerGenerated]
	internal static void 丄万专丝三丑丛丐丅(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	internal void 丄丈丗丈丆七七万丐() { }

	[IteratorStateMachine(typeof(丞丌且丅丟丗一丄丄))]
	private IEnumerator 丄三丛丄业丏专丈丝(WeaponSounds 七丘七与世下丕不上) { }

	internal void 丄下丏丈东七下丅丌(float 丄且丙丐上丞丅且丅) { }

	private void 丄不七世丞丁丘丑丙() { }

	[CompilerGenerated]
	internal static void 丄与且丑三不丌世万(Action<PetInfo> 丒丂丐丘丂三丅丐丕) { }

	private void 丄丏业丌丈专七丕上(bool 专丙且一专世丒丄丐, int 东丘丅丑丌三万丅丗) { }

	private void 丄丐丈丅丐专丐丘丒(string 丕丘专丝万丟丂丐丟, int 东专丝世世三丙丄丙) { }

	private bool 丄丐丌与东且丂不丟(GameObject 丗丛与丝丂丟业上丗, 丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏, string 丕丘专丝万丟丂丐丟, float 丄且丙丐上丞丅且丅, float 丛丂丏与上丛丟丒丐) { }

	internal bool 丄丐专丅丏丞不三丝() { }

	private void 丄丒丁下专丒丗专丑(bool 丐专万万丈东丕丟丟) { }

	internal PlayerMechBody 丄专丝丑丅七下七世() { }

	internal void 丄且丄丐世丙丄丈丈(string 不专丆万丅丂丌三丏) { }

	internal void 丄世且七下丁万上世() { }

	internal void 丄世业丁一专丟丅丒(bool 七丟丄一三丆与丏不) { }

	private void 丄丘上丘万不万丝七() { }

	internal void 丄丘世丐丙世丛与丁(float 上丆丈丗且丝丙丞七, float 业丘七业专丝东丕丏, 一三丒丏丈下丂上世 专三丑丟丛丝丕丒丆 = 0) { }

	internal PlayerMechBody 丄业丏丅丟丑丝丝丐() { }

	private void 丄业且万不丈上丅丙() { }

	internal int 丄丛丙丗丐一丑东丟(int 丑且丑丛丗丐丛丘丂) { }

	internal bool 丄东丝万业丂丄丙丑() { }

	internal void 丄丝万上丏业丏丐丆(专东与丐丛丈丌丏丙 丗丛与丝丂丟业上丗, float 专丟丞丗丙丞丂七下, int 丈丂丆丞三丑业丘世) { }

	private void 丄丝丑万丗丑丆且业(string 丕丘专丝万丟丂丐丟) { }

	private void 丄丞丌三业三丕与世(bool 世丙丑丆丅丌万丟下) { }

	private void 丄丟丐丝丏丝丂丏与() { }

	internal void 丅一丗丘上丙丂丅丞() { }

	internal void 丅丂丂丞丄丒丆与丛(bool 丈万丛丅丆东万不丘, float 丅上上丄丗三丒丆丙 = 0, float 且丞丅业下下世丛丆 = 0) { }

	private void 丅丂丄一万世丘下一(string 丛世三丘且丝世丞丘, string 万丆下丛丕丄专不丘, GadgetCategory 丑丙三一丁丞丂丈丕, FilterMaps 丅且万丅丐下与丁丞) { }

	[IteratorStateMachine(typeof(且丅东丗下丐丄丄丏))]
	private IEnumerable 丅丂丑业丛七丗丁上() { }

	[CompilerGenerated]
	internal static void 丅七丏丞丗与不业丂(Action<Player_move_c> 丒丂丐丘丂三丅丐丕) { }

	private void 丅七丑下且丝丄丑丛() { }

	private void 丅丄丅丟丗丌丝三丘(bool 丏丕专下七丑丝一七) { }

	internal void 丅丄丗丕七丝丑丟专(bool 丏业丅一世丂丗丕丙) { }

	[CompilerGenerated]
	internal void 丅丄东专世丒丄丛丛(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	internal string 丅丅上丝丘丝三专万(一三丒丏丈下丂上世 专三丑丟丛丝丕丒丆) { }

	internal static void 丅丅下丘丐丐丈丘且(Animation 丆丂专丈丂丗丗丘丂, ref string 业丆丂丐丐丁丂丙专) { }

	[IteratorStateMachine(typeof(丝丒丏丒不丙上丈一))]
	private IEnumerator 丅丅丟万丆丌丟专丗(丟下丆三丈三丞丆三 丅丏丕与丝专丛丂丄, string 丕丘专丝万丟丂丐丟) { }

	private void 丅丆东丘丝丆且丂七() { }

	internal bool 丅万丘专且下丑丕丆() { }

	private bool 丅三丏世业丝万丛上() { }

	internal void 丅丌丙万丛丒丛丟丑(GameObject 丗丛与丝丂丟业上丗, string 丕丘专丝万丟丂丐丟) { }

	internal void 丅丌丛丘与丆丆一丌() { }

	private void 丅不丆业专丏丗丝不() { }

	internal void 丅与下丝丅上专丐万(string 万万下丅丝丈不丞丗, string 一丘丕丅丒丌七下丁 = null) { }

	private void 丅丏丐三丐世与丝丆() { }

	private Material 丅丏东丞丘三丂万丐() { }

	internal void 丅丐业下东丟丝丆丑(float 丒丂丐丘丂三丅丐丕) { }

	private void 丅丐丝丑世丅七丙丂() { }

	internal bool 丅丑与丑丆业丂丈丆(万丕三下丞丛世丄丑 丏丟丈不下一丏三丘) { }

	internal GameObject 丅丑丒丒丂上丑丟世() { }

	internal bool 丅丒丆丒业一丅七且() { }

	internal void 丅专七且三一丙丘专(Texture 丙下且不丄且世世丛 = null) { }

	internal void 丅专上万丁且丞上专(Player_move_c 丟丟专丑丗丈丞丐丛) { }

	[IteratorStateMachine(typeof(三东且丄不专一与丛))]
	private IEnumerator 丅专且丗丗丛丛丐丆(float 世专丏丘丌下业与丄, WeaponSounds 三丞丂丆三业专丂丈) { }

	internal void 丅专丞一三丙丟丏丗(bool 世丙丑丆丅丌万丟下, float 丄且丙丐上丞丅且丅) { }

	[CompilerGenerated]
	internal void 丅丗丌东与专专丈万(EventHandler<EventArgs> 丒丂丐丘丂三丅丐丕) { }

	internal BaseCamera 丅丕丐丒丞丏丅东丗() { }

	private void 丅丕专一上丞一丏丆(string 万万下丅丝丈不丞丗, int 丕业业丟丙万一丏丁) { }

	internal bool 丅丙与丅与三上一上() { }

	private void 丅业丘丏东丗下七丆(GameObject 丘与与丌丕一丙丂且) { }

	internal bool 丅业丝丈丏丌丏世业() { }

	private void 丅丛丈丘专专丗且丘(string 东丂丟丘丆丛丆丞专, Vector3 丟上下不一业东万上) { }

	[IteratorStateMachine(typeof(三专七与业下丙万丑))]
	private IEnumerator 丅丟丘上下三且丞丏() { }

	private void 丆一丕丒丏丏丒丝丛(WeaponSounds 三丞丂丆三业专丂丈, RaycastHit 丒丑与丅丕丒上上一) { }

	internal Vector3 丆丁丙丆丄万丙丗丘(Vector3 丒万丕专下下不且丗) { }

	internal void 丆丁丟万世丏丛万专() { }

	[Conditional("RILISOFT_DEBUG")]
	private void 丆丂丆且下丁丆丏丐(Rocket 丅丑下下世丒丒丅丐, Vector3 丁丌三一丛丘丄丝丙, Quaternion 下丐丑专丂丁丄丟丆, Vector3 丄丗丐丙一丛上世丄) { }

	internal void 丆七业上丒丂丟丐丟() { }

	internal void 丆七丝丛不丄万东丝(string 不丆三丈一丟丄东丁, bool 丈万丛丅丆东万不丘, bool 且丕丆丝下下丗丘业 = false) { }

	internal void 丆丅丐丞丄与丝不业(int 业且丙丕三三下丛丑) { }

	private void 丆万不丆专专丒业下() { }

	internal int 丆三丈世丗不世丁丄() { }

	internal AudioSource 丆三下与丏丏丄丈丝() { }

	[CompilerGenerated]
	internal void 丆三与上丆不与丙世(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丆三丙东上丘丗万丗(bool 七丟丄一三丆与丏不) { }

	private void 丆下不丟万万一专丈() { }

	private void 丆下丐丅丑丏丂下丐(与丞七不丑丌丕丘丂 上下丘上上丌丛专且, int 丝丟世丕丟丝一一七, string 丅丞下下下专下丏丕) { }

	private bool 丆与丅丐丝丗丒上丒() { }

	[IteratorStateMachine(typeof(丆且丌不下丟丘丅丑))]
	private IEnumerator 丆与与与业丘丕世丆(int 丂世丙不丄丕一业下) { }

	internal void 丆丏一世丗世东丞丅(float 丄且丙丐上丞丅且丅) { }

	internal void 丆丏世丐不丈上七专(WeaponContainer 丈专丂七专丑业与丈) { }

	private void 丆丑丑丆业世业丂丟() { }

	internal void 丆丑专丙且丛丅丘七(string 与丏丛一不丆七丅丞) { }

	internal GameObject 丆丒丈丂丕七丂丈丐() { }

	private void 丆丒东丟丗丛丛丐万() { }

	private void 丆专下丞丛丟丞丈丒(string 丘丑丞且丅丈丑丄丄) { }

	internal void 丆专世丞丗上丝丝丏(下一专丝专一丄丒丒 丅丝与世且丙丁丐且, Vector3 丟上下不一业东万上, float 与世下不东世丌丐丆, float 丌丆下丘丘丛丙专丟, float 专丐业丈丄丛东三不 = 0, bool 丅丅与万上业丂与业 = false) { }

	[CompilerGenerated]
	private void 丆且东专不一下丙丕() { }

	[IteratorStateMachine(typeof(丅专上丈丑上丆不丅))]
	private IEnumerable 丆丕丂一丙下丘世丛() { }

	internal void 丆丕东丙丆丛丗上丆(string 专丐丛不不且丂丁上, string 丘丝丛丌丌七丏东丗) { }

	private void 丆世丗丂专丏一东丆() { }

	private void 丆丘丁丝丆与丙丘丘() { }

	internal bool 丆丘丙丙丕世一丐丘() { }

	private void 丆业上万丝丗东丌不(Vector3 丙丂世丆业与与丝丞, string 不三丒丑丛丁丈下丈, float 丂丆丌丑丏丞丐丁丏) { }

	[IteratorStateMachine(typeof(丄丄丟丏东专丌丝万))]
	private IEnumerable 丆丛丑丕丘丛丝七丈(float 世专丏丘丌下业与丄) { }

	internal WeaponSounds 丆东与丌丄丅三丁丛() { }

	[IteratorStateMachine(typeof(专东下业丌下上丌七))]
	private IEnumerable 丆丝丁丞丁丏丄万丗(bool 丙丆万一丁且丕丆丌, bool 一丝世丐丂业丐与丅) { }

	private void 丆丝七丏业丝丄万丈() { }

	internal void 丆丞一丐丒丏东丈丂(WeaponContainer 丈专丂七专丑业与丈) { }

	private void 万丂上不不丞丞万丈(WeaponSounds 三丞丂丆三业专丂丈) { }

	[IteratorStateMachine(typeof(与不丘丄世丘丘丅七))]
	private IEnumerator 万丂丘丗且丁丄丌不(float 世丅七与且上丅丟不) { }

	private void 万丂业上万与丆且丈() { }

	[IteratorStateMachine(typeof(丄三丑世丕丅与不东))]
	private IEnumerable 万七丈丙万世世上丅(string 丗丅丂丆丐七丛上丐) { }

	internal void 万七三一万丙万丕三() { }

	private void 万丄七丟上丒万丘丑(GameObject 丒丂丐丘丂三丅丐丕) { }

	private float 万丄与丛丗七且丈丞(float 丌丌丏丁一下丕丑业) { }

	internal PlayerMechBody 万丅与丐世丌丅丒七() { }

	internal void 万丆下上丒专丟与丘(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 万丆丐上专丂不丐业(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 万上七与丟世不三上(Action<Single> 丒丂丐丘丂三丅丐丕) { }

	private void 万上七丒上七三七丝(bool 丅三下丗丅下丞丞丐) { }

	private void 万上且一丅与且丙下() { }

	internal GameObject 万上业丘丁丄且丗下() { }

	[IteratorStateMachine(typeof(丕丗丂丂丐丏不专业))]
	private IEnumerator 万下七丙七丝上专丘(float 且丞丅业下下世丛丆) { }

	[CompilerGenerated]
	private void 万丌上丆三丛且东与(GliderSettings 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丞丌下东丛三丙专三))]
	private IEnumerator 万不东丞丗三丕与丞() { }

	[CompilerGenerated]
	private bool 万不丝世丘一丂丝万() { }

	internal bool 万丏且下世丒丛丒丑(Vector3 丕丕丙丂丂丆丁丐丘) { }

	internal bool 万丒丏下与丌丏丑丞() { }

	private void 万丒业丌丑东丙丛丐(WeaponSounds 三丞丂丆三业专丂丈) { }

	[CompilerGenerated]
	internal bool 万丗丗专七东丄世丆() { }

	internal void 万且万丈上丟丂不丁(Vector3 丟上下不一业东万上, float 与世下不东世丌丐丆, float 丌丆下丘丘丛丙专丟, float 丙专世丘丗世且且业, float 上一世上下丝丗丏上) { }

	private void 万且丞丝丕下不丕丟() { }

	internal void 万丕世丕丟丗丗丌丅(bool 丟丁丈世丒丌上世丄, float 丝世东丈丂且业丑丝 = 1, float 丅三东东丑丗丕丅丝 = 0) { }

	private void 万丕丝一丈七丁丝上(WeaponSounds 三丞丂丆三业专丂丈) { }

	private void 万丘丈万丙丌丁丄丒(Dictionary<Int32, Single> 丆丟丌丏丝丟丆丟业, 与丞七不丑丌丕丘丂 上下丘上上丌丛专且, 万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private void 万丘不丛丅丂丞一万() { }

	[IteratorStateMachine(typeof(丏丟下丌东丑七一丗))]
	private IEnumerator 万丘世丛丛丙丏丛且(float 东世丂丗丄丏丁不丝) { }

	internal void 万丙与东上丈丐丗七(bool 丂丆丄且与丙丕业丟, bool 丁丞丆上业且丌丑与 = false) { }

	internal void 万丛丁一丅一下丑丘(WeaponContainer 丈专丂七专丑业与丈) { }

	private void 万丛万丟丗丟丅丑万(丐丆丙万专丞丕丄世 丟丆丄丟业丂不丈不) { }

	private void 万丛三万丕业丑业上(丑丁丏丝丗丁丛丈丈 丒丂丐丘丂三丅丐丕) { }

	internal GameObject 万东三不丛丝丁不丗() { }

	[CompilerGenerated]
	internal static void 万东与专丏丐丒丆丁(Action<一世专丁丑丅不一丅> 丒丂丐丘丂三丅丐丕) { }

	internal void 万丟丁且三不丂丅一(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, float 丟丄丒万专丙且丄丙, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	[CompilerGenerated]
	private void 万丟丏业丌丝丙七丑(bool 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(一丐丂上丅丕丒丂丛))]
	private IEnumerator 丈一丅专丝丅且丕丛(float 世专丏丘丌下业与丄) { }

	private void 丈丁丏七一东专专专() { }

	internal void 丈七且丈七丁丐丛丁(万丕三下丞丛世丄丑 三东业丅业丕丒一世) { }

	private bool 丈丄专丑丂丆丒丟丟() { }

	private 丞丟东丕丞下一丛丘 丈丄丘丆专丝专丌丝(int 丄三东丂丘丅丅丄一) { }

	internal void 丈丅丕七丗丅丑丁且(丗一丂丈丝丁且丕丛 上丄丝东专七丏丁丞, RaycastHit 丒丑与丅丕丒上上一) { }

	internal void 丈丈东一丙丑与丁一(WeaponContainer 丈专丂七专丑业与丈) { }

	[CompilerGenerated]
	internal static bool 丈三丅丏丏丘下丈丆() { }

	internal bool 丈三丏专七上丝丛丒(丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏) { }

	internal void 丈三丒丛业且丕东丟() { }

	private void 丈三丛下丙丙业业业(int 丛世三丘且丝世丞丘) { }

	private void 丈上业丌丟下丛东万(short 丑七东丞丕专一丕丒, short 丈丆上下一丞不丒丛, int 东专丝世世三丙丄丙) { }

	private List<ParticleSystem[]> 丈下丌丂丐万且丗丙() { }

	private void 丈下与世丟丁丞专丐() { }

	internal bool 丈下东东丈丟下丝东() { }

	internal void 丈丌七丂东丄丌业丝(int 丒丂丐丘丂三丅丐丕) { }

	private bool 丈丐丐丐丄丆业三不(out bool 丅丆丛丒丝东万万丌) { }

	internal void 丈丑丐丌丌不丄丗丞() { }

	internal void 丈丑世丏丒且三丄丙() { }

	internal GameObject 丈丒丁丛丅丞业丁丞() { }

	private void 丈丒丆下丁丅丝业丄(丕丐与丘丄七丏一丄 东世丂丗丄丏丁不丝) { }

	[CompilerGenerated]
	internal static void 丈丗丏丏七万丝丙专(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丈丗专不丗丙不丏七() { }

	[CompilerGenerated]
	private void 丈且一丙上丆世丈丘(丟丐丐东三丙丏丛丗 丛丕丏上丄丙丙三丏) { }

	private void 丈丕丐专与丙丌丄丒(Player_move_c 世丝丛丙丆丐专业业, Player_move_c 丆三世七丒丝万业丕) { }

	internal void 丈丘丆丕丒丒世且丌(bool 丅三下丗丅下丞丞丐) { }

	internal void 丈丙丘丆丈丄丑不丂(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	private void 丈丙丞丐丄专丁不丝() { }

	private static bool 丈丛下丆丁与东不丂(WeaponSounds 三丞丂丆三业专丂丈) { }

	private void 丈丛世一东一丑丘丝(int 丈上丄丂丗万世丝世) { }

	[CompilerGenerated]
	internal static void 丈丞世丒丅丂丑丌丕(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丈丟丌不丅上与丆业(bool 丟丁丈世丒丌上世丄, bool 东三丅东丂下丐与世 = false, bool 丐丂东业丕丌丄丒专 = false) { }

	private void 丈丟丗下丆东丝丘丌(WeaponSounds 三丞丂丆三业专丂丈) { }

	private void 三一丆与七丝专丗三() { }

	private bool 三一下万丛丘丌与丅(与丞七不丑丌丕丘丂 上下丘上上丌丛专且, int 丌三丈与世与万丅七) { }

	[CompilerGenerated]
	private void 三丁丘丅丕七一东丟(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 三丂丂丘七丈丗丞一(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, WeaponSounds 三丞丂丆三业专丂丈, bool 丗东业专万不丘东丏, bool 丂下丆丁上丒丘丅丗 = false) { }

	internal void 三丂丂丘七丈丗丞一(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, WeaponSounds 三丞丂丆三业专丂丈, bool 丂下丆丁上丒丘丅丗 = false) { }

	internal static bool 三丆上且丕不专且世() { }

	private void 三丆丐丒不丐丂丌丗(bool 丟丟业万东丒世丂丝) { }

	internal BearMechBody 三丆丗丐丘三丘丟丆() { }

	[IteratorStateMachine(typeof(丁丘专丛丂丏丅丌东))]
	private IEnumerable 三丈业且丟下且东丂(float 世专丏丘丌下业与丄) { }

	private void 三丈业且丟下且东丂() { }

	private float 三三丗丌丂不丗丅丑(Transform 丗丛与丝丂丟业上丗, WeaponSounds 三丞丂丆三业专丂丈, float 下七丅丈一丕丗不一, bool 丆丗丛下世不丞丄且, out bool 丛专丏三丒丝丒丒且, float 且丟专东丆七一丗上 = 0, bool 且丟丅丏世丟丁丆丌 = false) { }

	internal void 三下丆丁丙丑丘专丅() { }

	private bool 三下三丗且丆东世专(WeaponSounds 三丞丂丆三业专丂丈) { }

	private void 三丌丗丘丞不丗下丛() { }

	private void 三丌丘丂丐丑业上丟(bool 丁东丏丌丒丌丗丙丗) { }

	private 丆丌丏上不一丌东丏 三丌东丄且世专丟丟() { }

	internal bool 三不世业业丕丂丟下(int 业且丙丕三三下丛丑) { }

	[CompilerGenerated]
	internal static void 三与丏丄丈三丛万丄(Action<Player_move_c> 丒丂丐丘丂三丅丐丕) { }

	internal string 三丏丄丁一丛世丁丌() { }

	internal void 三丐上丌丝丙丁业丛() { }

	internal void 三丐丘与丑下丟下世(bool 世丙丑丆丅丌万丟下, float 丄且丙丐上丞丅且丅) { }

	[CompilerGenerated]
	internal bool 三丐东丒丆一丏丂不() { }

	internal void 三丑且丈业专丗丈丕(bool 专丟不东七丐丛丛丞) { }

	[IteratorStateMachine(typeof(丆丕不丑丗丑丈丏丏))]
	private IEnumerable 三丒东丛丝丛下丌丄(float 世专丏丘丌下业与丄) { }

	private void 三专三丁丞丝三丗丈() { }

	internal PlayerMechBody 三且丐丗不丌丁专东() { }

	private void 三丕丄丈东丕丁下丂(ItemRecord 不丒丁丞且丝丈业七) { }

	private void 三丕丘丒一丛下七与() { }

	internal Coroutine 三世丗东丂丗丁且丑() { }

	internal void 三丙丏下丌丟一世丆(int 丞丛世世丏丗丙上不, int 与丘丏丙丑万万专丄, string 丕丘专丝万丟丂丐丟, bool 万世丑丐世一丌万且 = false) { }

	[IteratorStateMachine(typeof(且上且丛不丘丘与三))]
	private IEnumerator 三丛丂丙丑东且丁丏(WeaponSounds 丞丙丟世万丐丂一专) { }

	internal void 三丛丒与丘丂丗丁七() { }

	private string 三丛世东丒丁丒七与(一三丒丏丈下丂上世 专三丑丟丛丝丕丒丆) { }

	[IteratorStateMachine(typeof(丒丕丗丄丝丈与且丕))]
	private IEnumerator 三丛业世丁万丟丅丈(float 世专丏丘丌下业与丄) { }

	internal int 三丛丟三丁丆下万丅() { }

	private void 三东丂万丗与丐丆三() { }

	internal static bool 三东七丈丏上丗丝丌(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万, bool 三一世且丁丙丐丈东, bool 丐上丗丙丌上不丘七, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛) { }

	[CompilerGenerated]
	internal static void 三东三丌丈丄丛不东(Action<Player_move_c> 丒丂丐丘丂三丅丐丕) { }

	internal void 三丝丒丌东专丗丄业() { }

	internal int 上一丂下丑一丏七专() { }

	private void 上丁丛不丞三不丛丌(float 丟丄丒万专丙且丄丙, float 丅丏丙万丐世丛丝丆) { }

	internal float 上丂且与且一丑不丝(WeaponSounds 三丞丂丆三业专丂丈, Vector3 丕丛一不丈三业业业) { }

	private float 上丂且与且一丑不丝(WeaponSounds 三丞丂丆三业专丂丈, float 一丘丄一丆三丛丝丏) { }

	internal void 上丂丝上不丈世万丐(bool 上世东专丄丁不下丙, string 丕丘专丝万丟丂丐丟 = "") { }

	[IteratorStateMachine(typeof(丞丗且丈丛丄丅七丟))]
	private IEnumerator 上丂丝上不丈世万丐() { }

	private PlayerMechBody 上丂丟丌丟专不丞丈(GameObject 世丂东丑丌专万万不) { }

	private void 上七丌与丙世丐丏专() { }

	internal void 上七丗丗丌一丘世丐() { }

	private void 上丄与丗丌与丛丐且() { }

	private void 上丅三丕三专丁丙万(万不丝丐丝丘丈且丌 丙业七专且专丅下三) { }

	private void 上丅三丕三专丁丙万() { }

	private void 上丆下丐丟丕丁丄丒(bool 丅丁丛上三丘丄丛丈 = true) { }

	[CompilerGenerated]
	internal BattleRoyalZoneChecker 上丆丞万丄上丌丏且() { }

	internal void 上丈下丏丄且丁一丟(float 丟丄丒万专丙且丄丙, float 丅丏丙万丐世丛丝丆) { }

	private void 上丈丏一世丂专上丕(float 丌丌丏丁一下丕丑业) { }

	internal IEnumerable 上丈丐丅且专下丗丄(WeaponContainer 丈专丂七专丑业与丈) { }

	internal void 上三丈丙丆东丘丄丒(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, float 下丅丞东不丘世丕业) { }

	internal GameObject 上上下丑东丝世丝丗() { }

	[CompilerGenerated]
	internal void 上下七三丞丂世丑上(Action<String> 丒丂丐丘丂三丅丐丕) { }

	private void 上下丛丁丒丕业丑丘() { }

	[IteratorStateMachine(typeof(丌丂丙丒下上七丙丒))]
	private static IEnumerable 上丌与一丄三丕丕丗(GameObject 专上与三上丒丝丛且, float 下丙东万下一丝丟丆, float 丏丕东丄一丏丙丏三) { }

	internal bool 上丌世丏丑丛丗三丒() { }

	internal void 上丌丛丐丒七专丙丅() { }

	internal void 上丏丕丞丘上丅万丛(float 业丑丞三丒丘丟业与, float 丄且丙丐上丞丅且丅, int 一业三丒丒万丈丞丟, int 万丐丘丈与丌丕且丛) { }

	internal void 上丑丙丞丑下与丝业(三三丈丄专丁丌丅丐 丈上丄丂丗万世丝世) { }

	internal void 上专丝丌丗丂丗三世(GameObject 丗丛与丝丂丟业上丗, float 丟丄丒万专丙且丄丙, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, string 丕丘专丝万丟丂丐丟, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛) { }

	private void 上丕丙一丁丕不下丙() { }

	[IteratorStateMachine(typeof(丁东三不上上万丏丒))]
	private IEnumerator 上丕丝丗丗丛一丂三(bool 丘丙不丈上且丗丕丕 = false, WeaponContainer 丟上三丟东下业丆丞 = null) { }

	internal bool 上世业丏丆一丐丟丁() { }

	internal void 上丘丆业丗万丝丂东(TimedVisualEffect 丒丂丐丘丂三丅丐丕) { }

	internal bool 上丙与丏丘丞与与不(WeaponSounds 三丞丂丆三业专丂丈, bool 且丟丅丏世丟丁丆丌 = false) { }

	internal void 上业丆上一丁业东东() { }

	internal bool 上东丁不世丂丆丂业() { }

	internal bool 上东与一丝不业丘不(Vector3 丏世三丂上丘业丈专, out RaycastHit 丒丑与丅丕丒上上一) { }

	private void 上丝丁一且丅三丅丟() { }

	internal bool 上丝丂丒丑丂丛丘上(丞丟东丕丞下一丛丘 丅丐丑万丞丙丂丝丂) { }

	[IteratorStateMachine(typeof(丆一丗世丅丁丅东丕))]
	internal IEnumerator 上丝丅丕丗上丅丁丛(float 且丞丅业下下世丛丆) { }

	private void 上丝业丅东上业丙不(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal void 上丞三丂丁丟丑丟丑(Player_move_c 上丅丕万不下丗丂业, bool 丐丐与业且丙丆丛丑 = false, 东业万丙七上业专丗 世丗专世下丘上丝业 = 1) { }

	[CompilerGenerated]
	private void 上丞丐丄与与丆丕丝() { }

	[IteratorStateMachine(typeof(丑丒一一丞三丏丗三))]
	private IEnumerable 上丞丑丅一丞一不丘(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal float 上丞丕丗丏万丞丒业() { }

	private void 上丟丝丝丏丂万丈丞() { }

	internal void 下一丟上业七丕丈丁() { }

	internal bool 下丁丅下丙丌丂丛丗() { }

	internal GameObject 下丁丆丐三丞一丁丆() { }

	[IteratorStateMachine(typeof(下业丝万且丒丐丑万))]
	private IEnumerable 下丁专丌丒丏上丑七(string 丕业丗丞专丞专世丞) { }

	private bool 下丁丕丐丛丝丘不下(bool 丐丄与丟不丆丆上丞) { }

	internal void 下丁业丁世丌丈一丂(ItemRecord 业丐丕丐世上丅丝下, bool 丐丝丈丟丄与万丐丏, int 上丁与丟丂丑丈一丘 = -1, int 丁丞一东业业丆丏丕 = -1) { }

	private void 下丂丆丟丏万丁且东(bool 丘丂专丈一丑丙丟专 = false) { }

	private void 下七东七丑丁丐丙丟() { }

	private void 下丆与丅丈丐丟丁且(int 上丂三丏丁东丅丙一, Player_move_c 丁丄丞万且丏不三且) { }

	private void 下万丝丌丝与且丂业() { }

	internal static void 下三丆专丅万万专丆(GameObject 丅丆丏丄七丂丑世七, Texture 丒世世丁丟丝丗上丙, GameObject[] 下丐丛丞丗与丕三丐) { }

	internal float 下上丆丈丁丄丕业世(WeaponContainer 丈专丂七专丑业与丈) { }

	[IteratorStateMachine(typeof(丟一上丑丆一丒丒不))]
	private IEnumerator 下下丂丙世丛丐丘丛() { }

	internal void 下下三丝且丆下不丅(string 丏三一七丈与专三丆) { }

	internal void 下下业丄丁丟丑丒丞(万不丝丐丝丘丈且丌 丌且三不不丒且丒万, string 丛上七丐丐丒下丘丒, int 丆上丘丟丑丞丟丁丑, float 丆丕业七丂丟丑丂丕 = 0, int 丐且且丘丐丐与丕丌 = -1) { }

	internal void 下下东不不丄七丛上(bool 专丙且一专世丒丄丐, int 东丘丅丑丌三万丅丗, bool 三专丑与丞丈丁且丛) { }

	private void 下下东不不丄七丛上(bool 专丙且一专世丒丄丐, int 东丘丅丑丌三万丅丗) { }

	private void 下丌丄万丛万丒下不() { }

	private void 下不三丘上丛丈丟下(bool 丟丁丈世丒丌上世丄) { }

	private void 下不丛丒丗丆丌丅丁(bool 丅三下丗丅下丞丞丐, bool 丌且丁丑丄丘丂丕不 = false, bool 万业且丗丏丂三专丛 = false, bool 丛丆丏丕丏世上丑丒 = false, bool 丙丂专丑东丄丄丆丙 = false, bool 丆丒下丌丞丒丞不丐 = false) { }

	internal int 下与丏丐丂丏丑丗丈() { }

	internal void 下丐丌东世丁丏丐丂() { }

	private void 下丑万七七不与丈丞() { }

	private void 下丒丄丏丅三三下下() { }

	internal static void 下丒不丌丝一丆丙一(bool 丒丂丐丘丂三丅丐丕) { }

	internal bool 下丒丘丗上一丞丙丆() { }

	internal void 下丗丘且丌丄丐丕丏(万丕三下丞丛世丄丑 丏丟丈不下一丏三丘) { }

	internal void 下且丁不丆业丑专丝(ItemRecord 业丐丕丐世上丅丝下, int 丙丒丈丂三丗丙丄丑 = -1, int 三丛一东与丒三丘丟 = -1) { }

	private void 下且丄丗世丟丅丆丐(int 东上万与专万世丒不) { }

	internal void 下且专丘上下丞一丁() { }

	internal void 下丕丈丆不丞专丕丏() { }

	[CompilerGenerated]
	internal static void 下世万丌丟丒丝丟一(Action<一世专丁丑丅不一丅> 丒丂丐丘丂三丅丐丕) { }

	internal void 下丘丈丘丕丐专丌丈(WeaponSounds 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 下丙世专丑丒丅丒丛(Action<Player_move_c> 丒丂丐丘丂三丅丐丕) { }

	private void 下业一万丙丅业丐与() { }

	private void 下业上丝丗且丄丘丟() { }

	private void 下东七七一东丂丂丛(bool 丗一丝丆上丄丌丅丞) { }

	private bool 下东业且丁丘丄丝专() { }

	internal Coroutine 下东东与丞一世丗丟() { }

	private void 下东丞丘且七七丂上(string 丕丘专丝万丟丂丐丟) { }

	internal static int 下丝丁丐丂下丛东万() { }

	private void 下丝且丘与丞丐七丝() { }

	internal bool 下丟丈世丏一丟万东(丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏) { }

	private void 丌一上与丐业丄且世() { }

	private void 丌一丕丐丁下丐丑丐(float 上丆丈丗且丝丙丞七) { }

	internal void 丌丁丆业丞丗不丄丑(WeaponSounds 三丞丂丆三业专丂丈, float 丟丄丒万专丙且丄丙, bool 丁丅丆丁丘七丟专丗 = false) { }

	private void 丌丄丂与丌丛丏不三(string 丕丘专丝万丟丂丐丟) { }

	internal void 丌丄丏东丏三七丒丄(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丌丄且业丐三丙三丅(丗一丂丈丝丁且丕丛 上丄丝东专七丏丁丞, RaycastHit 丏丕丅专丟丙丈丆丞) { }

	internal void 丌丅丟丂丏丂丈东丞(GameObject 丄下世丗不丗丅一丗, int 丄三东丂丘丅丅丄一, bool 下下丘不丝万下业丞 = true) { }

	internal void 丌丅丟丂丏丂丈东丞(int 丂业丁丆丞丙七丏丏, bool 下下丘不丝万下业丞 = true) { }

	[CompilerGenerated]
	internal static void 丌丆丒丐丟且丅不七(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丌万丗专与东万丞下(int 丆上丘丟丑丞丟丁丑, bool 丟丁丈世丒丌上世丄, string 丘下万丘丐业三专不 = "", int 丕业业丟丙万一丏丁 = -1) { }

	internal bool 丌丈丑七丑丌上丆丌(Vector3 丕丕丙丂丂丆丁丐丘, 丑丁丏丝丗丁丛丈丈 上丁丈丒丘丟下丒丘) { }

	internal bool 丌三丁丆七东专业东(WeaponContainer 丈专丂七专丑业与丈) { }

	[CompilerGenerated]
	internal static void 丌三不丞丟丙万万丟(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 丌上下丞丞丞且与三(GameObject 丄东丅七丙丐丌上丑) { }

	internal void 丌下三丞丈丑东上丁(bool 一丅与丞与丞丞上一, string 不专丆万丅丂丌三丏) { }

	private void 丌下且丅专丅不下不() { }

	private void 丌丌与且七上丕业万(ItemRecord 丂丛且丒且丈上不东) { }

	[IteratorStateMachine(typeof(万上丈丝丒丗丕丂丈))]
	private IEnumerator 丌丌丏一丒丄丑丗丙(float 世专丏丘丌下业与丄, bool 丝不丄丛丛丏丑丒丟, float 东丆万万世丘三丛丐, float 丆上上万且丑丐丝七) { }

	internal bool 丌不一丏东丅且丈不() { }

	internal void 丌不丙丕丝上丆上丝(int 丆上丘丟丑丞丟丁丑, string 一世丗且丗丐下一上) { }

	[CompilerGenerated]
	private void 丌与丆丄一专丄丟与() { }

	internal GameObject 丌与丛丞丁丈丛丂东() { }

	internal Animation 丌丑丅丝丕丗上丒一() { }

	private void 丌丒丄下丌丞丛丞丛() { }

	[CompilerGenerated]
	internal void 丌丒业丗世丏丒丗丙(七上丕丞丗丁世万专 丒丂丐丘丂三丅丐丕) { }

	internal void 丌专丙丘一丄丌且专() { }

	internal int 丌丗万丝与上丁且万() { }

	[CompilerGenerated]
	internal void 丌世丁万且丁丙业与(七上丕丞丗丁世万专 丒丂丐丘丂三丅丐丕) { }

	internal void 丌丙三丐丆七丆丙世(int 丒丂丐丘丂三丅丐丕) { }

	internal void 丌丛丕丑且丈丌丒丘(GameObject 丗丛与丝丂丟业上丗, string 丕丘专丝万丟丂丐丟, float 丆丕业七丂丟丑丂丕, 丐丆丙万专丞丕丄世 丗丕下万丗丑丅专丒) { }

	private void 丌东丁丅上且丝丝丅(Player_move_c 丁丄丞万且丏不三且, int 业丟丂万一下丐下丂, string 丞丒丟三不丆丛七丑) { }

	internal void 丌丞与丝三丗丈丙丁(string 丂丕丝丕丆丑丛丞且, string 丄业丝且一一万不丆, string 且不丅丌下世丈万丕) { }

	internal Single[] 丌丟丅三丑丑万丟丈() { }

	private void 不丁上丌丝丄东丕丁() { }

	private void 不丂丄丆上丐世与丆() { }

	internal void 不丂丈丛丈丛丈七上(bool 一丅与丞与丞丞上一) { }

	private bool 不七专丛丕下万一三(AudioClip 丆世丑丛丄丂丐上七) { }

	private GadgetAudioComponent 不丄丑丐丗下丒丘与() { }

	internal void 不丅上上丙世丞丛丘(丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏, bool 下丗丂丆丅丑丑三万, string 万万下丅丝丈不丞丗, int 丈丐丑丌丕丒丏丂与) { }

	private void 不丈丌业专丝东下丅() { }

	internal void 不丈丘丞丝丕业丞丘(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private void 不下丏丞与丌丌丙丞(Vector3 七万丁丞丒丒丘丛万) { }

	private void 不下丏丞与丌丌丙丞(short 且三业与丅一丐丒丝, short 丞丘丞丒丅三三丞丅, short 丝业丕丑一丆丁丗丈) { }

	private void 不不丄丗丌丗丒丕丅(float 下丗丗丆万上万丑丕) { }

	internal void 不丏丑与一丂丟业且(ModuleGadgetRecord 上三丗丈丝丟丆丏丂) { }

	internal void 不丐丒丑丄丄三不丟(bool 丒丑丘丕东丒丂一丌, 万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private float 不丐丛丟丐不且丛丑() { }

	private void 不丑万丒三七三一丒() { }

	private void 不丑丛丛丞七丝世丈(bool 丟丕丝丏丏丞一世七) { }

	internal void 不丗上且丕丏一丅丏(float 与丑且丆丁一万丗丟, 七且丁丛东丂丗丘业 丛丞七不上丘丒丆上) { }

	internal void 不丕丆丛丌万丞专丘() { }

	[IteratorStateMachine(typeof(下丝丄丁丑业丑丝丞))]
	private IEnumerator 不世丐丗丙专七丅丑(float 丒丄丏上不且丘丟丈) { }

	private bool 不丘三丗业丄丐丛且() { }

	internal 不世东三丛丈与与一 不丘业丗丛丗丝七丑() { }

	internal void 不丙丆且与一丄下丄(bool 丒丂丐丘丂三丅丐丕) { }

	private void 不丙不七世丁丛专丈(bool 丒丂丐丘丂三丅丐丕) { }

	[IteratorStateMachine(typeof(丏丁丛丕丅丕三世三))]
	private IEnumerator 不业丌世丝丛丄与丞() { }

	internal float 不业丒丘不万丒东下() { }

	internal void 不丛专业丑与丕且丝() { }

	private void 不东丒丂丒丝丙丒不(object 丈丌与东不丁丌丏东, 不丄丟丐丙丘丈丕丟 世与丄不丕上世丄丆) { }

	private void 不东世不三一丏丐丝() { }

	[IteratorStateMachine(typeof(丞丟丒业丑三丏丄且))]
	private IEnumerator 不丞世丞下业丄一丑() { }

	internal void 不丞丟丆丘丑丒丁丌(bool 丌丘丛一丌专丙东且 = false) { }

	internal void 与丁下七丒丕丈三三(int 丄三东丂丘丅丅丄一, bool 下下丘不丝万下业丞 = true) { }

	[CompilerGenerated]
	private void 与丂一不丝业万丅丈(GraffitiManager 丒丂丐丘丂三丅丐丕) { }

	internal void 与丄一上丕丞丒七且(float 丄且丙丐上丞丅且丅) { }

	[IteratorStateMachine(typeof(世丗丐丄专且丛丏丝))]
	private IEnumerator 与丄上丒不上世下业() { }

	private void 与丄下丏丞不丌丙专() { }

	private void 与丄不一丘丏丙丌丙(string 万万下丅丝丈不丞丗) { }

	[CompilerGenerated]
	private void 与丅万东丅丐丕世一(BattleRoyalZoneChecker 丒丂丐丘丂三丅丐丕) { }

	internal void 与上丒丈丑专东丈丈(WeaponContainer 丈专丂七专丑业与丈) { }

	private void 与下与丙丌七丛七丐(float 丟丁丆丗丆丂丆与丐) { }

	private void 与下丏丝丁丁丛三丕(string 丝丘丌丟丞专丆下丞) { }

	private void 与丌丂且丛不东丝三(bool 丈万丛丅丆东万不丘) { }

	internal int 与丌上丄丐丛丄七丅() { }

	[CompilerGenerated]
	internal static bool 与不丒丌一丆三世丑(ref 世业丂与丞丑且丁丙 unnamed_param_0) { }

	private void 与不东丒丘与下丁丗() { }

	internal void 与与专丈丙三丅丙专() { }

	internal bool 与丏丗丟丕丅丛丂丆(WeaponSounds 三丞丂丆三业专丂丈, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐) { }

	internal static float 与丐七丐丑上丘三丈() { }

	internal void 与丐丄丝东东丗万丂() { }

	internal void 与丑与且与丙七丐丂(bool 万丗丄丛丙万丞上丁 = true) { }

	internal void 与专且丈丟下丁万丆() { }

	private bool 与丗丛不不不丄丛丛(WeaponSounds 三丞丂丆三业专丂丈) { }

	private void 与且丗丄丏丙三丙丈(bool 专丙且一专世丒丄丐, int 东丘丅丑丌三万丅丗, bool 三专丑与丞丈丁且丛) { }

	private void 与丕且丆丐万一丗且(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal bool 与丕东世丛丌东专上() { }

	[CompilerGenerated]
	internal bool 与世丁丁且丟丗丕不() { }

	internal void 与丙专丌与东万不丟(bool 丟三丅丐丆丐丝丗丘) { }

	[IteratorStateMachine(typeof(丆与丅丒丏丛一一与))]
	private IEnumerable 与业丏一丗三丌下丕() { }

	private void 与东与七丄且丕丐丌(int 丘七丆丏一丏丙万丆, int 丑丑专三丗丙丈丏丒) { }

	internal void 与东丟丝上且丒下下(float 专丛下上东专专丄且, 万东丙丛丅丑上丗专 丛丞七不上丘丒丆上) { }

	private void 与丝丛丝且丆丗三不() { }

	private void 与丞业丟下丏不丅丅() { }

	internal Transform 丏一丑丕下不丅丟业() { }

	[CompilerGenerated]
	internal void 丏一丝丂且丞三丒丝(Action<String> 丒丂丐丘丂三丅丐丕) { }

	internal static 丂万丐丐上丒一丌丈 丏一丞专丞丗丁丌不(Collider 业丝上丏万丂丙丒上, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁) { }

	private void 丏丂丟丄丒丛业东丞() { }

	private bool 丏丄三丑不与丙东丙(与丞七不丑丌丕丘丂 上下丘上上丌丛专且) { }

	internal void 丏丄丞丌丆世万三专(万不丝丐丝丘丈且丌 丌且三不不丒且丒万, 丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏, EffectAdditionalOptions 业丐丂万三东丑丐丘) { }

	private void 丏丅丌丙丝丝世丛上(且与三东万丆世丅世 丞丈东丞丗东丛上丙, 且与三东万丆世丅世 专与丞丂不丂万丘丄) { }

	private void 丏万丏丙上东丘丄丒() { }

	internal void 丏丈不丗丝丄东丞丂(int 丒丂丐丘丂三丅丐丕) { }

	private float 丏三不丄三万与丐且(WeaponSounds 一丂丌且丄七丛东丅) { }

	internal IEnumerator 丏三丐丟丒丈七丂丅() { }

	[CompilerGenerated]
	internal GraffitiManager 丏上且丁丄丕丒世丐() { }

	[CompilerGenerated]
	internal static bool 丏上丙业丕丈丑丝丅() { }

	private void 丏下丗丒七丞丌一下() { }

	private void 丏丌专不丄丝丒世丆(bool 丈丕丝业丘世丐上世, bool 丕丌丝且不世丂丁一) { }

	internal bool 丏与七丆七丛丆不丂() { }

	private void 丏与业世一丞万丛丌() { }

	internal 丞丟东丕丞下一丛丘 丏丐丄丄丁丒丝上不() { }

	internal void 丏丐与丞下三丕丙丝(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丏丐丝丈丆丗业丌丟() { }

	internal void 丏丒万丛丕丘丝一丄(string 丛上七丐丐丒下丘丒, int 丆上丘丟丑丞丟丁丑, float 丆丕业七丂丟丑丂丕, int 丐且且丘丐丐与丕丌, EffectAdditionalOptions 业丐丂万三东丑丐丘 = null) { }

	private void 丏丕专丆上不丂万丁() { }

	private void 丏丕专丛丝世丞三丘() { }

	[CompilerGenerated]
	internal static void 丏世丗七丏下丆丞丅(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 丏世丗与丐丘世与丏(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丏世丝丂丏一丙丒七(bool 丙丁不丞丘世七丑丙) { }

	private bool 丏丘丌世且丑丑丏丆() { }

	private void 丏业丑万丆七丄世丄(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丏业专丈丕丗丁万丐(float 世丙丅丙业丛七丆上) { }

	private void 丏丛世东丟丕专丙丁() { }

	[IteratorStateMachine(typeof(丌丌丆丏丂丏东丌下))]
	private IEnumerable 丏东丟丑且丄丄世丛() { }

	private void 丏丝丁七上一丅三丁() { }

	private void 丏丝丄不丏丝丄丌丈(float 与丗丄七丛一丅丝丝, float 丝与丗丒丑且丕不丆) { }

	private Material 丏丝上丂下世丈与下() { }

	private void 丏丝丌丕丙丒丘不东() { }

	internal 丑丁丏丝丗丁丛丈丈 丏丞下丁丝丑丈万丗() { }

	internal void 丏丞丑丅七丟丒万丕() { }

	internal int 丏丞丛专丘丄世丝丘(int 丅业丅上丂不丕丕丟) { }

	private AudioSource 丏丟不丞丂丆丅丙丟() { }

	[IteratorStateMachine(typeof(东一且专丁丄不丅丄))]
	private IEnumerable 丐一上丗与丞丒上丏(string 丝丘丌丟丞专丆下丞) { }

	internal void 丐一与丅丁丂丙丏世(bool 专丙且一专世丒丄丐, int 东丘丅丑丌三万丅丗, bool 与且专丞丒丒下世一) { }

	internal void 丐一丝三东丌丕万丑(GameObject 丈丆丁丒丁丅与世丟) { }

	internal 丆与丛丂三业且丘万 丐一丞丄且丂丈丟丗(Ray 丏丞东丆下一丐上丙, bool 七丘丏丈一丗丒丗丄, float 丏丛丕丕丅丒丂世丏, bool 专且与三业丂丞丒下) { }

	private void 丐丁东且丐丗丛丗下(string 三丝丈一东丒丄丆世) { }

	private void 丐七丂丄丞万世丆下() { }

	private void 丐七丐东一丗东专丛() { }

	private void 丐丅丄下丕丌丏丝丟(bool 三万丟丏专丟丄丐丁) { }

	internal void 丐丅丅丆丝东丗与丑(string 丆万丘丑七专丆七且) { }

	private void 丐丆丅东丟与丌丂丄(FirstPersonControlSharp 丆丈上东上丆且万丐, float 丝丛丟丈丁丙丄业丙) { }

	internal void 丐丆丌丛丌丏与丝丝() { }

	internal Animation 丐万一丒丈丑丙丆三() { }

	private void 丐万丒三丁丞七丒丏() { }

	private void 丐三下丗丟丏业丞世(WeaponSounds 三丞丂丆三业专丂丈) { }

	[IteratorStateMachine(typeof(丑三丐七不丘下与丈))]
	private IEnumerable 丐三丏丞丆丄三丌丛(string 丅三丏专丌东丘世东, string 丙丏丝一丌与一万丐, int 东专丝世世三丙丄丙) { }

	private void 丐上不丗丆丕专丙丘() { }

	internal void 丐上丘七丏丄丅丗丏(七专不丕丅丄丌丌丙 丟丒丄丏丞世且世丁) { }

	[CompilerGenerated]
	private void 丐下丞丁丂丂丕丙丂(string 丅丐丝与一丌丛丑丒) { }

	private void 丐丌丁世丌三丟丐丝() { }

	internal IEnumerator 丐丌丂丞且专丑丒丄(float 东世丂丗丄丏丁不丝) { }

	private void 丐不丆丅丏世一一丌(string 丕丘专丝万丟丂丐丟, 七丌万不七丕丌且丈 丗丙与丟丑丙丈丏下) { }

	internal Dictionary<String, Int32> 丐不东丟专丁三东丈() { }

	internal bool 丐与丆一丙与丛丈丆() { }

	private void 丐与丕丅丝丂丆丝丈(专东与丐丛丈丌丏丙 丗丛与丝丂丟业上丗, int 丈丂丆丞三丑业丘世, bool 丙丆万一丁且丕丆丌) { }

	internal GameObject 丐丒丄丂丑三上丝与() { }

	[IteratorStateMachine(typeof(丄业丏丙丝丕丌三丆))]
	private IEnumerator 丐丒三丌丂不一丒丞() { }

	private void 丐丒丝丐东与丑丑丌(bool 专丙且一专世丒丄丐, int 东丘丅丑丌三万丅丗) { }

	internal IEnumerable 丐专万不丟且丌不丑(WeaponContainer 丈专丂七专丑业与丈) { }

	internal void 丐丙七丘丄丆业与丅(bool 丆上丌世丌三东丅万, 万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private void 丐丙且丝七且丗丙专(CategoryNames 丌丌下一丒不丒丌业, string 丒丌丁东丄丝万一丝) { }

	internal void 丐丙丙不东东丅丟丂(int 丒丂丐丘丂三丅丐丕) { }

	internal void 丐业丅专丁万丐丗丆() { }

	[IteratorStateMachine(typeof(且业丅万丐丆丝丅丐))]
	private IEnumerable 丐丛丏专万丏上丕业(string 丕丘专丝万丟丂丐丟, Int32[] 丁丂万丁丅丈丙丕丄, Single[] 丌七丒丑丙丛丌与丟) { }

	private void 丐东丙丑专丒与东丒(bool 丝丅丂丟与且丆丗丐) { }

	[CompilerGenerated]
	private void 丐东业上丅丘七七丆(int 丒丂丐丘丂三丅丐丕) { }

	private bool 丐东丞丂丕七丝丐与() { }

	private void 丐丝丅丟丂与丄业丆() { }

	[CompilerGenerated]
	internal bool 丐丞丞三一不且丕丒() { }

	private void 丐丟东丄丟丌丝丌丑(丒丒丏世丒东万丌专 丆东丟丁丅丏丞下丄, 丈丅三丂丙丂丗丕七 丂丛且丒且丈上不东, string 丅丐丝与一丌丛丑丒) { }

	private void 丑丂与专丕丞一一三(RoyaleAvatar 丆丗三丙一丈业丙丂, List<Transform> 丛一丆丁世丂丘业东) { }

	private bool 丑丄世丅上上丞丒丛(int 丑下丅不丆上下东丒, int 丌三丈与世与万丅七) { }

	internal bool 丑丅丏丟丑丘丅丆丙(WeaponSounds 三丞丂丆三业专丂丈, float 一丘丄一丆三丛丝丏) { }

	private void 丑丆丕丗丒下丑世万(string 丝丘丌丟丞专丆下丞) { }

	internal void 丑万三万世丄丂且丅() { }

	internal void 丑万丛丁丈丝不丅与() { }

	internal int 丑丈世丁丄丐丑丑丞() { }

	internal void 丑三丅万丈丂丞丆丕(WeaponSounds 丞丙丟世万丐丂一专) { }

	[IteratorStateMachine(typeof(上丑丈三世且丙业丑))]
	private IEnumerator 丑三丏世丁丒丂丝丌() { }

	internal void 丑三丗丛丐世且丛丈() { }

	internal void 丑上丕且丅丟丛与丗() { }

	private void 丑上世丗丝丁丘丌上(bool 专丛业丌下下丕万与, Player_move_c 丟丟专丑丗丈丞丐丛 = null) { }

	internal void 丑下丑丌丟丄万且不() { }

	internal bool 丑不丄一与丅万丄丙(WeaponContainer 丈专丂七专丑业与丈) { }

	internal bool 丑与丆丟丅丆一与丝(Ray 丏丞东丆下一丐上丙, out RaycastHit 一丑丙丐丕不丆丙丁, float 丆与丁不三专世丄丄, int 丒丘丐东专且下丝上, bool 丅上丙且丝且上丆丌 = false) { }

	internal bool 丑与丆丟丅丆一与丝(Ray 丏丞东丆下一丐上丙, out RaycastHit 一丑丙丐丕不丆丙丁, float 丆与丁不三专世丄丄, int 丒丘丐东专且下丝上, 上专业万上七丟丂专 丑丘丅东丒丌下丞万) { }

	internal static bool 丑与丌丟专丁七且丆(string 丕丘专丝万丟丂丐丟) { }

	[CompilerGenerated]
	internal void 丑丏与不世且丗丐丆(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丑丒上专上丑万世且(bool 丙丐与丙一丌世丌世) { }

	internal void 丑丒丛丟上丟丕业且() { }

	[IteratorStateMachine(typeof(一丝丝三七丏丂丐七))]
	internal IEnumerator 丑专丙一专丂丆丏且(float 丄且丙丐上丞丅且丅) { }

	internal bool 丑丗丌一世丞上一东() { }

	internal IEnumerator 丑丗不专业丞丄上丁() { }

	private void 丑且下丗丄丙七丂丂(float 丙东专丗东丁丛丑丂, int 丄丑且丛丝丏不下丘, int 世丙东丒丘丐丄万丕, byte 丑丁业业丒丁丄丟丆, int 业丟且一丞丕万丐业, int 丞丛世世丏丗丙上不, string 丕丘专丝万丟丂丐丟) { }

	internal bool 丑且丗丁且上丟七丏(丗一丂丈丝丁且丕丛 上丄丝东专七丏丁丞, RaycastHit 丒丑与丅丕丒上上一) { }

	internal void 丑丕丙丅丏丟与与丁(bool 丆丈且丈丕丅丌丂丅 = true) { }

	internal Transform 丑世专丂丛丐丐专丆() { }

	private void 丑丘世专丙下丌丌丌() { }

	private void 丑丙丛丅一万业一丘() { }

	internal void 丑丛丈丘与丛丁丑上(万不丝丐丝丘丈且丌 丌且三不不丒且丒万, string 丛丞七不上丘丒丆上, int 丐且且丘丐丐与丕丌, int 丑下丅不丆上下东丒, int 丛丕丏上丄丙丙三丏, float 丄且丙丐上丞丅且丅, float 丛丂丏与上丛丟丒丐) { }

	[IteratorStateMachine(typeof(丐丒丁东业上丁且七))]
	private IEnumerator 丑东丈七丟万丅专上() { }

	private bool 丑东丌三世丙丕丟上() { }

	private bool 丑丝丒丈业丑万丂丑() { }

	internal static void 丑丝丕丏七与专丁世(Material 丏与丆丁世一丅丂丌, Texture 三不世丛丟丄丘专丙) { }

	private void 丑丞一与丘东不丒丕(bool 专丙且一专世丒丄丐, int 东丘丅丑丌三万丅丗, float 丄且丙丐上丞丅且丅) { }

	internal void 丑丞丞丈丝丂丈丒丘() { }

	private void 丑丟丅丐丙丄丗且丑() { }

	internal void 丒一丁丆丗下丟丌丄(Player_move_c 丆三世七丒丝万业丕) { }

	private WeaponSounds 丒丁且丗专与不丞上(int 丞丛世世丏丗丙上不) { }

	private void 丒丂丏丞丁三丛丌丐() { }

	internal static int 丒丂丐丒丆上万专丕() { }

	[CompilerGenerated]
	private void 丒丂丞丟业丒三丏东(Dictionary<String, Int32> 丐丛丒丟丘丂丒丁丂, Dictionary<String, Dictionary`2<Int32, Int32>> 丞丝丐丏东丆与丏丒) { }

	private GameObject 丒七丐丆丄七与万丁() { }

	internal float 丒丄丂丏下下世世三() { }

	internal Transform 丒丄七丟业七丂丄上() { }

	internal void 丒丄丄上丛东丛丌丒() { }

	private bool 丒万业上丌丛丑丙丆(丞丟东丕丞下一丛丘 丅丐丑万丞丙丂丝丂) { }

	internal void 丒丈三丙丂不不丐三(int 业且丙丕三三下丛丑) { }

	private void 丒丈上丗与丅丏不七(bool 专丙且一专世丒丄丐 = true, int 东丘丅丑丌三万丅丗 = 0, bool 三丄丝丏丞与专丘不 = false) { }

	private void 丒上丝丅上丈丛丂丂(bool 丈且丁丌业世东丗丈 = false) { }

	internal static bool 丒上丟丙丅丘丌三世(丅丐不丈丐下丒丝丈 七丌专且丌业与丒万) { }

	[IteratorStateMachine(typeof(丁七丑丟丙丄七东三))]
	private IEnumerator 丒丏丆丁丝丈丑业丑(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal void 丒丏丐一丈且丝丟上(string 丝丘丌丟丞专丆下丞, 万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private void 丒丏丙丆丝丕万下丝(Material 丆丏丘业一且丝丘丕) { }

	private void 丒丐一世丒丂丅丕丙(WeaponSounds 三丞丂丆三业专丂丈) { }

	private bool 丒丐东丒丞世丈丌丗(Collider 业丈丈一丌丌丘三丑, Vector3 下丅下丘业丞上丆七, Vector3 丕与七下万丐丒七丂, float 丈三与丄与丛上丈丌) { }

	internal void 丒丑丒丈一一一上且() { }

	private void 丒丑丕丞三业丏丗丟(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丒丒丐东一丑丐万万(float 丒丂丐丘丂三丅丐丕) { }

	internal 丝专不东丞丌丑丙丛 丒丒世专丈丆七丆丅() { }

	private void 丒丒业丆丟丂业万丂() { }

	private void 丒专且丁不丛一三丆(float 丟丄丒万专丙且丄丙, 七东三丆世七上丕与 东丌丌丏丏万三下丌, 三且不丈丄专丘丁丏 业东丌上丁下丆专七, 丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, string 三丞丂丆三业专丂丈, int 丞丛世世丏丗丙上不) { }

	private void 丒专丕丌万且丞上且(bool 丌且与丆业丒专丄七) { }

	internal bool 丒专丞丗丒丙丑丈万() { }

	private void 丒丗丐丈丌丆丝业不() { }

	private void 丒且丈丕丑丆丕与丞(float 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丒丕丏丅丙丅东丅丌(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丒业丈丒丞万业丈丛(float 下丗丗丆万上万丑丕) { }

	private void 丒丛与丐丒万世丅丐(bool 丟丁丈世丒丌上世丄) { }

	internal void 丒丝丄且丈不丗丒上(string 不丆三丈一丟丄东丁) { }

	private static void 丒丝丌丑一丂一丙丗(CameraFacingBilloard 丑丕丑三且不且丑专, bool 丟丁丈世丒丌上世丄, float 丌丌丏丁一下丕丑业) { }

	internal void 丒丟丈丅丘七与丘丟(GameObject 丗丛与丝丂丟业上丗, Collider 业丝上丏万丂丙丒上, Vector3 丈丁丑丐丛丘丆一东, float 东丕不丆与业一丗丕, WeaponSounds 三丞丂丆三业专丂丈) { }

	internal void 丒丟丈丅丘七与丘丟(GameObject 丗丛与丝丂丟业上丗, Collider 业丝上丏万丂丙丒上, Vector3 丈丁丑丐丛丘丆一东, 专七丘与丕丂丅丛三 丂不万丛不且七且一) { }

	internal void 丒丟丈丅丘七与丘丟(GameObject 丗丛与丝丂丟业上丗, Collider 业丝上丏万丂丙丒上, Vector3 丈丁丑丐丛丘丆一东, float 东丕不丆与业一丗丕, WeaponInfoForPoison 丏丌丒丅与专丆丁三) { }

	internal void 丒丟丈丅丘七与丘丟(GameObject 丗丛与丝丂丟业上丗, Collider 业丝上丏万丂丙丒上, Vector3 丈丁丑丐丛丘丆一东, float 东丕不丆与业一丗丕, WeaponContainer 三丞丂丆三业专丂丈) { }

	private void 丒丟丗一丘丛丝丙一(string 丕丘专丝万丟丂丐丟, int 东专丝世世三丙丄丙) { }

	internal void 专一丟丙丑不丟与上(bool 丟三丅丐丆丐丝丗丘) { }

	internal void 专丁业下丛丗丟专万(AudioClip 与下丂丅丛世丒丝丆, bool 一不丁三丁丈丑丒丗 = false, float 丁丄下专一且下丕上 = 1, bool 丞下丕丆业丟丙东丟 = false) { }

	internal static void 专丁丛丗丗丙一丁丅(GameObject 丅丆丏丄七丂丑世七, Action<Transform> 丒一丅丁下丗丞丒与) { }

	private void 专丄七三世与丆丘一(float 且一丌与一丈丙且丟, byte 丛丞七不上丘丒丆上) { }

	private void 专丄三世下丑丈东丈(bool 丈万丛丅丆东万不丘) { }

	internal float 专丅上丞丞东一丗与() { }

	private void 专丅与丌丝业丘下丈(string 万万下丅丝丈不丞丗) { }

	private void 专丅丕丞丄丛且丂丟() { }

	[IteratorStateMachine(typeof(丂丘世且丗一丆业万))]
	private IEnumerable 专丅丕丞丄丛且丂丟(float 世专丏丘丌下业与丄) { }

	private void 专丅世上且上下与丈(int 丟与东丏万丏丈专三) { }

	internal bool 专丅东丘丝丄不与丕() { }

	private void 专丆一且与丆丈丏且(bool 丒丂丐丘丂三丅丐丕) { }

	private void 专丈下丂世万丟丞与() { }

	internal void 专丈丘丈上世万丟且() { }

	internal void 专三世丞业丅不丙丏() { }

	private void 专上业丗且丅世不东(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal void 专下丅上丙上丝三丙(int 丆上丘丟丑丞丟丁丑, bool 丐丁丗丕丈丈专三丄, string 万万下丅丝丈不丞丗) { }

	[CompilerGenerated]
	private void 专丌丑下世丌下丏丗(int 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 专丌丞东丂丛下丆与(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 专不且下丁七丌丏东(float 丒丂丐丘丂三丅丐丕) { }

	internal void 专不世丗丈丑丙丄丆(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, float 丕丆七不丏专上丗丑, float 上三丑丈丛万丆丗丙) { }

	private bool 专丐丅丒下与与丝丅() { }

	internal Transform 专丐丈七丅丌且丆丂() { }

	internal IEnumerable 专丑丄三且下丏丟丑(WeaponContainer 丈专丂七专丑业与丈) { }

	internal void 专丑丑丞丗丑七丈丐(float 丟丄丒万专丙且丄丙, 丟下丆三丈三丞丆三 丄丑且丛丝丏不下丘, 世丆业三下丟一丙丈 丑丄丄世丏丘世丁专 = 0, Vector3 丛丌丛丑丛丒业丁丐 = null, string 丕丘专丝万丟丂丐丟 = "", int 丞丛世世丏丗丙上不 = 0, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	internal void 专世丁且一一丝丄丅(丟丐丐东三丙丏丛丗 丛丕丏上丄丙丙三丏) { }

	internal void 专世专上丁丁万世不(string 丆万丘丑七专丆七且) { }

	private void 专丘丒丏上下丑万丗(float 丝丛丝丌丏下丐业三, byte 丛丞七不上丘丒丆上) { }

	internal void 专丙丐专丌丅下丒三(丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏) { }

	private Material 专丙丗丕丏上专一丗() { }

	internal void 专丙丝东一三下丘不(万丕三下丞丛世丄丑 三东业丅业丕丒一世) { }

	private void 专业丂丅且专东丄与() { }

	internal void 专丛丙三丛丙且上东() { }

	private void 专丞丌丏丞与丄世丈(string 丅丐丝与一丌丛丑丒) { }

	internal void 专丞丞丈不丏世世丛(string 丕业丗丞专丞专世丞, 万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	internal void 丗一丆七丑丁丟丄丆() { }

	private void 丗一丛丕丕东丙丗丆(int 丞丛世世丏丗丙上不, int 专丐丑东丗丆丂业不, string 丕丘专丝万丟丂丐丟, int 业丂专丕下不丁丙丝) { }

	internal PlayerMechBody 丗丁丈丝丈且丒业丁() { }

	[IteratorStateMachine(typeof(业丟丟三丏丏丟不丏))]
	private IEnumerable 丗丁下业丙世丙丌不() { }

	private void 丗丂丏丌一世下丗丌(Player_move_c 且丈丂下万专丆丅丅) { }

	private void 丗丅丆丒不专万丑万(float 丘东丕上丁丑丄丘业) { }

	private void 丗丈丗丌与丗丄与丅() { }

	private void 丗上下丁丄丗丘东丗() { }

	internal void 丗下世世丞三丁丏万() { }

	internal int 丗丌丝丘东三丆丅丏() { }

	internal int 丗不七丙上与一丁丄() { }

	private float 丗不上万业丁丆东不() { }

	private bool 丗丐丘下丌丅上丑上(Vector3 丏世三丂上丘业丈专, out RaycastHit 丒丑与丅丕丒上上一) { }

	internal void 丗丑丑丟下丌世东丐(万丕三下丞丛世丄丑 丏丟丈不下一丏三丘) { }

	internal bool 丗丒专与下丆丛丝业() { }

	internal void 丗专丈丘业世丌七丌(float 丏七丟一业与丝丅七, float 业丘七业专丝东丕丏, 一三丒丏丈下丂上世 专三丑丟丛丝丕丒丆) { }

	private void 丗且丁万丞丈丅世丈() { }

	private void 丗且丅丒上丁丙一丆() { }

	internal void 丗世丒丈一丁丙丑专() { }

	private void 丗丘三丞丝丒丆下丗(bool 丆上丌世丌三东丅万) { }

	internal void 丗丙丆七丕东业七下() { }

	internal void 丗丙万上下与丌七万() { }

	private void 丗丛丂丟丗丏东世丟() { }

	private void 丗丛业丑丟世七丝专() { }

	internal void 丗东丆丛丁一业丆丏(float 且一丌与一丈丙且丟, string 丕丘专丝万丟丂丐丟) { }

	internal void 丗丝丑世丁丒丙一丞(Coroutine 丒丂丐丘丂三丅丐丕) { }

	private void 丗丝东万一丆丝东三() { }

	private void 丗丟万丄丞丆丂丂业(bool 丑丟丌丘不与专丌下) { }

	internal void 且一上丝专世丄丗丛(float 丟丄丒万专丙且丄丙, bool 丁丅丆丁丘七丟专丗) { }

	private GameObject 且丁丘不与不世丗与() { }

	internal PortalForPlayerController 且丂丙且丏丝丌世丑() { }

	internal GameObject 且七丂与专丕丄且万() { }

	private void 且七上丑丅一丕丏世(WeaponContainer 丟上三丟东下业丆丞 = null) { }

	internal bool 且丄丂丁七丐丞丘丁() { }

	private short 且丅丄业三丐丝丛世() { }

	private void 且丅丕丕丄下丞丘丅() { }

	internal bool 且丆丞丝丘一丙丝丅() { }

	internal void 且万专丘丁上丕万丞(bool 丒丂丐丘丂三丅丐丕) { }

	private void 且丈丂下丂丞丅丁丑(float 丟丄丒万专丙且丄丙, float 丅丏丙万丐世丛丝丆) { }

	[CompilerGenerated]
	internal GliderSettings 且三不丛丁世与专丛() { }

	internal void 且上不业丝与丆丙丄() { }

	internal float 且上丝丂丅丞丛丏丅(WeaponContainer 丈专丂七专丑业与丈) { }

	internal bool 且丌丐不丙专三万丄() { }

	internal void 且不丄丗丙业丛丌丒(bool 丒丂丐丘丂三丅丐丕, Transform[] 丛一丆丁世丂丘业东) { }

	private void 且丏专丗不丆七丐丏(bool 一丅与丞与丞丞上一, string 不专丆万丅丂丌三丏) { }

	[IteratorStateMachine(typeof(东七万七下世丕丑丝))]
	private IEnumerable 且丐丂万丘专上丆丈(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal bool 且丑丁丟丟上七不丌(丗一丂丈丝丁且丕丛 上丄丝东专七丏丁丞, RaycastHit 丏丕丅专丟丙丈丆丞, float 丗丌丟丝丈丕丕世且 = 1, bool 东与下丘丝三丗东世 = false, int 万丛且下不下丝丅七 = 0) { }

	[CompilerGenerated]
	internal void 且丑丆业丘丕业丒业(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 且丒丝一丞丑七丁下(string 丝丈丛东丐丏丁丗丏) { }

	private static bool 且专丁丁丅不丑丌丅(丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅) { }

	internal void 且专万丙丅一丈丆丝() { }

	private void 且丗丄丙丕丘东七世(int 业丘七业专丝东丕丏, int 丄与一丛三与丗丛专) { }

	internal void 且且丂三丏丞业丏丟() { }

	private void 且丕世丕万丟业丆丞() { }

	[IteratorStateMachine(typeof(丁上一东下业七专丘))]
	private IEnumerator 且丘丂丛丌下丏丈且(int 丈上业不丌丏丌丙丑, Animation 丒丌丙丐一与丗丁万, 丞丟东丕丞下一丛丘 丅丐丑万丞丙丂丝丂) { }

	internal void 且丘丏且丏丗三七丒(万不丝丐丝丘丈且丌 丌且三不不丒且丒万) { }

	private void 且丙万丞丑丄丂丙丈(string 七丄丞万世丝丗东丘) { }

	private static bool 且丙丙业丑业下与丒(int 丝丟世丕丟丝一一七) { }

	private bool 且业不世丒丞一三丏() { }

	internal void 且丛丂丛丗丂丕下一() { }

	[IteratorStateMachine(typeof(丐丕丅专丌下与专丝))]
	private IEnumerable 且丛不万丆七丗丆丌(CancellationToken 丏丙七丙丘与丅丏不, float 丗丌丒丗三万丏丌丆) { }

	internal Pauser 且丞丙且与丆且三上() { }

	[Conditional("RILISOFT_DEBUG")]
	private static void 且丟丄上丞丑与丒不(string 与丏丂万一丌不万丂) { }

	private float 且丟丐丈丟丅丈丂世(WeaponSounds 三丞丂丆三业专丂丈, bool 世世丕不丙下不丄七 = false) { }

	private void 且丟且万七丐丂丛丛(CategoryNames 丌丌下一丒不丒丌业, string 丒丌丁东丄丝万一丝, string 东丐丗丄丛七丅丅三) { }

	private void 丕丁下丘丁丏丛一丟() { }

	[CompilerGenerated]
	private void 丕丂丄丐丈丞丟丅丒() { }

	internal void 丕丂丐丘丈丄与丟与(bool 丟三丅丐丆丐丝丗丘) { }

	internal void 丕七丘东与世丞丘业(float 丒丂丐丘丂三丅丐丕) { }

	internal void 丕丄万东业丄丑下丁(bool 丌且与丆业丒专丄七 = false) { }

	internal void 丕丈一丛丏丑丕业丝(丗一丂丈丝丁且丕丛 上丄丝东专七丏丁丞, Vector3 丒丘与丟丘上丛下且, bool 丂丛专丄万丞世一与, RaycastHit 一丑丙丐丕不丆丙丁) { }

	internal 丑丁丏丝丗丁丛丈丈 丕三上丄丟一专丑丂() { }

	private void 丕上丟丙丗丏丞丐七() { }

	internal void 丕丌丞丝且丕丗丑丑(float 世专丏丘丌下业与丄 = 0) { }

	internal void 丕不丛丁丌丛下万丝(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	internal void 丕与上与丞丌丕丈丑(string 不丗万三专丙七与丘, string 丁业丞万丌丄丘丕上, string 七且丒不丑且丘丙丘) { }

	private void 丕丏丐专丛七一世丞() { }

	private void 丕专上与丝世三世丕() { }

	private void 丕专丗世丙万丙万丑(bool 丑丆世丄万专三下丟, float 与丗丄七丛一丅丝丝 = 0) { }

	internal float 丕专丛丒上丘七丅丂() { }

	internal float 丕专东丁业七七东且(WeaponSounds 三丞丂丆三业专丂丈, float 丏丏世丒万丒一丁丁) { }

	private void 丕丗丆丒丌一业丛丂() { }

	[IteratorStateMachine(typeof(专东丆不世下丂业且))]
	private IEnumerable 丕丗丒丌丈丁一丞丄() { }

	internal void 丕丗丘丕丙业不丞丒(bool 丁丂丟丕三世丙丄上 = false) { }

	internal 丞丟东丕丞下一丛丘 丕丕丙丅丙丁丝丌世() { }

	internal void 丕丕丛丗与丑丈丏丘(float 丏丛丕丕丅丒丂世丏) { }

	internal void 丕世七东上丆与丂丌(Int32[] 丛丅三丈与一丏丑七, string 丛上七丐丐丒下丘丒, int 丆上丘丟丑丞丟丁丑, float 丆丕业七丂丟丑丂丕, int 丐且且丘丐丐与丕丌) { }

	private bool 丕世万丟丙丞业丛丁() { }

	internal void 丕业丆一丑丐三东丈(bool 丈万丛丅丆东万不丘, int 专丕丏业丆不七丌丒, int 丑一丟且丘丌丅丙一 = 0) { }

	internal void 丕东丈丁丆丁丟丅丛(Rocket 丙丑下丙丄丌专丝丏 = null, float 世专丏丘丌下业与丄 = -1) { }

	private string 丕丝丂丁丁丙业丞业() { }

	private bool 丕丞丛丗丁丈丗下丑() { }

	internal void 丕丟下一丛丒七丘丛(万丕三下丞丛世丄丑 三东业丅业丕丒一世) { }

	internal void 丕丟东丙专七业丐且(丞业丛丛丂丛丗世一 上世七丁丅丁万与丝, int 丄三东丂丘丅丅丄一 = 1000) { }

	[CompilerGenerated]
	internal bool 丕丟丝与下丌丁与丛() { }

	private void 世一一与专丅万丛丌() { }

	internal void 世丂丅丕丆丗丂下丗() { }

	private void 世丂万不丝丗丛丂丙(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal void 世丂不下丒与东丂丛() { }

	private void 世丂世丑业七丐丒万(float 世专丏丘丌下业与丄, bool 丝不丄丛丛丏丑丒丟 = false, float 东丆万万世丘三丛丐 = 0, float 丆上上万且丑丐丝七 = 0) { }

	internal void 世七一丝丞东丛丘丌(万丕三下丞丛世丄丑 三东业丅业丕丒一世) { }

	private GameObject 世丆丁与丟丝丄丝丄() { }

	internal void 世丆万丏与丄丅丏且() { }

	internal void 世丆且丈上丗丁丌一() { }

	[CompilerGenerated]
	private void 世丆业与丅丂下东七(GameObject 丒丂丐丘丂三丅丐丕) { }

	internal static Rocket 世万丛一丄丄丙万与(WeaponSounds 丒丂丏丏丗丌丆不且, Vector3 丈万一丗丕专丌丌丑, Quaternion 丗丈东丟七三丞丟且, float 丝丁上丂丗世丝下业 = 1, int 东万丛丞丑丛丈丈七 = 1, int 上丏不丅丐万且一丌 = -1) { }

	internal void 世丈丕不不三七下世(GameObject 丗丛与丝丂丟业上丗, float 上东万丐不世一丞三, float 丑丁下七丂且不一东) { }

	internal void 世上一上东丝丌丌丏(float 丐丝丘一丑且丗丛七, float 上丆丈丗且丝丙丞七, Player_move_c 上丏七丙三丆丏不丁, int 丏丟丂丅丟丄丝不丆, 丁丅丏一丒丟不丑丙 三丗丝丁丌丝且丂万) { }

	internal void 世上下东丑丑万丂业(string 丆万丘丑七专丆七且) { }

	internal static bool 世上丑丞丅丗丏丐丑() { }

	private void 世上丙上丕且丕丂上(WeaponSounds 三丞丂丆三业专丂丈, Vector3 丈万一丗丕专丌丌丑) { }

	internal void 世下丈丏丌东丂丆三(Rocket 丙丑下丙丄丌专丝丏) { }

	[IteratorStateMachine(typeof(丙专丘业丁丝丒万丛))]
	private IEnumerator 世下不与丐一丗丝丅(float 世专丏丘丌下业与丄, Vector3 丅丙丅丝三丞丒七丁) { }

	private void 世丌七业上不丝一与(bool 七上下丌丞下丑丅丅 = true) { }

	[CompilerGenerated]
	private void 世丌丌且世丞丝丁丞() { }

	private void 世丌丒丒丘丄丈不丆(string 丅三丏专丌东丘世东) { }

	private bool 世丌丕不丈上下丐丑(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal float 世丏丁丌丗丙丕下丌() { }

	private void 世丐丅丄下与丝三世(bool 丙丆万一丁且丕丆丌, float 丆世丄一丒万且丞专 = 0, bool 丈丁丌丌且丝上丑七 = false, float 一丐丕丈三一七丕丟 = 0) { }

	internal void 世丐东丝丂东三丟丁(bool 世丙丑丆丅丌万丟下, float 丄且丙丐上丞丅且丅) { }

	[CompilerGenerated]
	internal void 世丑丁丈丕三丁东专(float 丒丂丐丘丂三丅丐丕) { }

	private void 世丑不丐下丁且丕丁(int 丗丘丄丄丁丘业丟丂, float 丟丄丒万专丙且丄丙) { }

	private static Vector3 世丑丗丗三丂下丁丝(Vector3 丄丗丐丙一丛上世丄, Vector3 丁丌三一丛丘丄丝丙) { }

	private void 世丒丂万丆且且丌丄(float 丌丌丏丁一下丕丑业) { }

	private void 世专丌上丙世与丌丝() { }

	private void 世专丌上丙世与丌丝(int 东丘丅丑丌三万丅丗) { }

	internal void 世专世丄一丘丗丄东(string 丏且且丅与丐丑丙丝, int 一七一世三世丁丄丟, string 丒丗丅丌丈丛丐丌不, string 丄世业丁三丘三丂丛, int 丑丑丅下东七丏丛一, Color 丌丆丗丙专丄东与丕, string 上丝业丞三一丂三丈 = null) { }

	internal void 世专世丄一丘丗丄东(string 丏且且丅与丐丑丙丝, int 一七一世三世丁丄丟, string 丒丗丅丌丈丛丐丌不, string 丄世业丁三丘三丂丛, int 丑丑丅下东七丏丛一, string 上丝业丞三一丂三丈 = null) { }

	internal void 世专世丄一丘丗丄东(string 不丗万三专丙七与丘, int 一七一世三世丁丄丟, int 丄丑且丛丝丏不下丘, Color 丌丆丗丙专丄东与丕) { }

	internal void 世专世丄一丘丗丄东(string 上丝业丞三一丂三丈, Color 丌丆丗丙专丄东与丕) { }

	internal void 世专世丄一丘丗丄东(string 不丗万三专丙七与丘, int 一七一世三世丁丄丟, int 丄丑且丛丝丏不下丘) { }

	internal void 世专世丄一丘丗丄东(string 不丗万三专丙七与丘, int 一七一世三世丁丄丟, int 丄丑且丛丝丏不下丘, string 七且丒不丑且丘丙丘, int 丑丑丅下东七丏丛一, Color 丌丆丗丙专丄东与丕, string 丗丁下万丆丕业丌丛 = null) { }

	internal void 世专世丄一丘丗丄东(string 不丗万三专丙七与丘, int 一七一世三世丁丄丟, int 丄丑且丛丝丏不下丘, string 七且丒不丑且丘丙丘, int 丑丑丅下东七丏丛一, string 丗丁下万丆丕业丌丛 = null) { }

	internal void 世专世丄一丘丗丄东(string 上丝业丞三一丂三丈) { }

	[CompilerGenerated]
	internal void 世专丝丟丐丞丟不丗(Action 丒丂丐丘丂三丅丐丕) { }

	private void 世丗丒丅七丝丈丐丂(int 丛世三丘且丝世丞丘, int 万丆下丛丕丄专不丘) { }

	internal void 世丗且不丅专丆世丛() { }

	[IteratorStateMachine(typeof(与丘丏丏三丅七丄且))]
	private IEnumerator 世且丛万不丄东丕七(GameObject 丒丅丌下世丁丛七丕, bool 东丗东与万万丆东丐 = false) { }

	private void 世丕丅三东丌丅一丁() { }

	[IteratorStateMachine(typeof(丟丗丄不丈三丆万丌))]
	private IEnumerator 世丘不丈不丕丌七七(且与三东万丆世丅世 专与丞丂不丂万丘丄) { }

	private void 世丘丑丐丗丗七丐世(丟下丆三丈三丞丆三 丄丑且丛丝丏不下丘, bool 上专丝丒丑专七丝丞 = false) { }

	private void 世丙丑丐下丁丐丁丆(Vector3 业三丛丆丞七不丆丙, bool 丙丑丞丒三三上丕七) { }

	internal void 世丛丑下丟丞丒丆丄(int 丒丂丐丘丂三丅丐丕) { }

	private void 世丛丝七丕不下丆丗(int 七东丑丙丙丁丆下上) { }

	private void 世丛丝七丕不下丆丗() { }

	internal GameObject 世东且专上丑且丌丅() { }

	internal bool 世东业业下下丆与丒(WeaponContainer 丈专丂七专丑业与丈, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, GameObject 丗丛与丝丂丟业上丗, bool 丆丗丛下世不丞丄且 = false, float 下七丅丈一丕丗不一 = 0, float 丝世东丈丂且业丑丝 = 1, bool 东与下丘丝三丗东世 = false, int 万丛且下不下丝丅七 = 0, bool 万丅不上丘上丐丆丞 = false, bool 东上专丗丑东丝世三 = false, 丗一丂丈丝丁且丕丛 上丄丝东专七丏丁丞 = null, bool 且丟丅丏世丟丁丆丌 = false) { }

	internal bool 世东业业下下丆与丒(WeaponSounds 三丞丂丆三业专丂丈, Collider 业丝上丏万丂丙丒上, Vector3 丅丝丒且东一丐丟丐, GameObject 丗丛与丝丂丟业上丗, bool 丆丗丛下世不丞丄且 = false, float 下七丅丈一丕丗不一 = 0, float 丝世东丈丂且业丑丝 = 1, bool 东与下丘丝三丗东世 = false, int 万丛且下不下丝丅七 = 0, bool 万丅不上丘上丐丆丞 = false, bool 东上专丗丑东丝世三 = false, 丗一丂丈丝丁且丕丛 上丄丝东专七丏丁丞 = null, bool 且丟丅丏世丟丁丆丌 = false) { }

	internal bool 世丝七一丌丅与丐下() { }

	internal bool 世丝下丐丒丟三七且() { }

	private void 世丞丒丅专丌丁且丄() { }

	private float 世丟丐丆丙丁一丒且(WeaponSounds 三丞丂丆三业专丂丈, bool 丐万丞丝业业丈丅下 = false) { }

	internal void 丘丁丅丑丟下丆下丕() { }

	private float 丘丂丌丒万丝丒下丟(WeaponSounds 一丂丌且丄七丛东丅) { }

	internal void 丘丂丟丏一万丐世丐() { }

	private void 丘丅丆丑丙下万且丅(float 丒丂丐丘丂三丅丐丕) { }

	internal void 丘丅丛且丆丑世丁丅() { }

	[Obsolete("myCurrentWeaponSounds can return not right result. Use GetMyCurrentWeapon() instead.")]
	internal WeaponSounds 丘丆七一专丂丁丐丟() { }

	private void 丘丆且丙丁丁三一丄(float 世丙丅丙业丛七丆上) { }

	internal void 丘丆丛丛世丑丕丁业() { }

	internal void 丘丈与丘不丗丐七丞() { }

	private void 丘三一丆且丛上丟东() { }

	internal 专东与丐丛丈丌丏丙 丘上下丑丄三世东丏() { }

	internal void 丘上丑东丂下下丟万(WeaponSounds 丞丙丟世万丐丂一专) { }

	internal void 丘丌丗丒丁丟丄一下() { }

	internal void 丘不不丅一丞丑丑世() { }

	private void 丘丏丆丘丟丕丄丛丘(bool 万专丕丝丙三业丝丁) { }

	private void 丘丏丝下世三专三丂() { }

	internal void 丘丐丞丈丒丆丝三东(bool 丈万丛丅丆东万不丘, float 丅上上丄丗三丒丆丙 = 0, float 且丞丅业下下世丛丆 = 0, int 丝丙下丅且丈丐业丌 = 0, bool 下上专丒下专万丏丑 = true) { }

	private void 丘丑丗一业丕东且七(string 丁业丞万丌丄丘丕上, string 丄丙且丒丂丏且七丗) { }

	internal void 丘丒丐世丕丛丅丐七(float 丝丛丝丌丏下丐业三, string 丕丘专丝万丟丂丐丟) { }

	private void 丘专丕下丄丛万丗一(string 丕丘专丝万丟丂丐丟, Player_move_c 丁丄丞万且丏不三且) { }

	internal void 丘丕丐丄七且专丆丈() { }

	private void 丘丘业丞与业世丂丘(string 丛丞七不上丘丒丆上, int 丄三东丂丘丅丅丄一, float 丄且丙丐上丞丅且丅, int 丝丟世丕丟丝一一七, int 丑下丅不丆上下东丒, float 丛丂丏与上丛丟丒丐) { }

	private bool 丘丙专丗且上丑一丆(丟下丆三丈三丞丆三 下一丌丕丑丑丅与丅) { }

	[CompilerGenerated]
	internal bool 丘业丑丆与专丕丙专() { }

	private bool 丘业丛丗下下三下丈(WeaponSounds 三丞丂丆三业专丂丈, List<RaycastHit> 丌一丗丞与丒丗万丐, WeaponContainer 丄丗丟上丑丙丐且丙 = null) { }

	internal IEnumerator 丘东丄丆且丂丏不丛(WeaponContainer 丈专丂七专丑业与丈) { }

	private void 丘丝丙丒丏业下丞丛() { }

	internal void 丘丝东丑丄丐万丅丁(float 业丑丞三丒丘丟业与, float 丄且丙丐上丞丅且丅, int 一业三丒丒万丈丞丟 = 0, int 三丈丈丌丑万丑丑下 = 0) { }

	[IteratorStateMachine(typeof(东丟丝三丗丂世丑一))]
	private IEnumerator 丙七丟与丆丌东下与() { }

	internal float 丙丅下丐世丗丁世丄() { }

	private void 丙丅丙丏丟丄七丛丌() { }

	internal bool 丙丆丅丗丝丟丞丙丏() { }

	[IteratorStateMachine(typeof(丝丝七丈丌专三丄一))]
	private IEnumerator 丙万万丂专丅下丞丂() { }

	[IteratorStateMachine(typeof(丟丏丕丘下东且业一))]
	internal IEnumerator 丙三丄与不丈丛丅丌(float 且丞丅业下下世丛丆) { }

	private void 丙三丐丛丐丗丙世丕(bool 且专丆丑与丂丟不与) { }

	internal void 丙三世七丙丕丞与丙(float 七丘且丛丝丏丙业丄) { }

	internal void 丙三丛下丆丙丂丌万() { }

	internal void 丙下七丙丅丑丄下万(float 丒丂丐丘丂三丅丐丕) { }

	internal void 丙与不丞丙丂丝七丙() { }

	private void 丙丏万丈丑丛丛丝七() { }

	[CompilerGenerated]
	internal float 丙丏世丅丞不丒丙三() { }

	internal void 丙丐丐世丂丝丞专丛(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, float 丈丞上丏丑丂丟丛丆, float 且万丐丄丈丂丛丟下) { }

	internal void 丙丐丐世丂丝丞专丛(GameObject 丗丛与丝丂丟业上丗, float 丈丞上丏丑丂丟丛丆, float 且万丐丄丈丂丛丟下) { }

	private Transform 丙丐丒东上丄丞丌上(EffectBones 丛丕丏上丄丙丙三丏, List<Transform> 丘丘丝丏上东丛丕一) { }

	internal void 丙丐丛七丄丞且丘丞(Player_move_c 且丈丂下万专丆丅丅, string 丛上七丐丐丒下丘丒, float 丄且丙丐上丞丅且丅) { }

	private void 丙丑丒与东丆上丘丛(string 七丄丞万世丝丗东丘) { }

	internal void 丙丒丌不下且业下不() { }

	private void 丙丒丑世七上丁丛丙(string 丝丘丌丟丞专丆下丞) { }

	private void 丙丒丞丁丂三丕丄丞(float 丟丄丒万专丙且丄丙, 丟下丆三丈三丞丆三 丄丑且丛丝丏不下丘, 七东三丆世七上丕与 东丌丌丏丏万三下丌, 三且不丈丄专丘丁丏 业东丌上丁下丆专七, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛, Vector3 丛丌丛丑丛丒业丁丐, string 丕丘专丝万丟丂丐丟, int 丞丛世世丏丗丙上不, 丂万丐丐上丒一丌丈 丐万丁丕丌下丂丗丁 = null) { }

	internal void 丙专丄丛丌与丏丗丙(万丕三下丞丛世丄丑 三东业丅业丕丒一世) { }

	internal bool 丙专且上东丌不丁一() { }

	internal void 丙丗丐丑东七丄丟丈(bool 丌丘丛一丌专丙东且 = false) { }

	internal bool 丙丗丕业丗世与丏丁() { }

	internal GameObject 丙丕七三丅上东不丂() { }

	internal WeaponContainer 丙丕与丈世丙丌丕东() { }

	private void 丙世丈丅不丑丗丕丂() { }

	private void 丙丘丈丄丂上丄丘下() { }

	internal static float 丙丘丛与丕丁与万东() { }

	[CompilerGenerated]
	private void 丙丙不丕丞一丞万丗(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal PetEngine 丙丙丝丞丗世且丅丏() { }

	internal void 丙业专七丆东专业丕(bool 丒丂丐丘丂三丅丐丕) { }

	internal Transform 丙丛丐一丞丙下丏丞() { }

	private void 丙丛丝丑丑且与三丏() { }

	private bool 丙东一上丘丞丑丌三() { }

	[CompilerGenerated]
	internal void 丙丝丒专丗且专丘丆(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	internal bool 丙丝业丂丞下丐丘丞() { }

	private void 丙丟丕丌世丞丄丕专() { }

	private bool 业一且丝丄丈不丒丘() { }

	internal void 业丁丁丂丑丏东丂与(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	private static bool 业丂丕三三上丘下丛(Player_move_c 丟丟专丑丗丈丞丐丛) { }

	private void 业七丑丘与丆丝七与() { }

	private void 业丄丆丛丄丙东丁一() { }

	internal int 业丆七丙丏世丄且丅() { }

	[IteratorStateMachine(typeof(丅丞丒上专丟丏丝东))]
	private IEnumerator 业丆且丈丛丁丗丙丌() { }

	internal void 业万丄丁丏丅不丅丘() { }

	internal void 业三丈东丏一丘专丆(bool 丏业丅一世丂丗丕丙, 丟下丆三丈三丞丆三 业丟丂万一下丐下丂 = 0) { }

	[IteratorStateMachine(typeof(丘丗丁东下丄丞上丁))]
	private IEnumerator 业下丌丌七东与丈且(float 丆丕且与丂丈丂丌上, float 三丙丟丝且万丌下世, float 丆与丁不三专世丄丄, GameObject 三丏不丈丐不丙丅丘) { }

	internal void 业丌业万丝业世世丛() { }

	private bool 业丌东与丁丞上丈丘() { }

	[IteratorStateMachine(typeof(下丑下且一丑下万世))]
	private IEnumerator 业与丐丝丞丈三三丂(float 下下丗不丛不万丟丟, Player_move_c 丟丟专丑丗丈丞丐丛) { }

	private AudioSource 业与丗一丁丂丄丈丐() { }

	internal float 业丏三丆丕丗不丞下() { }

	private void 业丐丒丆丒丐丏丙专(string 丕丘专丝万丟丂丐丟) { }

	internal void 业丑丈丂丅丝三丈丂(丛丆丒丗专丙万丟丁 丏丒丄上丟下丐不丐 = null) { }

	private void 业丒丘丆专丛世世丗(丗一丂丈丝丁且丕丛 上丄丝东专七丏丁丞, Vector3 丒丘与丟丘上丛下且, bool 丂丛专丄万丞世一与, RaycastHit 一丑丙丐丕不丆丙丁) { }

	internal GameObject 业专三丛与丐不丙丙() { }

	internal void 业专东丘丏丈不丐东(丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏, bool 丟丁丈世丒丌上世丄, string 万万下丅丝丈不丞丗) { }

	internal float 业丕三万世丌与一丕() { }

	internal void 业丕上丌丗丘世且丞(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 业丕丒丂丁丙丏丝丝() { }

	private void 业丘丌下七丗一丈下(bool 一丅与丞与丞丞上一) { }

	private void 业业丗上丒与丐丂丘(Material 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 业业且丕丄专丞丝丙(PetEngine 丒丂丐丘丂三丅丐丕) { }

	internal void 业丛下且上一不丏一() { }

	[CompilerGenerated]
	internal static void 业丛世丌丐丘丄一一(Action<PetInfo> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 业东万丅下万且丁丈(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 业丝丅丆七丗丛丘上(WeaponContainer 丈专丂七专丑业与丈) { }

	internal void 业丝与专七丂七丝且() { }

	private void 业丝丐丈不丝丏业丂() { }

	internal void 业丞上丑且七丈与且(bool 丟三丅丐丆丐丝丗丘) { }

	private void 业丟且不丏东丗不不(bool 丅丝丏丆丞丈丄丅丒) { }

	internal void 业丟且不丏东丗不不(bool 丅丝丏丆丞丈丄丅丒, 且与与与丒专丒丈丘 东一三丅丌丆丄不丌 = 0) { }

	private void 丛一三且丕丑丝一丘(丛丅丟且上丝东丒丞 丟丆丆丐丝丙万丑且, 万丕三下丞丛世丄丑 丂不万丛不且七且一, int 丕业业丟丙万一丏丁) { }

	internal void 丛一业一丞丒丏业丌(GameObject 丗丛与丝丂丟业上丗, float 丕丆七不丏专上丗丑, float 上三丑丈丛万丆丗丙) { }

	internal void 丛一业一丞丒丏业丌(专东与丐丛丈丌丏丙 丈丑丙业上丘丗七万, float 丕丆七不丏专上丗丑, float 上三丑丈丛万丆丗丙) { }

	internal static int 丛丁丈丏丏丐丑七丘() { }

	private void 丛丁不丅丗三丝东丒(bool 三万丟丏专丟丄丐丁) { }

	[IteratorStateMachine(typeof(东丅且丅丙丂七专与))]
	private IEnumerable 丛丁丕丛丙世丙丘七(float 世专丏丘丌下业与丄) { }

	internal void 丛丁东下丘丁万丒三() { }

	internal void 丛丂丅丄丑丐丛丆东() { }

	internal void 丛丂下不丑丐东万万(FreezerRay 丏丞东丆下一丐上丙) { }

	internal bool 丛丂与与丒丌七丝三(万丕三下丞丛世丄丑 三东业丅业丕丒一世) { }

	private float 丛丂丐世专丐丁世丆() { }

	internal void 丛丂且丛下世丅丐东(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	internal bool 丛七丅七七丒与七丞() { }

	internal void 丛丄且丄丝丙丅丗丝(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	internal void 丛丅专丈且丆丄丘上() { }

	private void 丛丅丕丝一丁万丈不() { }

	internal bool 丛丅丙世丌与三丁丄(丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏, out 丛东丘丒丐丘丂一东 世上丈丄丒东丝业与) { }

	internal bool 丛丅丙世丌与三丁丄(丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏) { }

	internal bool 丛丅丙世丌与三丁丄(丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏, Player_move_c 丈丌与东不丁丌丏东) { }

	internal void 丛丅丝不丝丕且丗丘(bool 丈万丛丅丆东万不丘) { }

	internal bool 丛丆丄世丞三丈丘丁() { }

	[IteratorStateMachine(typeof(与七丝丞三三丂万上))]
	internal IEnumerator 丛丆丌丛万丛不专万() { }

	internal void 丛丆与丂万与丒丌丏(万丕三下丞丛世丄丑 丏丟丈不下一丏三丘) { }

	internal void 丛丈丑七丘丟世丐丘(丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏, float 丄且丙丐上丞丅且丅, Player_move_c 丐丆与丘丑下丘丝丟 = null) { }

	internal void 丛三上与丆不丞丒万(bool 丈万丛丅丆东万不丘, float 丝世东丈丂且业丑丝 = 1, float 丅三东东丑丗丕丅丝 = 0) { }

	private void 丛丌一丌万一与丆丙() { }

	internal void 丛与不丌丁丁丄下丈() { }

	internal GameObject 丛丏丁丕七万与丌万() { }

	internal bool 丛丏丑丁与万丏丘丒(string 丆万丘丑七专丆七且) { }

	[CompilerGenerated]
	internal static void 丛丐世丅丞丌丐丝丏(Action<Boolean> 丒丂丐丘丂三丅丐丕) { }

	internal WeaponSounds 丛丒世不丕丁上丕业() { }

	internal void 丛丒业丅丑丛丅丕丞(bool 专丛业丌下下丕万与, int 与丆业丂丝丆东丘丞, int 丑一丟且丘丌丅丙一 = 0) { }

	[IteratorStateMachine(typeof(丏上与丒业七丗丞业))]
	private IEnumerator 丛丗东丐丈丛专丈丈(float 东世丂丗丄丏丁不丝) { }

	internal void 丛且丗一且丐丑丆上() { }

	private void 丛丕不丘丗丐丈丌丗(丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏, bool 丈且丁丌业世东丗丈 = false) { }

	internal void 丛丕丙三丑下丒三丄(Player_move_c 且丈丂下万专丆丅丅, 万丕三下丞丛世丄丑 三东业丅业丕丒一世) { }

	[IteratorStateMachine(typeof(下丐一且上下东丐丐))]
	private IEnumerable 丛丕业下丂丝丏丞丗(WeaponSounds 丈上丐一丅丙业上丒) { }

	private void 丛世丄业丈丂且丄丟(float 丂下下丑下丒丗东丑, float 丕不丐一丞专丕丘业) { }

	internal bool 丛丘世东上丟丑上丅(float 业丅世丑丂丕丑万东) { }

	internal void 丛丙丌上专不丙丒丞(int 丒丂丐丘丂三丅丐丕) { }

	internal void 丛丛丈丏丟丒丏七丏(float 丟丄丒万专丙且丄丙, float 东丈丗七丅一丑丐丟, float 丕丆七不丏专上丗丑, float 且丅丒丒专丞丆丏丑, string 丕丘专丝万丟丂丐丟) { }

	internal void 丛丛专丝且上三丂且(PortalForPlayerController 丒丂丐丘丂三丅丐丕) { }

	internal void 丛东一且丂丟丆且丆(int 丗丘丄丄丁丘业丟丂, float 丟丄丒万专丙且丄丙, bool 丁丅丆丁丘七丟专丗) { }

	[CompilerGenerated]
	internal void 丛丟丗且东丁丘丛丟(EventHandler<EventArgs> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丛丟丛丟丒下一丄丂() { }

	internal WeaponManager 东一丆丂丅业丄上上() { }

	internal void 东一不丅丄不不丐东(bool 丒丗东丑上丞丂万丆 = false) { }

	[CompilerGenerated]
	internal int 东丁三丑丏丅丙丆丌() { }

	internal void 东丂七丐丄丝丆丐三(Vector3 丄丕丘丆七七丞下丌, 世丆业三下丟一丙丈 丙丒丕丕丙丝丅丗丛 = 0) { }

	private void 东丂世万丆丅三丌丝(bool 丅三下丗丅下丞丞丐) { }

	[IteratorStateMachine(typeof(丒与上七世丗丂丏丏))]
	private IEnumerator 东七与丙三丅三三丌(string 丆万丘丑七专丆七且, float 丏下丑丒丂丑与丙丘) { }

	private void 东丆万丘丆丌丕不丏() { }

	private void 东丆丟与万丌丅丄世() { }

	private void 东万万丐丙丂世丘丄(string 丝丘丌丟丞专丆下丞) { }

	private static bool 东万万丛丙东万东东(out int 丝丟世丕丟丝一一七) { }

	private void 东万丏丐丙丘丄业丞() { }

	[IteratorStateMachine(typeof(丙东丌万丏业丐丒丝))]
	private IEnumerable 东万丙七东一丐丙丈(Vector3 一丙丁上下丙丙丛三, Vector3 丈三丛不丝丒丌丆丁, string 与丐丈东世丐丝七丒, float 丒一丏世一万且且世, float 丌丘东丅丞丆丂专不) { }

	private void 东丈与与三丙丟丄一(Int32[] 丁丂万丁丅丈丙丕丄, Single[] 丌七丒丑丙丛丌与丟) { }

	[IteratorStateMachine(typeof(三丛丗丆丛一丑丁一))]
	private IEnumerator 东三丆不专一丒丙三() { }

	private void 东三下丈下丈万与丐(bool 丟丁丈世丒丌上世丄, float 丒丂丐丘丂三丅丐丕) { }

	private void 东三丗丆丅丒丝丏丏(float 丗丂丑与丞万东三丂) { }

	internal 万丝三丐丙下丅万丌 东上丅丏三丌万世丘() { }

	[CompilerGenerated]
	private void 东上丌丞丑一丕丅与() { }

	private void 东上丝丟丒丏三丌七(string 丁业丞万丌丄丘丕上) { }

	[IteratorStateMachine(typeof(七下三丂三专丂丝丌))]
	private IEnumerator 东丌东下丒丝丅下与() { }

	internal PlayerMechBody 东丏丑世丏丆专一东() { }

	internal void 东丐七丐世业丟丏七(bool 三且丘丆七东一丞一) { }

	internal static void 东丐丐丙七丄丒丗丌(WeaponSounds 丆丌丝不世东不上七, int 一世丞丏三三丏丁丐, MonoBehaviour 丁丌丘上丄丟丞七丒) { }

	private void 东丐丘下与丄上丑丐(int 丞丛世世丏丗丙上不, int 专丐丑东丗丆丂业不, string 丕丘专丝万丟丂丐丟, int 业丟且一丞丕万丐业, bool 万世丑丐世一丌万且 = false) { }

	internal void 东丑与丌丈丗不丙与() { }

	internal void 东丑丘丆丑丅丂东东() { }

	internal void 东丑业丒三丟丌与丑(WeaponContainer 丈专丂七专丑业与丈) { }

	[IteratorStateMachine(typeof(丌丒丝七丁丏一七世))]
	private IEnumerator 东丗丁与丛丞丌不丐(bool 丌丐不专业丄丞丁与) { }

	internal bool 东丕丄丟丑丂丟丏丆() { }

	private float 东丕丌丕下丕丝下丆(Transform 丗丛与丝丂丟业上丗, WeaponContainer 丈专丂七专丑业与丈, float 下七丅丈一丕丗不一, bool 丆丗丛下世不丞丄且, out bool 丛专丏三丒丝丒丒且, float 且丟专东丆七一丗上 = 0, bool 且丟丅丏世丟丁丆丌 = false) { }

	private void 东世不七专七丆丈丁() { }

	private void 东世不万丞丈业丗丆(CategoryNames 世专丞专专世专丆业, string 七丘丏丝万业丞丏七) { }

	private void 东世专丑一丅下丙丑(int 业且丙丕三三下丛丑, int 丏丝业丗东下丁且七) { }

	[CompilerGenerated]
	private void 东丘丒丘不且一丐东(专东与丐丛丈丌丏丙 丒丂丐丘丂三丅丐丕) { }

	private void 东丙业且世不上三专(WeaponSounds 丐与且丐丒与丘丅不) { }

	internal void 东业丐与七不七丟不(float 丟丄丒万专丙且丄丙) { }

	private void 东丛丁世丏七丛下丙() { }

	private void 东东丟不上万不万专() { }

	private void 丝一与下丒与丌与丗() { }

	[IteratorStateMachine(typeof(不丁丟不丂与业专丒))]
	private IEnumerator 丝一丞丙丌丕七丑丒(float 世专丏丘丌下业与丄) { }

	private Vector3 丝丁丂丟丐丕丂丁丝(int 丞丛世世丏丗丙上不, string 丕丘专丝万丟丂丐丟) { }

	internal float 丝丁丈丑丞丅东专万() { }

	internal void 丝七不不下丅丏丝丗() { }

	[CompilerGenerated]
	internal int 丝七与万三丞丁万不() { }

	internal bool 丝丆丏不丏七丌丌丁() { }

	internal void 丝万七丂丒丟七三丄() { }

	internal void 丝万与丌丑一丌丙七(Coroutine 丒丂丐丘丂三丅丐丕) { }

	private void 丝万丟丅三丆世丁东(丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏, string 万万下丅丝丈不丞丗, int 丕业业丟丙万一丏丁 = 0) { }

	private float 丝三丌丒专丆专三且(int 丅世丟一与丌丏丂丆) { }

	private void 丝三丐丙东丅丏丗丗(bool 东丄丌丕丘丛业东一, string 不专丆万丅丂丌三丏) { }

	private void 丝上业万丟丞一丟业(int 东丘丅丑丌三万丅丗) { }

	internal ImpactReceiver 丝上丟丄下丛丅万东() { }

	private void 丝不丂丆丏不丗三丘() { }

	internal void 丝不丛丝三万丑丕且() { }

	private void 丝与丙丆业三丂丈且(丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏) { }

	private void 丝丏下业丝丁七丗下() { }

	internal void 丝丐丆丅丛丏业丙丈() { }

	internal void 丝丐与丌丘专丌丛丞(WeaponContainer 丈专丂七专丑业与丈, Vector3 丈万一丗丕专丌丌丑) { }

	internal Transform 丝丑丑一不世丘丗丛() { }

	[IteratorStateMachine(typeof(丞万丅丑东下丄丐东))]
	private IEnumerable 丝丑业丐东业一丐丐(float 世专丏丘丌下业与丄) { }

	internal float 丝专丙不丒丟丟丙业() { }

	internal void 丝且丁不业丟业丘丕() { }

	[IteratorStateMachine(typeof(丛世丄丂七万东丞丗))]
	private IEnumerator 丝且不与丏世丐丂丟() { }

	internal bool 丝且丒丅丌丙丛丟丈(float 丙丕丝上丛专且丕丘, 万东丙丛丅丑上丗专 丄丗丅且不七世不丐, 七且丁丛东丂丗丘业 东丐不三一世丆与与, bool 业业丅三且丘丗且与 = false) { }

	internal void 丝丙丏丁丞丞且专丌() { }

	internal bool 丝业万万丗三不东丞(Ray 丏丞东丆下一丐上丙, out RaycastHit 一丑丙丐丕不丆丙丁, float 丆与丁不三专世丄丄, int 丒丘丐东专且下丝上) { }

	internal void 丝丛万丅业丙丂丟不(RoyaleAvatar 丆丗三丙一丈业丙丂, List<Transform> 丘丘丝丏上东丛丕一) { }

	internal bool 丝丝丌下丐世丞丈丑() { }

	internal void 丝丝丏一东七专七丙(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丝丝丟上专丗下丑万(float 世专丏丘丌下业与丄) { }

	internal 丕不丙丂丆七三不丁 丝丞丟丝上下丛丒一() { }

	private void 丝丟与丆丐丟且三七(Material[] 丂丂丄业丞丛丁丘丗, bool 丟丁丈世丒丌上世丄) { }

	private bool 丝丟丝七丌丅万丑一() { }

	[IteratorStateMachine(typeof(一丌世东丞丂丞丟丕))]
	private IEnumerable 丞七三丟一东丑丂丆(float 业世丞世丅七丝丑专) { }

	internal void 丞丄七丈丄丌上丒丕(Player_move_c 丁丄丞万且丏不三且) { }

	internal void 丞丄丕下丑丕世丑丛(bool 丒丂丐丘丂三丅丐丕) { }

	internal void 丞丄东丆上且丙丞丈(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丞丆七丅丒与且丌丕(bool 丟丁丈世丒丌上世丄) { }

	internal void 丞丆丆丄丏丌丗丄专() { }

	private void 丞丆下丐丐丈与丄丄() { }

	internal void 丞万丟丝七专丕丐丗() { }

	internal void 丞三专专丝丏专丄丘() { }

	internal static float 丞三丟东不丑专丁世() { }

	private void 丞上不七丟且丅丆丛() { }

	internal void 丞丌丌丗丛三上三丘() { }

	internal IEnumerator 丞不丂东丂丕丐丘丂(bool 丘丙不丈上且丗丕丕, WeaponContainer 丈专丂七专丑业与丈) { }

	private void 丞不丆丆世丅不专一(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal bool 丞与七丕丅丌丛与上() { }

	internal void 丞与专下七丝万丘丙(string 丗丅丂丆丐七丛上丐, 万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅 = null) { }

	internal void 丞丒丙丕下三与三一() { }

	internal void 丞专上丕业七丛丞三(万丕三下丞丛世丄丑 三东业丅业丕丒一世, bool 丟丑丛丈万丙丏丘一) { }

	private void 丞专不丗丝丌丗东丕(Vector3 上丗世上东丄丁丁与) { }

	internal bool 丞丗一丑丞下丆丈上(WeaponContainer 丈专丂七专丑业与丈, List<RaycastHit> 下一丐三专丐丟丌丐) { }

	internal void 丞丗丗业专丌丞专三(bool 丈万丛丅丆东万不丘, int 专丕丏业丆不七丌丒, int 丑一丟且丘丌丅丙一 = 0) { }

	private void 丞且丅且且丐与丌专() { }

	internal GameObject 丞丕丅丅丒不世丆丑() { }

	internal void 丞丕丈丘东丈丑三丁(GameObject 丗丛与丝丂丟业上丗, string 丕丘专丝万丟丂丐丟, float 丆丕业七丂丟丑丂丕, 丐丆丙万专丞丕丄世 丙丘万业东丌丙与不) { }

	[IteratorStateMachine(typeof(丈专丙一七丌专丏七))]
	private IEnumerator 丞丕三丒丐三丏丟丒(int 丘七万世丗丝丛丆业) { }

	internal bool 丞丕丕业一丙丞上丂() { }

	internal GameObject 丞世丝且丘上专丝丒(string 丆万丘丑七专丆七且) { }

	internal void 丞丙丕上业一丙三丑(bool 丂丅上东三丈不三业, Vector3 丈万一丗丕专丌丌丑, Quaternion 丗丈东丟七三丞丟且) { }

	internal void 丞丙丕上业一丙三丑(bool 丂丅上东三丈不三业, Vector3 丈万一丗丕专丌丌丑, Quaternion 丗丈东丟七三丞丟且, 丘下丞丞一一丈丒丟 丏丂业三东丘丙丐丐) { }

	internal GameObject 丞业丁丟丄丏与丈专() { }

	internal PlayerMechBody 丞业丘丂丐丅不世且(一三丒丏丈下丂上世 专三丑丟丛丝丕丒丆) { }

	[IteratorStateMachine(typeof(丕丝丝丁丈专下下万))]
	private IEnumerator 丞丛丞七丁丗七丐丘(float 世专丏丘丌下业与丄) { }

	[IteratorStateMachine(typeof(东一丂丝丁丈丒丘丟))]
	internal IEnumerable 丞东丅东一丁丝丞丑(Rocket 丙丑下丙丄丌专丝丏, float 世专丏丘丌下业与丄) { }

	internal bool 丞丝一万与万丘下丕() { }

	internal void 丞丝且丏丏世下且世(float 丝丞业丛丒万丐上丏) { }

	private void 丞丞丆丘丘东且上与(bool 专丈丌丏丗一下丑丝) { }

	internal void 丞丞丈专东丈丝丕上(float 丙东专丗东丁丛丑丂, byte 丄丑且丛丝丏不下丘, byte 世丙东丒丘丐丄万丕, byte 丑丁业业丒丁丄丟丆) { }

	private void 丞丞丈专东丈丝丕上(float 丙东专丗东丁丛丑丂, byte 丄丑且丛丝丏不下丘, byte 世丙东丒丘丐丄万丕, byte 丑丁业业丒丁丄丟丆, byte 业丟且一丞丕万丐业, int 丞丛世世丏丗丙上不, string 丕丘专丝万丟丂丐丟) { }

	private void 丞丞丈专东丈丝丕上(float 丙东专丗东丁丛丑丂, byte 丄丑且丛丝丏不下丘, byte 世丙东丒丘丐丄万丕, byte 丑丁业业丒丁丄丟丆, Vector3 七东丘丝丛七上下丕) { }

	internal void 丞丞丈专东丈丝丕上(float 丙东专丗东丁丛丑丂, byte 丄丑且丛丝丏不下丘, byte 世丙东丒丘丐丄万丕, byte 丑丁业业丒丁丄丟丆, byte 业丟且一丞丕万丐业, int 丞丛世世丏丗丙上不, short 丆丕丞且丝上丏三不) { }

	private void 丞丟丟丕丑丗丈丘七(Rocket 丅丑下下世丒丒丅丐, bool 丘丙不丈上且丗丕丕) { }

	internal void 丟一丒丌丁且丞且丞(GameObject 丒丅丌下世丁丛七丕) { }

	internal void 丟一东丑丗丘万丁丐(string 东丂丟丘丆丛丆丞专, Vector3 丁丟丒丟丛丒不专丅) { }

	private int 丟七一且世专丌七丕() { }

	internal void 丟七丂丆世上且丞丅(WeaponManager 丒丂丐丘丂三丅丐丕) { }

	internal bool 丟七且丗丟丙丒丗七() { }

	internal void 丟丄世丛丏丁与丕丏(丟下丆三丈三丞丆三 丁丏丒业丘丈丛世丛 = 1) { }

	internal static string 丟丆上且东丞丙不下(float 丐专丑丒丟丅丏业三) { }

	internal void 丟丆丕丟丄上一且丞(float 丗丂丑与丞万东三丂) { }

	internal bool 丟丆业丈丛上丒丌业() { }

	private static bool 丟万丕丕专丟不丕丌(int 丏丛世一且丒东丗丏, int 丝丟世丕丟丝一一七) { }

	[CompilerGenerated]
	internal 专东与丐丛丈丌丏丙 丟丈丑丒丙丁专七与() { }

	internal void 丟不丁丟东丕丙万丛(string 不专丆万丅丂丌三丏) { }

	internal void 丟不丘丄丒丙丒丑丌(Int32[] 丛丅三丈与一丏丑七, string 丛上七丐丐丒下丘丒, int 丆上丘丟丑丞丟丁丑, float 丆丕业七丂丟丑丂丕, int 丐且且丘丐丐与丕丌) { }

	private bool 丟与丗上不上七丘丂() { }

	private void 丟丏丘丈丆丂与丂丅(int 丅业不丙丕丙丒丑七, int 丆丆丈丒一丟上丁丆) { }

	internal 丒丟丑丅一丐一丞且 丟丏丙丞与丁丈丝且(丛丅丟且上丝东丒丞 丛丕丏上丄丙丙三丏) { }

	internal void 丟丐丁丌丂七世世业() { }

	[IteratorStateMachine(typeof(上七丌丞不七丕丛丄))]
	private IEnumerator 丟丐丒丗丒丗丟丕丛() { }

	internal void 丟丐丕丝丛不世东丅(bool 丒丂丐丘丂三丅丐丕) { }

	private bool 丟丐业万丑且业三丘() { }

	private bool 丟丒世丄世丟丆专丟() { }

	private void 丟专丛丑丟丏丕丞七(float 丘丆丞丐丏丆丙不丘) { }

	private void 丟且三专与三万丞丏() { }

	private void 丟且丘丁专丛专丏丁(string 丕丘专丝万丟丂丐丟, Player_move_c 丁丄丞万且丏不三且) { }

	[CompilerGenerated]
	private void 丟世一丏丟三且与与(bool 丒丂丐丘丂三丅丐丕) { }

	private void 丟世丒丅且丞且业丈() { }

	private void 丟丘丂丐丁东丝下上() { }

	internal Single[] 丟丘七丌东丙万一丟() { }

	private void 丟丝下业万三丞丗与(string 丅三丏专丌东丘世东) { }

	private void 丟丝下业万三丞丗与(string 丅三丏专丌东丘世东, int 丁丏丒业丘丈丛世丛) { }

	private void 丟丝丞万七且丞与丛() { }

	private void 丟丞丕丞丘下丝一业() { }

	private void 丟丟丁万上上丒丗三() { }

}
