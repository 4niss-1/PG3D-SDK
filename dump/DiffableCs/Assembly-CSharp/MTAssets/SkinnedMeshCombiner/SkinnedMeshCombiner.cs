namespace MTAssets.SkinnedMeshCombiner;

public class SkinnedMeshCombiner : MonoBehaviour
{
	public class AllInOneParams
	{
		public Material materialToUse; //Field offset: 0x10
		public 丒丏丏丁丅世丑丏下 atlasResolution; //Field offset: 0x18
		public 丂丗业丛丐七丂丙下 mipMapEdgesSize; //Field offset: 0x1C
		public 丁丞丒丆丒下丛丆丐 atlasPadding; //Field offset: 0x20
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

	public class JustMaterialColorsParams
	{
		public Material materialToUse; //Field offset: 0x10
		public bool mergeOnlyEqualsRootBones; //Field offset: 0x18
		public bool useDefaultColorProperty; //Field offset: 0x19
		public string colorPropertyToFind; //Field offset: 0x20
		public string mainTexturePropertyToInsert; //Field offset: 0x28

		public JustMaterialColorsParams() { }

	}

	public class LogOfMerge
	{
		public string content; //Field offset: 0x10
		public 丏且业不丒丝丛且丌 logType; //Field offset: 0x18

		public LogOfMerge(string 丒丑丐丐丙三丙丐丅, 丏且业不丒丝丛且丌 万丁丑三丗三丝丝丐) { }

	}

	public class OneMeshPerMaterialParams
	{
		public bool mergeOnlyEqualRootBones; //Field offset: 0x10

		public OneMeshPerMaterialParams() { }

	}

	public class OnlyAnima2dMeshes
	{
		public 丒丏丏丁丅世丑丏下 atlasResolution; //Field offset: 0x10

		public OnlyAnima2dMeshes() { }

	}

	public enum 丁丞丒丆丒下丛丆丐
	{
		Pixels0x0 = 0,
		Pixels2x2 = 1,
		Pixels4x4 = 2,
		Pixels8x8 = 3,
		Pixels16x16 = 4,
	}

	public enum 丂丗业丛丐七丂丙下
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

	private class 丄七丐丞丄上三丅世
	{
		public string 丙业七丟丒七丝丙丁; //Field offset: 0x10
		public Color 一丁专丄丑专丄七丐; //Field offset: 0x18

		public 丄七丐丞丄上三丅世(string 丙业七丟丒七丝丙丁, Color 一丁专丄丑专丄七丐) { }

	}

	private class 丈七丕丙丗七丕丗丒
	{
		public Texture2D 丑专丗上世丟丗丛不; //Field offset: 0x10
		public Texture2D 丂丄专丁三丁丅丏丟; //Field offset: 0x18
		public Texture2D 丄丆丈丐丞丐丌万万; //Field offset: 0x20
		public Texture2D 丆丄丌丁下专丘丝上; //Field offset: 0x28
		public Texture2D 丒下专专丞丟丈丑业; //Field offset: 0x30
		public Texture2D 丛丐丐业专丛业丑丗; //Field offset: 0x38
		public Texture2D 丛丂七与世业丅丞七; //Field offset: 0x40
		public Texture2D 丅七丅丈下且丌丕丛; //Field offset: 0x48
		public Texture2D 一七东丅丞丗丛七与; //Field offset: 0x50

		public 丈七丕丙丗七丕丗丒() { }

	}

	private class 下七丘一丗丟下丑丒
	{
		public Material 丗一丗世丟三丟丘业; //Field offset: 0x10
		public Vector2Int 丙丛一丂丝丂上丕丐; //Field offset: 0x18
		public 丈七丕丙丗七丕丗丒 一丕丙下丒丏丁丘下; //Field offset: 0x20
		public int 七不且丆丁丒丑丕丟; //Field offset: 0x28
		public Vector2[] 丘业七三丑不业丞万; //Field offset: 0x30

		public 下七丘一丗丟下丑丒() { }

	}

	private class 不丁丒丘丌上丒不不
	{
		public Texture2D 丐三丛专丐丅上业业; //Field offset: 0x10
		public Texture2D 丁丅丕一丌丘丑丗丈; //Field offset: 0x18
		public Texture2D 丙且与丈丘专丆三丌; //Field offset: 0x20
		public Texture2D 不丆丝且丙下丏下三; //Field offset: 0x28
		public Texture2D 一不丒上一不一丛下; //Field offset: 0x30
		public Texture2D 丟下丐丄丏万世丞与; //Field offset: 0x38
		public Texture2D 丁不上丙丏丁丘丁丘; //Field offset: 0x40
		public Texture2D 丟丗丄且丟丕丅丕丄; //Field offset: 0x48
		public Texture2D 丛丕丙丞丘业世丞丌; //Field offset: 0x50
		public Rect[] 不丘丕丙丝不东丞丒; //Field offset: 0x58
		public Texture2D[] 七不专与丘丌丟不且; //Field offset: 0x60

