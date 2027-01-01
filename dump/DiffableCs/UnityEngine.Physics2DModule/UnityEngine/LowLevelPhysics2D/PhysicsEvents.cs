namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
[RequiredByNativeCode(GenerateProxy = True)]
public struct PhysicsEvents
{
	[IsReadOnly]
	public struct BodyUpdateEvent
	{
		private readonly nint m_UserData; //Field offset: 0x0
		private readonly PhysicsTransform m_Transform; //Field offset: 0x8
		private readonly PhysicsBody m_Body; //Field offset: 0x18
		private readonly bool m_FellAsleep; //Field offset: 0x20

		public PhysicsBody body
		{
			 get { } //Length: 5
		}

		public bool fellAsleep
		{
			 get { } //Length: 5
		}

		public PhysicsTransform transform
		{
			 get { } //Length: 11
		}

		public PhysicsBody get_body() { }

		public bool get_fellAsleep() { }

		public PhysicsTransform get_transform() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct ContactBeginEvent
	{
		private readonly PhysicsShape m_ShapeA; //Field offset: 0x0
		private readonly PhysicsShape m_ShapeB; //Field offset: 0x8
		private readonly ContactId m_ContactId; //Field offset: 0x10

		public ContactId contactId
		{
			 get { } //Length: 19
		}

		public PhysicsShape shapeA
		{
			 get { } //Length: 4
		}

		public PhysicsShape shapeB
		{
			 get { } //Length: 5
		}

		public ContactId get_contactId() { }

		public PhysicsShape get_shapeA() { }

		public PhysicsShape get_shapeB() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct ContactEndEvent
	{
		private readonly PhysicsShape m_ShapeA; //Field offset: 0x0
		private readonly PhysicsShape m_ShapeB; //Field offset: 0x8
		private readonly ContactId m_ContactId; //Field offset: 0x10

		public ContactId contactId
		{
			 get { } //Length: 19
		}

		public PhysicsShape shapeA
		{
			 get { } //Length: 4
		}

		public PhysicsShape shapeB
		{
			 get { } //Length: 5
		}

		public ContactId get_contactId() { }

		public PhysicsShape get_shapeA() { }

		public PhysicsShape get_shapeB() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct ContactFilterEvent
	{
		private readonly PhysicsWorld m_PhysicsWorld; //Field offset: 0x0
		private readonly PhysicsShape m_ShapeA; //Field offset: 0x4
		private readonly PhysicsShape m_ShapeB; //Field offset: 0xC

		public PhysicsWorld physicsWorld
		{
			 get { } //Length: 3
		}

		public PhysicsShape shapeA
		{
			 get { } //Length: 5
		}

		public PhysicsShape shapeB
		{
			 get { } //Length: 5
		}

		public PhysicsWorld get_physicsWorld() { }

		public PhysicsShape get_shapeA() { }

		public PhysicsShape get_shapeB() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct JointThresholdEvent
	{
		private readonly PhysicsJoint m_Joint; //Field offset: 0x0
		private readonly nint m_UserData; //Field offset: 0x8

		public PhysicsJoint joint
		{
			 get { } //Length: 4
		}

		public PhysicsJoint get_joint() { }

		public override string ToString() { }

	}

	public delegate PreSimulateEventHandler
	{

		public PreSimulateEventHandler(object object, nint method) { }

		public virtual void Invoke(PhysicsWorld world, float deltaTime) { }

	}

	[IsReadOnly]
	public struct PreSolveEvent
	{
		private readonly PhysicsWorld m_PhysicsWorld; //Field offset: 0x0
		private readonly PhysicsShape m_ShapeA; //Field offset: 0x4
		private readonly PhysicsShape m_ShapeB; //Field offset: 0xC
		private readonly Vector2 m_Point; //Field offset: 0x14
		private readonly Vector2 m_Normal; //Field offset: 0x1C

		public Vector2 normal
		{
			 get { } //Length: 19
		}

		public PhysicsWorld physicsWorld
		{
			 get { } //Length: 3
		}

		public Vector2 point
		{
			 get { } //Length: 19
		}

		public PhysicsShape shapeA
		{
			 get { } //Length: 5
		}

		public PhysicsShape shapeB
		{
			 get { } //Length: 5
		}

		public Vector2 get_normal() { }

		public PhysicsWorld get_physicsWorld() { }

		public Vector2 get_point() { }

		public PhysicsShape get_shapeA() { }

		public PhysicsShape get_shapeB() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct TriggerBeginEvent
	{
		private readonly PhysicsShape m_TriggerShape; //Field offset: 0x0
		private readonly PhysicsShape m_VisitorShape; //Field offset: 0x8

		public PhysicsShape triggerShape
		{
			 get { } //Length: 4
		}

		public PhysicsShape visitorShape
		{
			 get { } //Length: 5
		}

		public PhysicsShape get_triggerShape() { }

		public PhysicsShape get_visitorShape() { }

		public override string ToString() { }

	}

	[IsReadOnly]
	public struct TriggerEndEvent
	{
		private readonly PhysicsShape m_TriggerShape; //Field offset: 0x0
		private readonly PhysicsShape m_VisitorShape; //Field offset: 0x8

		public PhysicsShape triggerShape
		{
			 get { } //Length: 4
		}

		public PhysicsShape visitorShape
		{
			 get { } //Length: 5
		}

		public PhysicsShape get_triggerShape() { }

		public PhysicsShape get_visitorShape() { }

		public override string ToString() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static PreSimulateEventHandler s_PreSimulate; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static PreSimulateEventHandler s_PostSimulate; //Field offset: 0x8

	[RequiredByNativeCode]
	private static void InvokePostSimulate(PhysicsWorld world, float deltaTime) { }

	[RequiredByNativeCode]
	private static void InvokePreSimulate(PhysicsWorld world, float deltaTime) { }

	[RequiredByNativeCode]
	private static void SendBodyUpdateCallbacks(PhysicsWorld world) { }

	[RequiredByNativeCode]
	private static void SendContactCallbacks(PhysicsWorld world) { }

	[RequiredByNativeCode]
	private static bool SendContactFilterCallback(object callbackTarget, ContactFilterEvent contactFilterEvent) { }

	[RequiredByNativeCode]
	private static void SendJointThresholdCallbacks(PhysicsWorld world) { }

	[RequiredByNativeCode]
	private static bool SendPreSolveCallback(object callbackTarget, PreSolveEvent preSolveEvent) { }

	[RequiredByNativeCode]
	private static void SendTriggerCallbacks(PhysicsWorld world) { }

}
