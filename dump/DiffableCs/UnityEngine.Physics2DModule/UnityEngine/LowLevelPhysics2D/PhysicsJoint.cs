namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsJoint : IEquatable<PhysicsJoint>
{
	public enum JointType
	{
		DistanceJoint = 0,
		IgnoreJoint = 1,
		RelativeJoint = 2,
		SliderJoint = 3,
		HingeJoint = 4,
		FixedJoint = 5,
		WheelJoint = 6,
	}

	private readonly int index1; //Field offset: 0x0
	private readonly ushort world0; //Field offset: 0x4
	private readonly ushort generation; //Field offset: 0x6

	public object callbackTarget
	{
		 get { } //Length: 55
	}

	public bool isValid
	{
		 get { } //Length: 55
	}

	public JointType jointType
	{
		 get { } //Length: 55
	}

	public override bool Equals(object obj) { }

	public bool Equals(PhysicsJoint other) { }

	public object get_callbackTarget() { }

	public bool get_isValid() { }

	public JointType get_jointType() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}