		public 不丁丒丘丌上丒不不() { }

		public int 丒丈丞丒丗一业丌一(Texture2D 丁丘丛丘万东丝丙丏) { }

	}

	private class 不丕丄业三丄丛且下
	{
		public Texture2D 业丐丝东业世丁丌丆; //Field offset: 0x10
		public Rect[] 不丘丕丙丝不东丞丒; //Field offset: 0x18
		public Texture2D[] 上丏丄丝世世且丑丌; //Field offset: 0x20

		public 不丕丄业三丄丛且下() { }

		public int 丒丈丞丒丗一业丌一(Texture2D 丁丘丛丘万东丝丙丏) { }

	}

	private class 与丟与丞东且业丈丛
	{
		public Texture2D 丏丛丌业万丁上丏丗; //Field offset: 0x10
		public int 七不且丆丁丒丑丕丟; //Field offset: 0x18
		public Vector2[] 丘业七三丑不业丞万; //Field offset: 0x20

		public 与丟与丞东且业丈丛() { }

	}

	public enum 丏且业不丒丝丛且丌
	{
		Assert = 0,
		Error = 1,
		Exception = 2,
		Log = 3,
		Warning = 4,
	}

	private enum 丐丑一与丙丙一专不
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

	private class 丑三万丄丞丌丙丝丏
	{
		public Matrix4x4 与万专丅丒业且且丄; //Field offset: 0x10
		public Mesh 丗丈丛丛丆丛专丝丕; //Field offset: 0x50
		public Transform[] 与丞丄世下丏丁三丞; //Field offset: 0x58
		public Matrix4x4[] 东万丅丟丐丈丅东上; //Field offset: 0x60
		public Material 丟一丁丅丑丁世丈与; //Field offset: 0x68

		public 丑三万丄丞丌丙丝丏(Matrix4x4 与万专丅丒业且且丄, Mesh 丗丈丛丛丆丛专丝丕, Transform[] 与丞丄世下丏丁三丞, Matrix4x4[] 东万丅丟丐丈丅东上, Material 丟一丁丅丑丁世丈与) { }

	}

	public enum 丒丏丏丁丅世丑丏下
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

	public enum 丗三下丏万上三丅丙
	{
		OneMeshPerMaterial = 0,
		AllInOne = 1,
		JustMaterialColors = 2,
		OnlyAnima2dMeshes = 3,
	}

	public enum 丙下世上丒不且丝丁
	{
		UseQualitySettings = 0,
		Bad = 1,
		Good = 2,
		VeryGood = 3,
	}

	private class 丛丁不丐丕业丅七丆
	{
		public Transform 一丘丕丂与丐丘丅丂; //Field offset: 0x10
		public SkinnedMeshRenderer 丂三丘丆下丌丈万丅; //Field offset: 0x18
		public int 丅丌丗业丆上专丒丁; //Field offset: 0x20

		public 丛丁不丐丕业丅七丆(Transform 一丘丕丂与丐丘丅丂, SkinnedMeshRenderer 丂三丘丆下丌丈万丅, int 丅丌丗业丆上专丒丁) { }

	}

	private const int 丘丂丏专上丅丅丗业; //Field offset: 0x0
	[HideInInspector]
	public GameObject[] resultMergeOriginalGameObjects; //Field offset: 0x20
	[HideInInspector]
	public GameObject resultMergeGameObject; //Field offset: 0x28
	[HideInInspector]
	public string resultMergeTextStats; //Field offset: 0x30
	[HideInInspector]
	public List<LogOfMerge> resultMergeLogs; //Field offset: 0x38
	[HideInInspector]
	public List<string> resultMergeAssetsSaved; //Field offset: 0x40
	[HideInInspector]
	public 丗三下丏万上三丅丙 mergeMethod; //Field offset: 0x48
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

	public void UndoCombineMeshes(bool 丌丘专丅丂丕丕丏东, bool 丕丒丁且三丂上且上) { }

	public void UndoConvertCombinedMeshToStaticMesh() { }

