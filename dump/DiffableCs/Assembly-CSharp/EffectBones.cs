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

	public EffectBones(Transform 丘与与丌丕一丙丂且, Transform 丛丕丏上丄丙丙三丏, bool 丒丘三七丁丂专丐一, bool 丁丐丂丝不丂不丛丟 = false) { }

}
