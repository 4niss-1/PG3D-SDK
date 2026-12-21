namespace MTAssets.SkinnedMeshCombiner;

public class SkinnedMeshCombiner : MonoBehaviour
{
	internal class AllInOneParams
	{
		public Material materialToUse; //Field offset: 0x10
		public 与丕丛丒丏丅且丙上 atlasResolution; //Field offset: 0x18
		public 万丒丝丐三丙丂丕东 mipMapEdgesSize; //Field offset: 0x1C
		public 三不七下丁丏世一三 atlasPadding; //Field offset: 0x20
		public bool mergeTiledTextures; //Field offset: 0x24
		public bool mergeOnlyEqualsRootBones; //Field offset: 0x25
		public bool useDefaultMainTextureProperty; //Field offset: 0x26
		public string mainTexturePropertyToFind; //Field offset: 0x28
		public string mainTexturePropertyToInsert; //Field offset: 0x30
		public bool metallicMapSupport; //Field offset: 0x38
		public string metallicMapPropertyToFind; //Field offset: 0x40
		public string metallicMapPropertyToInsert; //Field offset: 0x48
		public bool specularMapSupport; //Field offset: 0x50
		public string specularMapPropertyToFind; //Field offset: 0x58
		public string specularMapPropertyToInsert; //Field offset: 0x60
		public bool normalMapSupport; //Field offset: 0x68
		public string normalMapPropertyToFind; //Field offset: 0x70
		public string normalMapPropertyToInsert; //Field offset: 0x78
		public bool normalMap2Support; //Field offset: 0x80
		public string normalMap2PropertyFind; //Field offset: 0x88
		public string normalMap2PropertyToInsert; //Field offset: 0x90
		public bool heightMapSupport; //Field offset: 0x98
		public string heightMapPropertyToFind; //Field offset: 0xA0
		public string heightMapPropertyToInsert; //Field offset: 0xA8
		public bool occlusionMapSupport; //Field offset: 0xB0
		public string occlusionMapPropertyToFind; //Field offset: 0xB8
		public string occlusionMapPropertyToInsert; //Field offset: 0xC0
		public bool detailAlbedoMapSupport; //Field offset: 0xC8
		public string detailMapPropertyToFind; //Field offset: 0xD0
		public string detailMapPropertyToInsert; //Field offset: 0xD8
		public bool detailMaskSupport; //Field offset: 0xE0
		public string detailMaskPropertyToFind; //Field offset: 0xE8
		public string detailMaskPropertyToInsert; //Field offset: 0xF0
		public bool pinkNormalMapsFix; //Field offset: 0xF8

		public AllInOneParams() { }

	}

	internal class JustMaterialColorsParams
	{
		public Material materialToUse; //Field offset: 0x10
		public bool mergeOnlyEqualsRootBones; //Field offset: 0x18
		public bool useDefaultColorProperty; //Field offset: 0x19
		public string colorPropertyToFind; //Field offset: 0x20
		public string mainTexturePropertyToInsert; //Field offset: 0x28

		public JustMaterialColorsParams() { }

	}

	internal class LogOfMerge
	{
		public string content; //Field offset: 0x10
		public 一丛丘丌丞丛丁上丏 logType; //Field offset: 0x18

		public LogOfMerge(string 且三专不丗不丄下丙, 一丛丘丌丞丛丁上丏 万丄下丈丂三万丒世) { }

	}

	internal class OneMeshPerMaterialParams
	{
		public bool mergeOnlyEqualRootBones; //Field offset: 0x10

		public OneMeshPerMaterialParams() { }

	}

	internal class OnlyAnima2dMeshes
	{
		public 与丕丛丒丏丅且丙上 atlasResolution; //Field offset: 0x10

		public OnlyAnima2dMeshes() { }

	}

	internal enum 一丛丘丌丞丛丁上丏 : int
	{
		Assert = 0,
		Error = 1,
		Exception = 2,
		Log = 3,
		Warning = 4,
	}

	private class 丂三丁与不丙丒世七
	{
		public Matrix4x4 三万丙丘不上丞业七; //Field offset: 0x10
		public Mesh 丁专专不下丆丛丝丒; //Field offset: 0x50
		public Transform[] 丗丌七丈丂业上丌丌; //Field offset: 0x58
		public Matrix4x4[] 丝丌丂三与与丗丐一; //Field offset: 0x60
		public Material 下丁丒下丙丙丅丏丏; //Field offset: 0x68

		public 丂三丁与不丙丒世七(Matrix4x4 三万丙丘不上丞业七, Mesh 丁专专不下丆丛丝丒, Transform[] 丗丌七丈丂业上丌丌, Matrix4x4[] 丝丌丂三与与丗丐一, Material 下丁丒下丙丙丅丏丏) { }

	}

