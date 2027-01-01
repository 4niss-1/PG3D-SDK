//Type is in global namespace

public class RoyaleAvatar : MonoBehaviour
{
	public static readonly string ARM_LEFT_BONE_NAME; //Field offset: 0x0
	public static readonly string ARM_RIGHT_BONE_NAME; //Field offset: 0x8
	private static readonly string 丙且不丅下丆丈三上; //Field offset: 0x10
	private static readonly string 世丘丌丗与丗丄丘丘; //Field offset: 0x18
	private static readonly string 且且丗丙东丞上丗丛; //Field offset: 0x20
	private static readonly string 丁丕与丙丗专且丂丑; //Field offset: 0x28
	private static Dictionary<string, Transform> 丛七万业丄丁丟丝丆; //Field offset: 0x30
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

	internal static bool 万专丄七丝丙丟专专(string 丑不专丄下丈丗丕丞, bool 且丛丛丟上丐丞丈丝) { }

	internal static string 三丈丙不专万丞丑上(string 丟丒丟丝且丘丁与丂, bool 且丛丛丟上丐丞丈丝 = false) { }

	internal static bool 且东且七丕丈万丞上(string 丑不专丄下丈丗丕丞, bool 且丛丛丟上丐丞丈丝) { }

	internal static void 丘丛丄下七丝丑上三(SkinnedMeshRenderer 丘且丝与下丅丑丑丗, SkinnedMeshRenderer 丞世丁丆丄世业丏丕, Transform[] 丕丄世下丐七七丒丁 = null) { }

	internal static void 业丈与专专丐且丏上(GameObject 丙丁世丄不丐下丝七, SkinnedMeshRenderer 丄丝丄丞丗万丟上上) { }

}
