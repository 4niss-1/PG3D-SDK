//Type is in global namespace

internal class HeatGeneratorController : TurretController_MedStation
{
	[CompilerGenerated]
	private sealed class 丈万丂业丈丄丄不丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public HeatGeneratorController <>4__this; //Field offset: 0x20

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
		public 丈万丂业丈丄丄不丏(int <>1__state) { }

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

	[Header("Heal Area")]
	[SerializeField]
	private float healPoints; //Field offset: 0x1D8
	[SerializeField]
	private float healTime; //Field offset: 0x1DC
	private float 丞丞丁丁丂丘丈不丅; //Field offset: 0x1E0
	[Header("Armor Area")]
	[SerializeField]
	private float armorPoints; //Field offset: 0x1E4
	[SerializeField]
	private float armorTime; //Field offset: 0x1E8
	private float 不丆丅不专下丟七三; //Field offset: 0x1EC
	[Header("Ammo Area")]
	[SerializeField]
	private int ammoPoints; //Field offset: 0x1F0
	[SerializeField]
	private float ammoTime; //Field offset: 0x1F4
	private float 一丛丘丝七不丘丒丗; //Field offset: 0x1F8
	[Header("Damage Area")]
	[SerializeField]
	private float damageCooldown; //Field offset: 0x1FC
	public float radius; //Field offset: 0x200
	private bool 丌丁专与且七丂万丞; //Field offset: 0x204
	public HeatShield heatShield; //Field offset: 0x208
	private float 上与七上丐丝一一且; //Field offset: 0x210
	[CanBeNull]
	private Coroutine 一丝丅且丄丙丑丁且; //Field offset: 0x218

	public HeatGeneratorController() { }

	private void OnDisable() { }

	public void UpdateInsideState(bool 丈丂与一世丗下丑丑) { }

	protected virtual void 一万不丒七专一丄丕() { }

	protected void 丂专万丒丕下七丅丙() { }

	protected virtual void 丆丅万丑丒业且丄丌() { }

	protected virtual void 专一丒下丏东丈丅三(string 丏丕东丈丟丁七业不, AnimationClip 丆世丑丛丄丂丐上七) { }

	[IteratorStateMachine(typeof(丈万丂业丈丄丄不丏))]
	protected IEnumerator 专丅东丄丅三丆丘东() { }

	protected virtual void 丕丕丂东上丛不万业() { }

}
