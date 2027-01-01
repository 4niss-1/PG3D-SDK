namespace UnityEngine.ProBuilder;

internal struct IntVec3 : IEquatable<IntVec3>
{
	public Vector3 value; //Field offset: 0x0

	public float x
	{
		 get { } //Length: 5
	}

	public float y
	{
		 get { } //Length: 6
	}

	public float z
	{
		 get { } //Length: 6
	}

	public IntVec3(Vector3 vector) { }

	public bool Equals(IntVec3 p) { }

	public bool Equals(Vector3 p) { }

	public override bool Equals(object b) { }

	public float get_x() { }

	public float get_y() { }

	public float get_z() { }

	public override int GetHashCode() { }

	public static IntVec3 op_Implicit(Vector3 p) { }

	private static int round(float v) { }

	public override string ToString() { }

}
