//Type is in global namespace

[ExecuteInEditMode]
internal sealed class WeaponUltimateAbilityProgressUpdaterWorldSpace : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丏下丐丈丅丗丞不且 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponUltimateAbilityProgressUpdaterWorldSpace <>4__this; //Field offset: 0x20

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
		public 丏下丐丈丅丗丞不且(int <>1__state) { }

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
	private sealed class 专丕下与业世丄丛丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WeaponUltimateAbilityProgressUpdaterWorldSpace <>4__this; //Field offset: 0x20
		private float <timer>5__2; //Field offset: 0x28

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
		public 专丕下与业世丄丛丝(int <>1__state) { }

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
	private int 丆且万且业下丒丒丒; //Field offset: 0x90
	private Material 丄世丏丅万丒上丑丏; //Field offset: 0x98
	private bool 丕丆丝丙丅丆万丗丗; //Field offset: 0xA0
	private float 丆丗丕下丄丅专上七; //Field offset: 0xA4
	private WeaponSounds 专专丐丑专丅业丌丅; //Field offset: 0xA8
	private bool 七东丈丑丌丛不一世; //Field offset: 0xB0
	private WeaponUltimateAbility 东七丞丈丆丗丘丒丂; //Field offset: 0xB8
	private Coroutine 七丏丑丑丆一与丈下; //Field offset: 0xC0

	public WeaponUltimateAbilityProgressUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	private void 丁世丙下丑丐与专丁(float 丙三业不丄丗丈业专) { }

	[IteratorStateMachine(typeof(丏下丐丈丅丗丞不且))]
	private IEnumerator 丁丛丙万丌丈丝世丏() { }

	private void 丕上专丏丐丐业万丆(float 丙三业不丄丗丈业专) { }

	internal void 业丙业丟丁丐业丏丒() { }

	internal void 东一丐丈丛不丒东丞() { }

	[IteratorStateMachine(typeof(专丕下与业世丄丛丝))]
	private IEnumerator 丞丏一丘丒七丗业丂() { }

}
