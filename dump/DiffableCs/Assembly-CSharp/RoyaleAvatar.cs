//Type is in global namespace

public class RoyaleAvatar : MonoBehaviour
{
	public static readonly string ARM_LEFT_BONE_NAME; //Field offset: 0x0
	public static readonly string ARM_RIGHT_BONE_NAME; //Field offset: 0x8
	private static readonly string 万丏不东万丗且专丒; //Field offset: 0x10
	private static readonly string 丐丅丙世上世且万丂; //Field offset: 0x18
	private static readonly string 丄丟且丆丆丑万丛丝; //Field offset: 0x20
	private static readonly string 一业丞下丙下世业丘; //Field offset: 0x28
	private static Dictionary<String, Transform> 丛丁专东丘万万且丗; //Field offset: 0x30
	public SkinnedMeshRenderer armsMeshRenderer; //Field offset: 0x20
	public SkinnedMeshRenderer bodyMeshRenderer; //Field offset: 0x28
	public SkinnedMeshRenderer headMeshRenderer; //Field offset: 0x30
	public SkinnedMeshRenderer legsMeshRenderer; //Field offset: 0x38
	public bool EnableBackElementsWhenArmorIsOn; //Field offset: 0x40
	public GameObject[] backElements; //Field offset: 0x48
	public Texture skinTexture; //Field offset: 0x50
	public Material lowMaterial; //Field offset: 0x58
	public Renderer[] AdditionalInvisRenderers; //Field offset: 0x60
	[HideInInspector]
	public Material[] AdditionalInvisMaterials; //Field offset: 0x68
	public EffectBones[] effects; //Field offset: 0x70
	public EffectBones effectsForMutationMode; //Field offset: 0x78
	public bool useLowBodyByWeapon; //Field offset: 0x90
	public bool useEffectsOnLowDevices; //Field offset: 0x91
	public bool useEffectsOnFirstPerson; //Field offset: 0x92
	public bool NotUseLegsAndBoots; //Field offset: 0x93
	public bool UseDjinnTrailPoint; //Field offset: 0x94

	private static RoyaleAvatar() { }

	public RoyaleAvatar() { }

	internal static bool 三上丄丈丆东东丗丒(string 专东丒一七下万一且, bool 东下丘三七丝丘丛业) { }

	internal static string 上三丟丂丅丑丈下丆(string 丒丘丈丙丅三不丒丟, bool 东下丘三七丝丘丛业 = false) { }

	internal static void 专不与丁丂丈世七丂(GameObject 丞丕世万下且丌丘丙, SkinnedMeshRenderer 不丅上万下上丕丆七) { }

	internal static void 丗上世丝丐丐上专丂(SkinnedMeshRenderer 丘丘丝丏上东丛丕一, SkinnedMeshRenderer 七上业丙且丌丛丝业, Transform[] 丏业下上丗丌丐丗三 = null) { }

	internal static bool 丝与业世七万丏丄丙(string 专东丒一七下万一且, bool 东下丘三七丝丘丛业) { }

}