	internal enum 丂丕丞七丌丑丐丗专 : int
	{
		OneMeshPerMaterial = 0,
		AllInOne = 1,
		JustMaterialColors = 2,
		OnlyAnima2dMeshes = 3,
	}

	internal enum 万丒丝丐三丙丂丕东 : int
	{
		Pixels0x0 = 0,
		Pixels16x16 = 1,
		Pixels32x32 = 2,
		Pixels64x64 = 3,
		Pixels128x128 = 4,
		Pixels256x256 = 5,
		Pixels512x512 = 6,
		Pixels1024x1024 = 7,
	}

	private class 三丁丈丅丁不丒三丑
	{
		public Texture2D 万三丘上丘丙七丙丟; //Field offset: 0x10
		public Texture2D 上丐丁丁丌丆丄丕丏; //Field offset: 0x18
		public Texture2D 专丆上且与丗丑下丟; //Field offset: 0x20
		public Texture2D 丙丅上丗丛丗丝与专; //Field offset: 0x28
		public Texture2D 丗下不丞丘丆业丘三; //Field offset: 0x30
		public Texture2D 丞万丅一丞万丅业万; //Field offset: 0x38
		public Texture2D 丞专与东三丕丁丗与; //Field offset: 0x40
		public Texture2D 世丐一东丄丗七东丁; //Field offset: 0x48
		public Texture2D 丄世与上丙下丛丆专; //Field offset: 0x50

		public 三丁丈丅丁不丒三丑() { }

	}

	internal enum 三不七下丁丏世一三 : int
	{
		Pixels0x0 = 0,
		Pixels2x2 = 1,
		Pixels4x4 = 2,
		Pixels8x8 = 3,
		Pixels16x16 = 4,
	}

	private class 上丗丄丏丏丕七与丐
	{
		public Material 丏与丆丁世一丅丂丌; //Field offset: 0x10
		public Vector2Int 丂万丁丕一业上东七; //Field offset: 0x18
		public 三丁丈丅丁不丒三丑 东丅丗下七业下世丒; //Field offset: 0x20
		public int 丏丑专与世东丒业丟; //Field offset: 0x28
		public Vector2[] 且丂丛丏丝丝丆丌专; //Field offset: 0x30

		public 上丗丄丏丏丕七与丐() { }

	}

	internal enum 不七丅丅业三丗丂不 : int
	{
		UseQualitySettings = 0,
		Bad = 1,
		Good = 2,
		VeryGood = 3,
	}

	private class 不专且七世且且丟七
	{
		public string 七丞上丑万丗丘与专; //Field offset: 0x10
		public Color 丌丆丗丙专丄东与丕; //Field offset: 0x18

		public 不专且七世且且丟七(string 七丞上丑万丗丘与专, Color 丌丆丗丙专丄东与丕) { }

	}

	internal enum 与丕丛丒丏丅且丙上 : int
	{
		Pixels32x32 = 0,
		Pixels64x64 = 1,
		Pixels128x128 = 2,
		Pixels256x256 = 3,
		Pixels512x512 = 4,
		Pixels1024x1024 = 5,
		Pixels2048x2048 = 6,
		Pixels4096x4096 = 7,
		Pixels8192x8192 = 8,
	}

	private class 丐专丛丝丂丒丟丕丂
	{
		public Transform 丌丁丘丁与丞丅上三; //Field offset: 0x10
		public SkinnedMeshRenderer 丛丙丈丘丌世丌丗丂; //Field offset: 0x18
		public int 丂三丞不丗丆丙丒丗; //Field offset: 0x20

		public 丐专丛丝丂丒丟丕丂(Transform 丌丁丘丁与丞丅上三, SkinnedMeshRenderer 丛丙丈丘丌世丌丗丂, int 丂三丞不丗丆丙丒丗) { }

	}

	private class 丘丞丕东丙丅丅东丞
	{
		public Texture2D 丘丞丐丅丞丝万业世; //Field offset: 0x10
		public Texture2D 丄丌且丑丁业七丁丈; //Field offset: 0x18
		public Texture2D 丆世丅丄不丞丅业一; //Field offset: 0x20
		public Texture2D 丄丗上丑丂丌丄丝丗; //Field offset: 0x28
		public Texture2D 丆专一丒七不丅下丗; //Field offset: 0x30
		public Texture2D 丙丑下丈丗丆东丏东; //Field offset: 0x38
		public Texture2D 七丌下丅丙丕世丅丂; //Field offset: 0x40
		public Texture2D 丞丐丟丝丟七丕丗丁; //Field offset: 0x48
		public Texture2D 丟丟丏业丏且丒且不; //Field offset: 0x50
		public Rect[] 丌丕丏上丁丞专专丄; //Field offset: 0x58
		public Texture2D[] 东丛丟丐丑世东丐丌; //Field offset: 0x60

