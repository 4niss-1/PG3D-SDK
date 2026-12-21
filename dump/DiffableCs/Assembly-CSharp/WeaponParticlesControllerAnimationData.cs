//Type is in global namespace

public class WeaponParticlesControllerAnimationData
{
	internal enum 不丈丄丄且上丂丒丄 : int
	{
		EnableOnlyOnAnimations = 0,
		DisableOnlyOnAnimations = 1,
	}

	public List<ParticleSystem> particles; //Field offset: 0x10
	public List<GameObject> gameObjects; //Field offset: 0x18
	public 不丈丄丄且上丂丒丄 activeSelfType; //Field offset: 0x20
	public List<String> animationList; //Field offset: 0x28
	public bool UseObjectForSynchronizeActivity; //Field offset: 0x30
	public GameObject ObjectForSynchronizeActivity; //Field offset: 0x38

	public WeaponParticlesControllerAnimationData() { }

}
