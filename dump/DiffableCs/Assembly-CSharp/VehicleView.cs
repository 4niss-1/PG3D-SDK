//Type is in global namespace

public class VehicleView : TransportViewBase
{
	[CompilerGenerated]
	private sealed class 丂丂三万丞丆丘七丟 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VehicleView <>4__this; //Field offset: 0x20
		private Color <col>5__2; //Field offset: 0x28
		private float <f>5__3; //Field offset: 0x38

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
		public 丂丂三万丞丆丘七丟(int <>1__state) { }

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
	private sealed class 丆三专丛丂与七丅丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public VehicleView <>4__this; //Field offset: 0x20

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
		public 丆三专丛丂与七丅丞(int <>1__state) { }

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

	private Material 丆丝上东丘丗与丄上; //Field offset: 0xB0
	public GameObject[] brakeHalo; //Field offset: 0xB8
	private bool 丆丅丁下业丌丆业丐; //Field offset: 0xC0
	public Material carMat; //Field offset: 0xC8
	public Renderer[] carRenderers; //Field offset: 0xD0
	public LayerMask ground; //Field offset: 0xD8
	private RaycastHit 丙丌丐丅专世丝丙丐; //Field offset: 0xDC
	private bool 丟一丝三东与丕丑丞; //Field offset: 0x108
	private Vector3[] 不丗丂丄万丛丅万丝; //Field offset: 0x110
	private bool 丘丗下且丛丞下丏丑; //Field offset: 0x118
	public ParticleSystem[] particles; //Field offset: 0x120
	[Header("Visual Paramas")]
	public Color[] randomColors; //Field offset: 0x128
	public float ressoreLength; //Field offset: 0x130
	public Transform[] steerWheelsVisuals; //Field offset: 0x138
	public GameObject[] trailParticles; //Field offset: 0x140
	public float wheelRadius; //Field offset: 0x148
	public Renderer[] wheelRenderers; //Field offset: 0x150
	public Transform[] wheelVisuals; //Field offset: 0x158
	[Tooltip("установить если нужно чтобы колеса анимировались вместо вращения")]
	public bool IsAnimatedWheels; //Field offset: 0x160
	[SerializeField]
	private bool isDisableStoppingAnimation; //Field offset: 0x161
	[SerializeField]
	private float minSpeedAnimation; //Field offset: 0x164
	private List<Animation> 专东七上丁丙丂丏丟; //Field offset: 0x168
	public float AnimationSpeedMultipler; //Field offset: 0x170
	private float[] 丛丛丗丗丟专一丌业; //Field offset: 0x178
	[SerializeField]
	private List<Animation> otherAnimationToStopWhenKilled; //Field offset: 0x180
	[SerializeField]
	private GameObject[] disableForRacingObjects; //Field offset: 0x188
	private Dictionary<Transform, VehicleWheelVisualParameters> 丙丆丙丑上与丒丂丘; //Field offset: 0x190
	internal int 丛丑七丅丄丗七丝丛; //Field offset: 0x198
	private bool 丄丏丂丙丄专丂与七; //Field offset: 0x19C
	private float 一不丐丏丁且丟丞丌; //Field offset: 0x1A0

	public float 丆丝丆丕一下丅业业
	{
		 get { } //Length: 9
		private set { } //Length: 9
	}

	internal override Material 上上丈丛不与丙丌万
	{
		 get { } //Length: 51
	}

	public VehicleView() { }

	protected override void Awake() { }

	public void ChangeSkin() { }

	public float get_deltaWheelPos() { }

	public void Stop() { }

	public void UpdateVisuals(bool 东东丟丁丛丘万丛上, float 东丗丞万丄丞丁丁丏, float 丝丝丞三业丑丁丞丈, float 丁万丙丆丅与万丅一, bool 万与下丏丘丅丌丌丒, bool 丈丛丘世世丌上丕丝 = false) { }

	private void 一丈丘丏丐一丈丟世() { }

	private void 七万丒丈与丗丅不上() { }

	private void 丄丐七丈万丛丕丁丒(bool 东东丟丁丛丘万丛上, float 东丗丞万丄丞丁丁丏, float 丝丝丞三业丑丁丞丈) { }

	private void 丄丑丌丙丞上上下一() { }

	internal override void 丆丞业丘东一不丈七(float 上丒丝丏业丌丂丆上) { }

	private void 丌一业世丄上世万丈(float 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丆三专丛丂与七丅丞))]
	private IEnumerator 与三专七丟丏专丂万() { }

	internal void 丑丂万专丅七丑丌丅(int 丛丁丁三东上丄丑丆) { }

	private void 丑七世三一丒丘东丐(bool 东东丟丁丛丘万丛上, float 东丗丞万丄丞丁丁丏, float 丝丝丞三业丑丁丞丈) { }

	[IteratorStateMachine(typeof(丂丂三万丞丆丘七丟))]
	private IEnumerator 专专丙丏丄丅一丑丆() { }

	private void 丕丌丕丁万上丙丟丅(float 丁万丙丆丅与万丅一, bool 东东丟丁丛丘万丛上, bool 万与下丏丘丅丌丌丒, bool 丈丛丘世世丌上丕丝 = false) { }

	internal void 世丒下上一不且不丟() { }

	internal override Material 丙七丗下丘不丟丞世() { }

	internal override void 丝丏丁丙下且丄七丛() { }

}
