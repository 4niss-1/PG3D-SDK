//Type is in global namespace

public class CaterpillarEngine : VehicleEngine
{
	[SerializeField]
	private WheelAxis[] wheelAxis; //Field offset: 0x178
	public float rotateOnStandTorque; //Field offset: 0x180
	public float rotateOnStandBrakeTorque; //Field offset: 0x184
	public float maxBrakeTorque; //Field offset: 0x188
	public float rotateOnMoveBrakeTorque; //Field offset: 0x18C
	public float minBrakeTorque; //Field offset: 0x190
	public float minOnStayStiffness; //Field offset: 0x194
	public float minOnMoveStiffness; //Field offset: 0x198
	public float rotateOnMoveMultiply; //Field offset: 0x19C
	public float rotateForce; //Field offset: 0x1A0
	public float rotateForceStopSpeed; //Field offset: 0x1A4

	internal virtual float 丞丐丝丑东世丂丘丌
	{
		internal get { } //Length: 13
	}

	public CaterpillarEngine() { }

	public void CalculateMotorForce(WheelCollider 专世丅世且三东丟丏, float 上丗世丂业上万丅下, float 丘丗丒与专丂东且专, float 且与丈丌丛丂七丆丘) { }

	protected virtual void 上且丘不下丝丂丗丅() { }

	protected virtual void 丏万丆七业丞丕专东() { }

	private void 丗丌丅丁丌世丂一丏() { }

	protected virtual void 丝丏世丈丘丟丅丘丄() { }

	internal virtual float 丟丄上丑万丆专丝丂() { }

}