		public 丘丞丕东丙丅丅东丞() { }

		public int 丝丌业丛丏丑三丞且(Texture2D 三不世丛丟丄丘专丙) { }

	}

	private class 东东丝下丄丁丐丒丙
	{
		public Texture2D 且丙一不且三丌丙丁; //Field offset: 0x10
		public Rect[] 丌丕丏上丁丞专专丄; //Field offset: 0x18
		public Texture2D[] 世且万丐丌丁上专东; //Field offset: 0x20

		public 东东丝下丄丁丐丒丙() { }

		public int 丝丌业丛丏丑三丞且(Texture2D 三不世丛丟丄丘专丙) { }

	}

	private enum 丟丑丆丌丞丒丅丙一 : int
	{
		MainTexture = 0,
		MetallicMap = 1,
		SpecularMap = 2,
		NormalMap = 3,
		HeightMap = 4,
		OcclusionMap = 5,
		DetailMap = 6,
		DetailMask = 7,
	}

	private class 丟丞丑专东丞丟丝丆
	{
		public Texture2D 丒与丘丏三丘丌丝万; //Field offset: 0x10
		public int 丏丑专与世东丒业丟; //Field offset: 0x18
		public Vector2[] 且丂丛丏丝丝丆丌专; //Field offset: 0x20

		public 丟丞丑专东丞丟丝丆() { }

	}

	private const int 丒丕万丗丐专丆世丗; //Field offset: 0x0
	[HideInInspector]
	public GameObject[] resultMergeOriginalGameObjects; //Field offset: 0x20
	[HideInInspector]
	public GameObject resultMergeGameObject; //Field offset: 0x28
	[HideInInspector]
	public string resultMergeTextStats; //Field offset: 0x30
	[HideInInspector]
	public List<LogOfMerge> resultMergeLogs; //Field offset: 0x38
	[HideInInspector]
	public List<String> resultMergeAssetsSaved; //Field offset: 0x40
	[HideInInspector]
	public 丂丕丞七丌丑丐丗专 mergeMethod; //Field offset: 0x48
	[HideInInspector]
	public OneMeshPerMaterialParams oneMeshPerMaterialParams; //Field offset: 0x50
	[HideInInspector]
	public JustMaterialColorsParams justMaterialColorsParams; //Field offset: 0x58
	[HideInInspector]
	public AllInOneParams allInOneParams; //Field offset: 0x60
	[HideInInspector]
	public OnlyAnima2dMeshes onlyAnima2dMeshes; //Field offset: 0x68
	[HideInInspector]
	public bool compatibilityMode; //Field offset: 0x70
	[HideInInspector]
	public bool combineInactives; //Field offset: 0x71
	[HideInInspector]
	public bool combineOnStart; //Field offset: 0x72
	[HideInInspector]
	public bool convertCombinedMeshToStaticOnStart; //Field offset: 0x73
	[HideInInspector]
	public bool ignoreBlendshapes; //Field offset: 0x74
	[HideInInspector]
	public string nameOfThisMerge; //Field offset: 0x78
	[HideInInspector]
	public List<GameObject> gameObjectsToIgnore; //Field offset: 0x80
	[HideInInspector]
	public bool saveDataInAssets; //Field offset: 0x88
	[HideInInspector]
	public bool savePrefabOfMerge; //Field offset: 0x89
	[HideInInspector]
	public string nameOfPrefabOfMerge; //Field offset: 0x90
	[HideInInspector]
	public bool launchConsoleLogs; //Field offset: 0x98
	[HideInInspector]
	public bool highlightUvVertices; //Field offset: 0x99
	public UnityEvent onCombineMeshs; //Field offset: 0xA0
	public UnityEvent onUndoCombineMeshs; //Field offset: 0xA8

	public SkinnedMeshCombiner() { }

	public void CombineMeshes() { }

	public GameObject ConvertCombinedMeshToStaticMesh() { }

	public GameObject GetCombinedMeshConvertedToStatic() { }

	public SkinnedMeshRenderer GetCombinedMeshSkinnedMeshRenderer() { }

	public bool isCombiendMeshesConvertedToStatic() { }

	public bool isMeshesCombined() { }

	private void Start() { }

	public void UndoCombineMeshes(bool 七丘三与不丗丂丑专, bool 上丅丑专丌丁七上一) { }

	public void UndoConvertCombinedMeshToStaticMesh() { }

	private void 丂丕不丄且丐世与丆() { }

	private void 丆上丈万不丏丗丙丑(bool 上丅丑专丌丁七上一, bool 七丘三与不丗丂丑专, bool 丐三丄下丛丗丟且丆) { }

