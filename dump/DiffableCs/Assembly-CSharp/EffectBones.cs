//Type is in global namespace

public struct EffectBones
{
	public Transform rootBone; //Field offset: 0x0
	public Transform effectTransform; //Field offset: 0x8
	public bool isArm; //Field offset: 0x10
	public bool showOnLowDevices; //Field offset: 0x11
	[Tooltip("Shows the effect regardless of RootBone. Used when disabling the body effect, when you need to show the effect on the lower body.")]
	public bool alwaysShowSkipBones; //Field offset: 0x12
	public bool disableThisWithGlider; //Field offset: 0x13

	public EffectBones(Transform 丐业业丝丈不丛丘丏, Transform 丛丂七东且丏丐世丞, bool 业丌下丑丗东丑丄丞, bool 丞下丏丅丅丐丝丌三 = false) { }

}
