namespace PlayerBot;

internal class AIBotTargetDetector : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丈丂且业丅三一丅且 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotTargetDetector <>4__this; //Field offset: 0x20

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
		public 丈丂且业丅三一丅且(int <>1__state) { }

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
	private sealed class 且业丐丕丒丏丁下业 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public AIBotTargetDetector <>4__this; //Field offset: 0x20
		private WaitForSeconds <waitForSeconds>5__2; //Field offset: 0x28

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
		public 且业丐丕丒丏丁下业(int <>1__state) { }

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
	private Transform eyeTransform; //Field offset: 0x20
	[SerializeField]
	private AIBotController controller; //Field offset: 0x28
	private 丄丑一丌三与丏丁丗 丌丝丏丆三丏丙下与; //Field offset: 0x30
	internal bool 丘丑东丐丁世七与丆; //Field offset: 0x38
	private List<Vector3> 七东且万不与且丁东; //Field offset: 0x40
	private Vector3 丒东上东三丂世与东; //Field offset: 0x48
	private float 丛专丆丕丒业丈丙丐; //Field offset: 0x54
	public float timeBetweenTargetChecksIfEngaging; //Field offset: 0x58
	public float timeBetweenTargetChecksIfNotEngaging; //Field offset: 0x5C
	public float timeBetweenLOSChecks; //Field offset: 0x60
	public float effectiveFov; //Field offset: 0x64
	public float maxDistToNoticeTarget; //Field offset: 0x68
	public float forwardDistToTarget; //Field offset: 0x6C
	public float sideDistToTarget; //Field offset: 0x70
	public float aroundDistToTarget; //Field offset: 0x74
	public float forwardFov; //Field offset: 0x78
	public float sideFov; //Field offset: 0x7C
	public float aroundFov; //Field offset: 0x80
	public float distanceToLoseAwarness; //Field offset: 0x84

	internal 丄丑一丌三与丏丁丗 丄下丒丐丐丙上且丈
	{
		 get { } //Length: 5
		 set { } //Length: 305
	}

	internal 丄丑一丌三与丏丁丗 丈丕丅丗丈丏万与丂
	{
		 get { } //Length: 45
	}

	private Vector3 东丅丒丈不丕丌万丈
	{
		 get { } //Length: 608
		 set { } //Length: 16
	}

	public AIBotTargetDetector() { }

	private void Awake() { }

	public void CancelTarget() { }

	private void Update() { }

	internal void 七丂专专丘且且业丕(丄丑一丌三与丏丁丗 世丐不世不东万丘丈) { }

	internal void 七丂专专丘且且业丕(bool 丒丈丑丐专丝丄丐丝) { }

	[IteratorStateMachine(typeof(且业丐丕丒丏丁下业))]
	private IEnumerator 丄丌丐不不丌丘丌上() { }

	internal void 丆丒世丐一丌丗丗丑(丄丑一丌三与丏丁丗 丁丗世下七丒丑丏丒) { }

	private Vector3 万东丞丁业东不丏且() { }

	private void 三丏丁丗与丏丞丙丕(List<ValueTuple<丄丑一丌三与丏丁丗, float>> 万丆三一七一丙丌丕) { }

	private void 上与且丈七丝丝丟丑(List<丄丑一丌三与丏丁丗> 万丆三一七一丙丌丕) { }

	private bool 下丐七上丗上丁三丏(丄丑一丌三与丏丁丗 世丐不世不东万丘丈) { }

	internal void 丌丘七丅丝丌万丞丄() { }

	internal 丄丑一丌三与丏丁丗 专万丐不东丈丑专三() { }

	private Ray 且与丙丗丙丟七丂丛(Vector3 丟丑与三一东丘丏与) { }

	internal Vector3 东与东丝丒丆三三专() { }

	private void 东世丞不丘丅下丒丐(Vector3 丁丗世下七丒丑丏丒) { }

	internal 丄丑一丌三与丏丁丗 丞三万下丟丂不七丌() { }

	internal bool 丞专东上丝丅丘丘丆() { }

	[IteratorStateMachine(typeof(丈丂且业丅三一丅且))]
	private IEnumerator 丟丏丏丏三上丒东世() { }

}
