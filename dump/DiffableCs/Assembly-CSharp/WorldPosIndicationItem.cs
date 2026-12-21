//Type is in global namespace

internal class WorldPosIndicationItem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 七一三丌丕丄丂丞丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delayTime; //Field offset: 0x20
		public WorldPosIndicationItem <>4__this; //Field offset: 0x28
		public float from; //Field offset: 0x30
		public float to; //Field offset: 0x34
		public float time; //Field offset: 0x38
		private float <timer>5__2; //Field offset: 0x3C
		private bool <blameFromTo>5__3; //Field offset: 0x40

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
		public 七一三丌丕丄丂丞丏(int <>1__state) { }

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
	protected UITexture iconTexture; //Field offset: 0x20
	[SerializeField]
	protected UITexture directionArrowTexture; //Field offset: 0x28
	[SerializeField]
	private Transform directionArrowTransform; //Field offset: 0x30
	[SerializeField]
	private float indicationRadius; //Field offset: 0x38
	[SerializeField]
	private float indicationPivotOffset; //Field offset: 0x3C
	[SerializeField]
	private GameObject visualizePoint; //Field offset: 0x40
	[SerializeField]
	private PGTweenerAlpha _tweenerAlpha; //Field offset: 0x48
	protected Transform 且丈三丈且丙丐丏专; //Field offset: 0x50
	private bool 世三业东丗丄三世丌; //Field offset: 0x58
	private Vector3 丘丕丄丐一万丏丑丟; //Field offset: 0x5C
	public bool clampOnScreen; //Field offset: 0x68
	private Transform 丟丞世专上丆七丑丟; //Field offset: 0x70

	public WorldPosIndicationItem() { }

	protected override void Awake() { }

	protected override void LateUpdate() { }

	internal void 丅丑丌三且丁一下丌(Vector3 七万丁丞丒丒丘丛万) { }

	internal void 三丂丅丐丁丏丕丅三() { }

	internal override void 不业东三丑世丅丘丅(Color 丌丆丗丙专丄东与丕) { }

	internal void 丏东万且丕且丄丗丙(Texture 三不世丛丟丄丘专丙, Color 丌丆丗丙专丄东与丕) { }

	internal void 丏东万且丕且丄丗丙(Texture 三不世丛丟丄丘专丙) { }

	[IteratorStateMachine(typeof(七一三丌丕丄丂丞丏))]
	private IEnumerator 丒丟丕专下丘丅万丑(float 丘丞丏下且丛丒上丈, float 丟丛上丗三丒丗丘丁, float 丄且丙丐上丞丅且丅, float 丑丕下东不世丂丟一) { }

	internal void 专下不丕丂万丛下丝(Transform 丗丛与丝丂丟业上丗, float 丂专丑世七丝丆丌东 = 0) { }

	internal void 且与丛丕丌上丙丌上(bool 丟丕丝丏丏丞一世七) { }

	internal void 且丟一专丂三丌丛一(float 丘丞丏下且丛丒上丈, float 丟丛上丗三丒丗丘丁, float 丄且丙丐上丞丅且丅, float 丑丕下东不世丂丟一) { }

}
