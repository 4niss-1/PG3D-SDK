//Type is in global namespace

public class FlashFire : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 上一丏丅丈下七丆丟 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FlashFire <>4__this; //Field offset: 0x20
		public Player_move_c moveC; //Field offset: 0x28
		private Ray <ray>5__2; //Field offset: 0x30
		private bool <isReflection>5__3; //Field offset: 0x48
		private int <_countReflection>5__4; //Field offset: 0x4C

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
		public 上一丏丅丈下七丆丟(int <>1__state) { }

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

	public GameObject gunFlashObj; //Field offset: 0x20
	public float timeFireAction; //Field offset: 0x28
	private float 丛不丁丞丒丏丒丌东; //Field offset: 0x2C
	public WeaponSounds ws; //Field offset: 0x30

	public FlashFire() { }

	private void OnDisable() { }

	private void Start() { }

	public void StartGunFlash() { }

	public void StartGunFlashDelayed(float 世专丏丘丌下业与丄) { }

	public void StopGunFlash(bool 丆上丛不丌丘且丟丞 = false) { }

	private void Update() { }

	internal void 丈丛一丕万七万不丆(Player_move_c 丂丒丈丐丞丙三下丟) { }

	[IteratorStateMachine(typeof(上一丏丅丈下七丆丟))]
	internal IEnumerator 与丅丆下丐专东业丂(Player_move_c 丂丒丈丐丞丙三下丟) { }

}