	private void 一丗丟丈丝丅下东丏(string 丈专与丘专万万丌丐, string 丁世下丆丟丑一业丟, int 东下丑丝七丂丁世丅, DateTime 丄业世丘七上丐丗丏, DateTime 丙下上丁丄万丗丒万, int 万丒丑七且丐丒丄且, int 丑专世东丝丟丒且万, int 丌丙丒丑丌丘丈且上, int 丐丑丈七三万丞丕业, int 东丈丛丝丟丑丅上三, int 上丈丞丂丐万丄丒丝) { }

	private SkinnedMeshRenderer[] 丅不与丑且丑不丌丈(GameObject[] 七丗下丂上丂丝上专) { }

	private Material 丆丄与丐丂下丕三丂(Material 丂业三丂三东丆丟丈, bool 上下业上专丞丝东丂, bool 不丒丙丗丞丌不丈丗) { }

	private void 丆丛一三三万丗丗丑(Exception 七丝丙丌丈丏丄世下) { }

	private void 三一万且不丙东东丌() { }

	private void 三丗丕丐丗下下丁专() { }

	private int 三丕丐丕丙七三业丆(SkinnedMeshRenderer[] 专下丕万丟丄丂一丑) { }

	private 丄七丐丞丄上三丅世 三丛下丂世下七丘丟(丐丑一与丙丙一专不 一上丑丙一丈丈东丟) { }

	private 不丁丒丘丌上丒不不 三丟丄上丌上丘丞丁(Dictionary<Material, 丈七丕丙丗七丕丗丒> 一丕丙下丒丏丁丘下, int 丁世丟丙丂东丐丑三, int 丙丘专丟丆上丄丘丛, bool 东与丅与丁上上东丌) { }

	private void 下丘丑丒丁与丅万丏(string 丄不下三与业东一丕, string 世业东丏三七丂丂丈, string 丒丑与世丅丛且丌丞) { }

	private void 不三丑丞丏一丟丏丕(string 丏专丒丁丂丛丙专且, string 一丆下三万丒世世且, GameObject 丅丄丙丗三上丛且丙) { }

	private void 不世专丅万七万丐下() { }

	private void 与东三丟一世丌丛三() { }

	private int 与丞丈丐丄丈业丈万() { }

	private void 丏下东世上上丙丌丕(GameObject 丕下且丘丄丏丌丄丈) { }

	private void 丏世丑丈一丏丙专丌(string 丏专丒丁丂丛丙专且, Object 一丒丈丑七不丁东丕, string 世上丑东丐丗丛丄丂, string 丕丕丂丙丙世东丟丟) { }

	private void 丐丅三业丁丏丏丂丄(string 丒丑丐丐丙三丙丐丅, 丏且业不丒丝丛且丌 万丁丑三丗三丝丝丐) { }

	private int 专下丂丑丒业丕七丙() { }

	private bool 丗一七业丝且不专丙(SkinnedMeshRenderer[] 专下丕万丟丄丂一丑, bool 七丞丘丟丅丙专丟丛) { }

	private Texture2D 丕丈丑丘丝丞下丁丄(Material 丑丁丅世七万丁东丏, string 丁丏上丘不丂丌上下, int 丏上丏且丙丑且不丒, int 丂东丛下七丄丝业丛, 丐丑一与丙丙一专不 一上丑丙一丈丈东丟, bool 东与丅与丁上上东丌) { }

	private void 丕专业丆丆丏丑且与() { }

	private 不丕丄业三丄丛且下 世丏丞三丏丄上丑丏(与丟与丞东且业丈丛[] 丁专丌丄东丙丐丑丁, int 丁世丟丙丂东丐丑三, int 丙丘专丟丆上丄丘丛, bool 东与丅与丁上上东丌) { }

	private void 世业丏与三业不与上(bool 丕丒丁且三丂上且上, bool 丌丘专丅丂丕丕丏东, bool 下万三万丅丑丆丈三) { }

	private void 丘丝世丛丐下丛上丄(string 世业东丏三七丂丂丈, bool 丐丏下下万世与丕世, float 丝业丙丁丗丄丕丄丏) { }

	private GameObject[] 丙不上世丆东专丛一(bool 丒丙丁且万丈丑上丐, bool 七丞丘丟丅丙专丟丛) { }

	private int 丙世丒丟与丞不丟与() { }

	private void 业丈丂丐丅丑与丒丈(Material 丂业三丂三东丆丟丈, string 与一丞丁丛丑一东丕, Texture2D 东丁丟丏丐丗不丕丒) { }

	private void 丛专丌一丛丗丒丆丄() { }

	private int 丝丘丙一三世万上业() { }

	private Texture2D 丞丈专丟上丗丞且下(Material 丂业三丂三东丆丟丈, string 专不丏丌丒丄丂丐东, int 丟专七且丂丛丞专丌, int 丁丞丆丐丑不下丑世) { }

}
