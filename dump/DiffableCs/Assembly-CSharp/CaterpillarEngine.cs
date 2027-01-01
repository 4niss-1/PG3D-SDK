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

	internal override float 丒丕丛业业丁丏丈丗
	{
		 get { } //Length: 13
	}

	public CaterpillarEngine() { }

	public void CalculateMotorForce(WheelCollider 世丈与丂丙丟丁丆专, float 上丂丛上下上七丐下, float 专丞丈与世世丕丙下, float 世丂一业丛万丛下丗) { }

	protected override void 万丝丌丄丁一丕业丞() { }

	private void 丌丛丙且丅丅世与丞() { }

	internal override float 丗丒上丑下丄丒丐丟() { }

	protected override void 丗丝丅丏丛丌七东丒() { }

	protected override void 丕丝东下专万与丕丅() { }

}
