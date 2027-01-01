namespace Rilisoft;

internal class FlyingPetEngine : PetEngine
{
	[CompilerGenerated]
	private sealed class <CheckIsMoving>d__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FlyingPetEngine <>4__this; //Field offset: 0x20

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
		public <CheckIsMoving>d__20(int <>1__state) { }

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

	private class PetMoveToOwnerState
	{
		private const float _resetMonitorInterval; //Field offset: 0x0
		private float _resetMonitorTimeElapsed; //Field offset: 0x20
		private FlyingPetEngine ctx; //Field offset: 0x28

		internal PetMoveToOwnerState(FlyingPetEngine context) { }

		[CompilerGenerated]
		private Vector3 <In>b__4_0() { }

		public override void In(东丞且丗与丗丆丏不 fromState) { }

		public override void Out(东丞且丗与丗丆丏不 toState) { }

		public override void Update() { }

	}

	private class PetMoveToTargetState
	{
		private const float _resetMonitorInterval; //Field offset: 0x0
		private float _resetMonitorTimeElapsed; //Field offset: 0x20
		private FlyingPetEngine ctx; //Field offset: 0x28

		internal PetMoveToTargetState(FlyingPetEngine context) { }

		[CompilerGenerated]
		private Vector3 <In>b__4_0() { }

		public override void In(东丞且丗与丗丆丏不 fromState) { }

		public override void Out(东丞且丗与丗丆丏不 toState) { }

		public override void Update() { }

	}

	private const float _unwaikableTeleportTime; //Field offset: 0x0
	private Coroutine _checkIsMoving; //Field offset: 0x238
	private TargetPositionMonitor _posMonVal; //Field offset: 0x240
	private float _unwaikableElapsedTime; //Field offset: 0x248
	[SerializeField]
	protected Collider CollisionCollider; //Field offset: 0x250
	[SerializeField]
	protected bool IgnoreWalls; //Field offset: 0x258

	internal override Vector3 MovePosition
	{
		 get { } //Length: 198
	}

	protected override 丝丌七上丘万万丕丗<东丞且丗与丗丆丏不, 东丞且丗与丗丆丏不> MoveToOwnerState
	{
		 get { } //Length: 84
	}

	protected override Nullable<Vector3> MoveToTargetPosition
	{
		 get { } //Length: 328
	}

	protected override 丝丌七上丘万万丕丗<东丞且丗与丗丆丏不, 东丞且丗与丗丆丏不> MoveToTargetState
	{
		 get { } //Length: 84
	}

	private TargetPositionMonitor TargetPosMon
	{
		 get { } //Length: 205
	}

	public FlyingPetEngine() { }

	[IteratorStateMachine(typeof(<CheckIsMoving>d__20))]
	private IEnumerator CheckIsMoving() { }

	private void CheckIsMovingStart() { }

	private void CheckIsMovingStop() { }

	internal override Vector3 get_MovePosition() { }

	protected override 丝丌七上丘万万丕丗<东丞且丗与丗丆丏不, 东丞且丗与丗丆丏不> get_MoveToOwnerState() { }

	protected override Nullable<Vector3> get_MoveToTargetPosition() { }

	protected override 丝丌七上丘万万丕丗<东丞且丗与丗丆丏不, 东丞且丗与丗丆丏不> get_MoveToTargetState() { }

	private TargetPositionMonitor get_TargetPosMon() { }

	protected override void InitSM() { }

	protected void Move() { }

	public override void SetCollidersEnabled(bool enabled) { }

	public override void StopEngine() { }

	protected override void Update() { }

}
