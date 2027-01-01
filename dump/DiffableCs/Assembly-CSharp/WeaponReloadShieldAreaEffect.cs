//Type is in global namespace

public class WeaponReloadShieldAreaEffect : WeaponReloadEffect
{
	[CompilerGenerated]
	private sealed class 专专不且丙丅专丆一 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponReloadShieldAreaEffect <>4__this; //Field offset: 0x20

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
		public 专专不且丙丅专丆一(int <>1__state) { }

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

	[Header("Self Shield")]
	[SerializeField]
	private float selfShieldValue; //Field offset: 0x38
	[SerializeField]
	private float selfShieldDuration; //Field offset: 0x3C
	[Header("Teammate Shield")]
	[SerializeField]
	private bool shieldTeammates; //Field offset: 0x40
	[SerializeField]
	private float teammateShieldValue; //Field offset: 0x44
	[SerializeField]
	private float teammateShieldDuration; //Field offset: 0x48
	[SerializeField]
	private float teammateRadius; //Field offset: 0x4C
	[Header("Shield Settings")]
	[SerializeField]
	private int shieldPrefabID; //Field offset: 0x50
	[SerializeField]
	private 丐丄丈丈丌七丛丗丌 shieldEffectType; //Field offset: 0x54
	private Coroutine 上一丆丝三世丛丌丄; //Field offset: 0x58

	public WeaponReloadShieldAreaEffect() { }

	internal override void 上业下丗业且万东丕() { }

	[IteratorStateMachine(typeof(专专不且丙丅专丆一))]
	private IEnumerator 上丟丂世七丅业不且() { }

}
