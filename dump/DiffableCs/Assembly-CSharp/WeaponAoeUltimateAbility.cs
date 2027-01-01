//Type is in global namespace

internal class WeaponAoeUltimateAbility : WeaponUltimateAbility
{
	[CompilerGenerated]
	private sealed class 丗丁丒丄不三业丞丑 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponAoeUltimateAbility <>4__this; //Field offset: 0x20
		public WeaponSounds weapon; //Field offset: 0x28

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
		public 丗丁丒丄不三业丞丑(int <>1__state) { }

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

	[SerializeField]
	internal float startDelay; //Field offset: 0xB0
	[SerializeField]
	internal bool useAOEAbility; //Field offset: 0xB4
	[SerializeField]
	internal string onGroundEffectName; //Field offset: 0xB8
	[SerializeField]
	internal float damageRadius; //Field offset: 0xC0
	[SerializeField]
	internal 丈且丙丄下世丄世七 typeDead; //Field offset: 0xC4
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
	private Coroutine 业丒下一丞专下丈丞; //Field offset: 0xE8

	public WeaponAoeUltimateAbility() { }

	private void OnDestroy() { }

	internal override void 万万丄丂一丆世与丟(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	[IteratorStateMachine(typeof(丗丁丒丄不三业丞丑))]
	private IEnumerator 丈东丗万丛丌万世丁(WeaponSounds 丁三丞丂丞与丝丞丝) { }

}