	private int 丆专业丛丏丘东丈七() { }

	private void 下丈丒万丑丒丌丛丈() { }

	private int 下丌丌与丏万丛丞与() { }

	private void 丌丏业丕丒丏丝东丘(string 万东且丌丘与丄三丐, string 丐业三三丛丙丗丁丟, GameObject 专丟丒专不下丈丙丞) { }

	private 东东丝下丄丁丐丒丙 不业丘丆丆丌一上东(丟丞丑专东丞丟丝丆[] 上东世丒丕丅专丞东, int 丏业丗不丑丈东丕三, int 丕丂丒三且丘丙丄东, bool 丙与丌丂专丁不世一) { }

	private Texture2D 不东丈丘万丈上丑下(Material 丏丐东三三下七不丛, string 丒与丐丂丏丄下丏且, int 丏专丐丗七东且东丅, int 丈丅丐不丂丝丘丘丌, 丟丑丆丌丞丒丅丙一 专下上丅丘下丒丏丒, bool 丙与丌丂专丁不世一) { }

	private GameObject[] 与丆丛丛丞七丝万丟(bool 丑丅东东下专丕丐七, bool 上丌丑且丒丑丙业丅) { }

	private 丘丞丕东丙丅丅东丞 丏丐七业三世丄万下(Dictionary<Material, 三丁丈丅丁不丒三丑> 东丅丗下七业下世丒, int 丏业丗不丑丈东丕三, int 丕丂丒三且丘丙丄东, bool 丙与丌丂专丁不世一) { }

	private void 丐七丑丕丂丕丆上丒(string 且三专不丗不丄下丙, 一丛丘丌丞丛丁上丏 万丄下丈丂三万丒世) { }

	private void 丐丞丕丐业丙丒与丄(string 万东且丌丘与丄三丐, object 丕丌东丈与丅丙丁丟, string 丅一丐三万丑专丈丂, string 丗不丟丏丟上丑业丗) { }

	private void 丑七丙且丝丈下丒与() { }

	private void 丑丑丁专三三丟丟丛(Material 丑丁三丞三丝丝丂丕, string 丙丟丁三三丝丌一万, Texture2D 上丗丛与丏丌东丗丟) { }

	private void 丑世丕下三且不丏世(string 丈丗丑丘丆丙七与万, string 与丏丂万一丌不万丂, string 七七上且不丒丐万且) { }

	private void 丒丐万不丐下三丌且(GameObject 丒丑丈丞丐丗丁不不) { }

	private Texture2D 丒丝一丕丕与七丛一(Material 丑丁三丞三丝丝丂丕, string 丘万丕丙丏不不丙丂, int 业丙丕丒丈东万丙丘, int 丗丕丒丏业丐三丗丟) { }

	private void 专七丟世丅丄丟丑丞(string 与丏丂万一丌不万丂, bool 丟丕丝丏丏丞一世七, float 丟丁丆丗丆丂丆与丐) { }

	private 不专且七世且且丟七 专万丂世丛丛丐不丙(丟丑丆丌丞丒丅丙一 专下上丅丘下丒丏丒) { }

	private void 专三丝下专丅丛世业() { }

	private int 丗万丅丙业业丆且丂() { }

	private bool 且丈业下丘丁丁丏下(SkinnedMeshRenderer[] 丙丏东丏且丝业丏丂, bool 上丌丑且丒丑丙业丅) { }

	private void 且且丝丕丂丗三丐七(string 上丞东丏东丒丄一丏, string 七丁丄丗且世不与一, int 丑丄丅丕丒丗一丞且, DateTime 丙不丅上丈丙下丙万, DateTime 七丗丏丒丗三丅东下, int 丒丈丙丙丆上丅丑丁, int 丑丙丕丅与专三丏丂, int 丟一丟一丘丐东丛丌, int 丄与东丂丄丟业丛丘, int 世且丁丑丞丂丒丌世, int 丙世与世丒世七丕三) { }

	private void 世专且丘丒丁丟丐丁() { }

	private void 丘且下专丑下丁一丆(Exception 一丘下丝世上丂业丗) { }

	private void 丙且丏丒专丌丐丁丟() { }

	private SkinnedMeshRenderer[] 东万丝丏丒业与上万(GameObject[] 丁且且与丒丄专丑丟) { }

	private Material 东丌七丅万丗丘丆业(Material 丑丁三丞三丝丝丂丕, bool 专丌丈丗丂下丁东丕, bool 丏丙且世丙丅丝丒一) { }

	private int 丞丁东东丌丂丏丗丂() { }

	private int 丞丝丁丌丕丂丑丅万(SkinnedMeshRenderer[] 丙丏东丏且丝业丏丂) { }

}
