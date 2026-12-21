//Type is in global namespace

public class PhotonTransformViewPositionModel
{
	internal enum 丆万东丏下丁丂丅丈 : int
	{
		Disabled = 0,
		SynchronizeValues = 1,
		EstimateSpeedAndTurn = 2,
		FixedSpeed = 3,
	}

	internal enum 与丆世丞东业丏丐丛 : int
	{
		Disabled = 0,
		FixedSpeed = 1,
		EstimatedSpeed = 2,
		SynchronizeValues = 3,
		Lerp = 4,
	}

	public bool SynchronizeEnabled; //Field offset: 0x10
	public bool TeleportEnabled; //Field offset: 0x11
	public float TeleportIfDistanceGreaterThan; //Field offset: 0x14
	public 与丆世丞东业丏丐丛 InterpolateOption; //Field offset: 0x18
	public float InterpolateMoveTowardsSpeed; //Field offset: 0x1C
	public float InterpolateLerpSpeed; //Field offset: 0x20
	public float InterpolateMoveTowardsAcceleration; //Field offset: 0x24
	public float InterpolateMoveTowardsDeceleration; //Field offset: 0x28
	public AnimationCurve InterpolateSpeedCurve; //Field offset: 0x30
	public 丆万东丏下丁丂丅丈 ExtrapolateOption; //Field offset: 0x38
	public float ExtrapolateSpeed; //Field offset: 0x3C
	public bool ExtrapolateIncludingRoundTripTime; //Field offset: 0x40
	public int ExtrapolateNumberOfStoredPositions; //Field offset: 0x44
	public bool DrawErrorGizmo; //Field offset: 0x48

	public PhotonTransformViewPositionModel() { }

}
