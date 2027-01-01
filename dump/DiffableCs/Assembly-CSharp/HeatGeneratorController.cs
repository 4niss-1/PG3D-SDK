//Type is in global namespace

internal class HeatGeneratorController : TurretController_MedStation
{
	[CompilerGenerated]
	private sealed class 万丁丁丗丅丆且丙丅 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HeatGeneratorController <>4__this; //Field offset: 0x20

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
		public 万丁丁丗丅丆且丙丅(int <>1__state) { }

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

	[Header("Heal Area")]
	[SerializeField]
	private float healPoints; //Field offset: 0x1D8
	[SerializeField]
	private float healTime; //Field offset: 0x1DC
	private float 三不丙业与且与丛丂; //Field offset: 0x1E0
	[Header("Armor Area")]
	[SerializeField]
	private float armorPoints; //Field offset: 0x1E4
	[SerializeField]
	private float armorTime; //Field offset: 0x1E8
	private float 上不一丑丛丌丕不下; //Field offset: 0x1EC
	[Header("Ammo Area")]
	[SerializeField]
	private int ammoPoints; //Field offset: 0x1F0
	[SerializeField]
	private float ammoTime; //Field offset: 0x1F4
	private float 丐与丕万三丗七七世; //Field offset: 0x1F8
	[Header("Damage Area")]
	[SerializeField]
	private float damageCooldown; //Field offset: 0x1FC
	public float radius; //Field offset: 0x200
	private bool 不丈丘万丁丆丁且世; //Field offset: 0x204
	public HeatShield heatShield; //Field offset: 0x208
	private float 丏丑丕丏丝与丗丙丗; //Field offset: 0x210
	[CanBeNull]
	private Coroutine 丝丕丗丞三万丘上上; //Field offset: 0x218

	public HeatGeneratorController() { }

	private void OnDisable() { }

	public void UpdateInsideState(bool 丌丑丕丅业且丁丌世) { }

	protected override void 上上上不丌丆丕且一() { }

	protected override void 丏丆丆丝丘七丈世万() { }

	protected void 丑业丙不丘丄丂丒丝() { }

	protected override void 且丗东下丟丟丛下丂(string 且丌丛与万万丂万丝, AnimationClip 丕丝丕丗丅丝且丄业) { }

	protected override void 且丙万上丑世不丐丟() { }

	[IteratorStateMachine(typeof(万丁丁丗丅丆且丙丅))]
	protected IEnumerator 丞丏一丅丂丕丁丂且() { }

}
