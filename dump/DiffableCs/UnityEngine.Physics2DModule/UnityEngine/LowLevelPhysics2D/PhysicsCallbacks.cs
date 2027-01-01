namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsCallbacks
{
	[IsReadOnly]
	public struct BodyUpdateCallbackTargets : IDisposable
	{
		[IsReadOnly]
		public struct BodyUpdateTarget
		{
			private readonly BodyUpdateEvent m_BodyUpdateEvent; //Field offset: 0x0

			public IBodyUpdateCallback bodyTarget
			{
				 get { } //Length: 164
			}

			public BodyUpdateEvent bodyUpdateEvent
			{
				 get { } //Length: 28
			}

			public IBodyUpdateCallback get_bodyTarget() { }

			public BodyUpdateEvent get_bodyUpdateEvent() { }

		}

		private readonly PhysicsBuffer m_BodyUpdateCallbackTargets; //Field offset: 0x0

		public ReadOnlySpan<BodyUpdateTarget> bodyUpdateCallbackTargets
		{
			 get { } //Length: 86
		}

		public void Dispose() { }

		public ReadOnlySpan<BodyUpdateTarget> get_bodyUpdateCallbackTargets() { }

	}

	[IsReadOnly]
	public struct ContactCallbackTargets : IDisposable
	{
		[IsReadOnly]
		public struct ContactBeginTarget
		{
			private readonly ContactBeginEvent m_BeginEvent; //Field offset: 0x0

			public ContactBeginEvent beginEvent
			{
				 get { } //Length: 26
			}

			public IContactCallback shapeTargetA
			{
				 get { } //Length: 162
			}

			public IContactCallback shapeTargetB
			{
				 get { } //Length: 164
			}

			public ContactBeginEvent get_beginEvent() { }

			public IContactCallback get_shapeTargetA() { }

			public IContactCallback get_shapeTargetB() { }

		}

		[IsReadOnly]
		public struct ContactEndTarget
		{
			private readonly ContactEndEvent m_EndEvent; //Field offset: 0x0

			public ContactEndEvent endEvent
			{
				 get { } //Length: 26
			}

			public IContactCallback shapeTargetA
			{
				 get { } //Length: 162
			}

			public IContactCallback shapeTargetB
			{
				 get { } //Length: 164
			}

			public ContactEndEvent get_endEvent() { }

			public IContactCallback get_shapeTargetA() { }

			public IContactCallback get_shapeTargetB() { }

		}

		private readonly PhysicsBuffer m_BeginCallbackTargets; //Field offset: 0x0
		private readonly PhysicsBuffer m_EndCallbackTargets; //Field offset: 0x10

		public ReadOnlySpan<ContactBeginTarget> BeginCallbackTargets
		{
			 get { } //Length: 86
		}

		public ReadOnlySpan<ContactEndTarget> EndCallbackTargets
		{
			 get { } //Length: 87
		}

		public void Dispose() { }

		public ReadOnlySpan<ContactBeginTarget> get_BeginCallbackTargets() { }

		public ReadOnlySpan<ContactEndTarget> get_EndCallbackTargets() { }

	}

	public interface IBodyUpdateCallback
	{

		public void OnBodyUpdate2D(BodyUpdateEvent bodyUpdateEvent) { }

	}

	public interface IContactCallback
	{

		public void OnContactBegin2D(ContactBeginEvent beginEvent) { }

		public void OnContactEnd2D(ContactEndEvent endEvent) { }

	}

	public interface IContactFilterCallback
	{

		public bool OnContactFilter2D(ContactFilterEvent contactFilterEvent) { }

	}

	public interface IJointThresholdCallback
	{

		public void OnJointThreshold2D(JointThresholdEvent thresholdEvent) { }

	}

	public interface IPreSolveCallback
	{

		public bool OnPreSolve2D(PreSolveEvent preSolveEvent) { }

	}

	public interface ITriggerCallback
	{

		public void OnTriggerBegin2D(TriggerBeginEvent beginEvent) { }

		public void OnTriggerEnd2D(TriggerEndEvent endEvent) { }

	}

	[IsReadOnly]
	public struct JointThresholdCallbackTargets : IDisposable
	{
		[IsReadOnly]
		public struct JointThresholdTarget
		{
			private readonly JointThresholdEvent m_JointThresholdEvent; //Field offset: 0x0

			public IJointThresholdCallback jointTarget
			{
				 get { } //Length: 162
			}

			public JointThresholdEvent jointThresholdEvent
			{
				 get { } //Length: 10
			}

			public IJointThresholdCallback get_jointTarget() { }

			public JointThresholdEvent get_jointThresholdEvent() { }

		}

		private readonly PhysicsBuffer m_JointThresholdCallbackTargets; //Field offset: 0x0

		public ReadOnlySpan<JointThresholdTarget> jointThresholdCallbackTargets
		{
			 get { } //Length: 86
		}

		public void Dispose() { }

		public ReadOnlySpan<JointThresholdTarget> get_jointThresholdCallbackTargets() { }

	}

	[IsReadOnly]
	public struct TriggerCallbackTargets : IDisposable
	{
		[IsReadOnly]
		public struct TriggerBeginTarget
		{
			private readonly TriggerBeginEvent m_BeginEvent; //Field offset: 0x0

			public TriggerBeginEvent beginEvent
			{
				 get { } //Length: 10
			}

			public ITriggerCallback triggerShapeTarget
			{
				 get { } //Length: 162
			}

			public ITriggerCallback visitorShapeTarget
			{
				 get { } //Length: 164
			}

			public TriggerBeginEvent get_beginEvent() { }

			public ITriggerCallback get_triggerShapeTarget() { }

			public ITriggerCallback get_visitorShapeTarget() { }

		}

		[IsReadOnly]
		public struct TriggerEndTarget
		{
			private readonly TriggerEndEvent m_EndEvent; //Field offset: 0x0

			public TriggerEndEvent endEvent
			{
				 get { } //Length: 10
			}

			public ITriggerCallback triggerShapeTarget
			{
				 get { } //Length: 162
			}

			public ITriggerCallback visitorShapeTarget
			{
				 get { } //Length: 164
			}

			public TriggerEndEvent get_endEvent() { }

			public ITriggerCallback get_triggerShapeTarget() { }

			public ITriggerCallback get_visitorShapeTarget() { }

		}

		private readonly PhysicsBuffer m_BeginCallbackTargets; //Field offset: 0x0
		private readonly PhysicsBuffer m_EndCallbackTargets; //Field offset: 0x10

		public ReadOnlySpan<TriggerBeginTarget> BeginCallbackTargets
		{
			 get { } //Length: 86
		}

		public ReadOnlySpan<TriggerEndTarget> EndCallbackTargets
		{
			 get { } //Length: 87
		}

		public void Dispose() { }

		public ReadOnlySpan<TriggerBeginTarget> get_BeginCallbackTargets() { }

		public ReadOnlySpan<TriggerEndTarget> get_EndCallbackTargets() { }

	}


}
