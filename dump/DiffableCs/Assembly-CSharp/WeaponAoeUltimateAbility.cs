//Type is in global namespace

internal class WeaponAoeUltimateAbility : WeaponUltimateAbility
{
	[CompilerGenerated]
	private sealed class 丅与丌丘东丁丛丛世 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponAoeUltimateAbility <>4__this; //Field offset: 0x20
		public WeaponSounds weapon; //Field offset: 0x28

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
		public 丅与丌丘东丁丛丛世(int <>1__state) { }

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

	[SerializeField]
	internal float startDelay; //Field offset: 0xB0
	[SerializeField]
	internal bool useAOEAbility; //Field offset: 0xB4
	[SerializeField]
	internal string onGroundEffectName; //Field offset: 0xB8
	[SerializeField]
	internal float damageRadius; //Field offset: 0xC0
	[SerializeField]
	internal 世丆业三下丟一丙丈 typeDead; //Field offset: 0xC4
	[SerializeField]
	internal bool isPoison; //Field offset: 0xC8
	[SerializeField]
	internal WeaponInfoForPoison poisonSettings; //Field offset: 0xD0
	[SerializeField]
	internal bool isEnemyGroundEffectOnUltimate; //Field offset: 0xD8
	[Header("ElectricShock")]
	public bool isElectricShock; //Field offset: 0xD9
	[Range(0, 1)]
	public float electricShockCoeff; //Field offset: 0xDC
	public float electricShockTime; //Field offset: 0xE0
	private Coroutine 丒东且丏下丆与丝丗; //Field offset: 0xE8

	public WeaponAoeUltimateAbility() { }

	private void OnDestroy() { }

	[IteratorStateMachine(typeof(丅与丌丘东丁丛丛世))]
	private IEnumerator 丌丁丌丞丑丙丆丁丑(WeaponSounds 三丞丂丆三业专丂丈) { }

	internal virtual void 东丛丅世丝七丞七下(WeaponSounds 三丞丂丆三业专丂丈) { }

}
