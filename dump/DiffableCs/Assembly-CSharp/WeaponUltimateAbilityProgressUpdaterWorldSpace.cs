//Type is in global namespace

[ExecuteInEditMode]
internal sealed class WeaponUltimateAbilityProgressUpdaterWorldSpace : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丂丒丘丄东丕且丝丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponUltimateAbilityProgressUpdaterWorldSpace <>4__this; //Field offset: 0x20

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
		public 丂丒丘丄东丕且丝丏(int <>1__state) { }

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
	private sealed class 丞丕万上丘丕丙万上 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponUltimateAbilityProgressUpdaterWorldSpace <>4__this; //Field offset: 0x20
		private float <timer>5__2; //Field offset: 0x28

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
		public 丞丕万上丘丕丙万上(int <>1__state) { }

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

	[Header("Objects settings")]
	[SerializeField]
	private bool useMassive; //Field offset: 0x50
	[SerializeField]
	private bool inverseObjectsToggle; //Field offset: 0x51
	[SerializeField]
	private GameObject[] progressObjects; //Field offset: 0x58
	[SerializeField]
	private bool isActivateOnlyCurrentObjects; //Field offset: 0x60
	[Header("Material settings")]
	[SerializeField]
	[Tooltip("Если более одного скрипта на одном объекте, то используем эту настройку только на одном!!!")]
	private bool useBar; //Field offset: 0x61
	[SerializeField]
	private Renderer bar; //Field offset: 0x68
	[SerializeField]
	private string barPropertyName; //Field offset: 0x70
	[Range(0, 1)]
	[SerializeField]
	private float editorSimulationValue; //Field offset: 0x78
	[SerializeField]
	private int editorHitCount; //Field offset: 0x7C
	[SerializeField]
	private int barMatIndex; //Field offset: 0x80
	[SerializeField]
	private bool smoothBarChange; //Field offset: 0x84
	[SerializeField]
	private float fillUpSpeed; //Field offset: 0x88
	[SerializeField]
	private float fillDownSpeed; //Field offset: 0x8C
	private int 一丑丗东丕与丐丗丘; //Field offset: 0x90
	private Material 丌丁与丂丝丆丈三丆; //Field offset: 0x98
	private bool 世丘丄丘丗丝丅丏上; //Field offset: 0xA0
	private float 七丁不业三丂丄一丈; //Field offset: 0xA4
	private WeaponSounds 下丁丛丝丑丐与世丛; //Field offset: 0xA8
	private bool 丁一丄世丗万且丛丒; //Field offset: 0xB0
	private WeaponUltimateAbility 丑丙丒下丑丕丞丁丏; //Field offset: 0xB8
	private Coroutine 丕丌专东丁七丟不丑; //Field offset: 0xC0

	public WeaponUltimateAbilityProgressUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	internal void 七不一一专一丝下业() { }

	[IteratorStateMachine(typeof(丂丒丘丄东丕且丝丏))]
	private IEnumerator 与丕且七下丗丕三丗() { }

	[IteratorStateMachine(typeof(丞丕万上丘丕丙万上))]
	private IEnumerator 且且业丂丙丞且丄丘() { }

	internal void 丙丌丕东上丛丕上上() { }

	private void 丝丂万上丄万丑下丈(float 东三丙东不七丏丆丘) { }

	private void 丞世丐一丙丌七业丗(float 东三丙东不七丏丆丘) { }

}
