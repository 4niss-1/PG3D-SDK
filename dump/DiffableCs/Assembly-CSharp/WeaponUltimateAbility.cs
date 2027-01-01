//Type is in global namespace

public class WeaponUltimateAbility : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 七丑丒下丂丑三不丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponUltimateAbility <>4__this; //Field offset: 0x20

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
		public 七丑丒下丂丑三不丞(int <>1__state) { }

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
	internal int countHitsToActivateAbility; //Field offset: 0x20
	[SerializeField]
	internal bool isBulletGun; //Field offset: 0x24
	[SerializeField]
	internal bool chargedByBullets; //Field offset: 0x25
	[SerializeField]
	internal bool onlyUltimateAbility; //Field offset: 0x26
	[SerializeField]
	internal WeaponSounds weaponSounds; //Field offset: 0x28
	[SerializeField]
	internal float damageMultiplier; //Field offset: 0x30
	[SerializeField]
	internal bool useSpecialRocket; //Field offset: 0x34
	[SerializeField]
	internal int specialRocketNum; //Field offset: 0x38
	[SerializeField]
	internal string specialRocketExplosionName; //Field offset: 0x40
	[SerializeField]
	internal bool useUltimateAnimation; //Field offset: 0x48
	[SerializeField]
	internal bool useUniqueTimingAnimation; //Field offset: 0x49
	[SerializeField]
	internal bool replaceDefaultUltimateAnimation; //Field offset: 0x4A
	[SerializeField]
	internal string ultimateAnimationName; //Field offset: 0x50
	[SerializeField]
	internal int ultimateFireFlashNum; //Field offset: 0x58
	[SerializeField]
	internal AudioClip superTransitionClip; //Field offset: 0x60
	[SerializeField]
	internal bool useUltimateShotSound; //Field offset: 0x68
	[SerializeField]
	internal AudioClip shotClip; //Field offset: 0x70
	[SerializeField]
	internal bool useUltimateIdleSound; //Field offset: 0x78
	[SerializeField]
	internal AudioSource idleAudioSource; //Field offset: 0x80
	[SerializeField]
	internal GameObject[] effectsOnFullCharge; //Field offset: 0x88
	[SerializeField]
	internal bool fullCharged; //Field offset: 0x90
	[SerializeField]
	internal float delayShoot; //Field offset: 0x94
	[SerializeField]
	internal bool saveFullChargeIfMissed; //Field offset: 0x98
	private WeaponUltimateAbilityProgressUpdaterWorldSpace[] 三专丄丗一丟丗丝且; //Field offset: 0xA0
	private bool 丈七丄上丘丑丞专丏; //Field offset: 0xA8

	internal int 丂东世丙丁与下且丏
	{
		 get { } //Length: 163
	}

	public WeaponUltimateAbility() { }

	protected virtual void Awake() { }

	internal virtual void 万万丄丂一丆世与丟(WeaponSounds 丁三丞丂丞与丝丞丝) { }

	internal void 不上丒业三丙丈与与() { }

	internal void 丐一业业东丘丁丈丈() { }

	internal bool 丒业丂丌丌上专不丌() { }

	internal int 丕丞丝丅丛三与丞与() { }

	internal void 世丟丛丑三丆丑与不(WeaponSounds 丂一丟一丗业丐万丝) { }

	internal void 丘丟丏丟业世丘上丄() { }

	[IteratorStateMachine(typeof(七丑丒下丂丑三不丞))]
	private IEnumerator 丛三丙世三丅丁丆业() { }

	internal void 丞丅下丆万丁一丅丕(WeaponSounds 丂一丟一丗业丐万丝) { }

}
