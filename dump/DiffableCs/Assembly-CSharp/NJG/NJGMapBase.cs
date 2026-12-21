namespace NJG;

[ExecuteInEditMode]
public class NJGMapBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Action> <>9__99_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丘专丗七世丐一三丝(Action a) { }

	}

	internal class MapItemType
	{
		public bool enableInteraction; //Field offset: 0x10
		public string type; //Field offset: 0x18
		public string sprite; //Field offset: 0x20
		public string selectedSprite; //Field offset: 0x28
		public bool useCustomSize; //Field offset: 0x30
		public bool useCustomArrowSize; //Field offset: 0x31
		public bool useCustomBorderSize; //Field offset: 0x32
		public int size; //Field offset: 0x34
		public int sizeArrow; //Field offset: 0x38
		public int borderSize; //Field offset: 0x3C
		public Color color; //Field offset: 0x40
		public bool animateOnVisible; //Field offset: 0x50
		public bool showOnAction; //Field offset: 0x51
		public bool loopAnimation; //Field offset: 0x52
		public float fadeOutAfterDelay; //Field offset: 0x54
		public bool rotate; //Field offset: 0x58
		public bool updatePosition; //Field offset: 0x59
		public bool haveArrow; //Field offset: 0x5A
		public string arrowSprite; //Field offset: 0x60
		public bool folded; //Field offset: 0x68
		public int depth; //Field offset: 0x6C
		public bool deleteRequest; //Field offset: 0x70
		public int arrowDepth; //Field offset: 0x74

		public MapItemType() { }

		public void 丈上下不万万专世丒(string 且七七丏丐丘丂与丕) { }

		public void 不丟丁丕丂七三一丛(string 且七七丏丐丘丂与丕) { }

		public void 专丗且丛丙丆万七下(string 且七七丏丐丘丂与丕) { }

	}

	internal class MapLevel
	{
		public string level; //Field offset: 0x10
		public List<MapZone> zones; //Field offset: 0x18
		public bool folded; //Field offset: 0x20
		public bool itemsFolded; //Field offset: 0x21
		public bool deleteRequest; //Field offset: 0x22

		public MapLevel() { }

	}

	internal class MapZone
	{
		public string type; //Field offset: 0x10
		public Color color; //Field offset: 0x18
		public float fadeOutAfterDelay; //Field offset: 0x28
		public bool folded; //Field offset: 0x2C
		public int depth; //Field offset: 0x30
		public bool deleteRequest; //Field offset: 0x34

		public MapZone() { }

	}

	internal enum 一上东一上丛丆丞丙 : int
	{
		Skybox = 1,
		Depth = 3,
		Color = 2,
		Nothing = 4,
	}

	internal enum 丄丁业丗丙丏三下东 : int
	{
		XZDefault = 0,
		XYSideScroller = 1,
	}

	internal enum 三丌丟丄丛上丛上丁 : int
	{
		TextureMask = 0,
		ColorMask = 1,
	}

	internal enum 丌丛不丒丛丞丕丟丑 : int
	{
		General = 0,
		Icons = 1,
		Zones = 2,
		_LastDoNotUse = 3,
	}

	internal enum 业专丁丘业丟丑丁丄 : int
	{
		ARGB32 = 5,
		RGB24 = 3,
	}

	internal enum 业丕丆世一丟与丂不 : int
	{
		Once = 0,
		ScreenChange = 1,
		Dynamic = 2,
	}

	public const string VERSION; //Field offset: 0x0
	private static NJGMapBase 丘丒丌丒专万丒不七; //Field offset: 0x0
	private static GameObject 七世丏丈万且丞东丂; //Field offset: 0x8
	[SerializeField]
	public UIMiniMapBase miniMap; //Field offset: 0x20
	[SerializeField]
	public UIWorldMapBase worldMap; //Field offset: 0x28
	public Action<String> onWorldNameChanged; //Field offset: 0x30
	[SerializeField]
	public Color zoneColor; //Field offset: 0x38
	public List<MapItemType> mapItems; //Field offset: 0x48
	public List<MapLevel> levels; //Field offset: 0x50
	[SerializeField]
	public 业丕丆世一丟与丂不 renderMode; //Field offset: 0x58
	public bool persistOnLevelLoad; //Field offset: 0x5C
	public bool renderOnLevelLoad; //Field offset: 0x5D
	public bool dontDestroy; //Field offset: 0x5E
	[SerializeField]
	public float dynamicRenderTime; //Field offset: 0x60
	public 丄丁业丗丙丏三下东 orientation; //Field offset: 0x64
	public 丌丛不丒丛丞丕丟丑 screen; //Field offset: 0x68
	[SerializeField]
	public LayerMask renderLayers; //Field offset: 0x6C
	[SerializeField]
	public LayerMask boundLayers; //Field offset: 0x70
	public int iconSize; //Field offset: 0x74
	public int borderSize; //Field offset: 0x78
	public int arrowSize; //Field offset: 0x7C
	public float updateListFrequency; //Field offset: 0x80
	public float updatePositionFrequency; //Field offset: 0x84
	public float updateMapPositionFrequency; //Field offset: 0x88
	[SerializeField]
	public Vector3 customBounds; //Field offset: 0x8C
	public Vector3 customBoundsCenter; //Field offset: 0x98
	[SerializeField]
	public Bounds bounds; //Field offset: 0xA4
	public float miniMapZoom; //Field offset: 0xBC
	public float worldMapZoom; //Field offset: 0xC0
	public float miniMapTextMultiplier; //Field offset: 0xC4
	[SerializeField]
	public float pixelSize; //Field offset: 0xC8
	public bool typesFolded; //Field offset: 0xCC
	public bool zonesFolded; //Field offset: 0xCD
	public Texture2D mapTexture; //Field offset: 0xD0
	public Texture2D userMapTexture; //Field offset: 0xD8
	public bool runtimeGeneration; //Field offset: 0xE0
	public bool generateAtStart; //Field offset: 0xE1
	public Camera cameraFrustum; //Field offset: 0xE8
	public Color cameraFrustumColor; //Field offset: 0xF0
	public bool useTextureGenerated; //Field offset: 0x100
	[SerializeField]
	public FilterMode mapFilterMode; //Field offset: 0x104
	[SerializeField]
	public TextureWrapMode mapWrapMode; //Field offset: 0x108
	[SerializeField]
	public 业专丁丘业丟丑丁丄 textureFormat; //Field offset: 0x10C
	[SerializeField]
	public 一上东一上丛丆丞丙 cameraClearFlags; //Field offset: 0x110
	public Color cameraBackgroundColor; //Field offset: 0x114
	public bool transparentTexture; //Field offset: 0x124
	public bool optimize; //Field offset: 0x125
	public bool generateMipmaps; //Field offset: 0x126
	public int boundsOffset; //Field offset: 0x128
	public int layer; //Field offset: 0x12C
	public List<Action> queue; //Field offset: 0x130
	public Camera mCam; //Field offset: 0x138
	private Vector2 上丄丏业丘丑丛丕丌; //Field offset: 0x140
	private Bounds 专丈丛丟丈东不丆丌; //Field offset: 0x148
	[SerializeField]
	private string mWorldName; //Field offset: 0x160
	private string 与丐丕丞丏丅丂丝丒; //Field offset: 0x168
	private Vector3 丂丂丐丞丒丑丙下一; //Field offset: 0x170
	private Vector3 丅且下丆丘丏丄七丙; //Field offset: 0x17C
	private float 丑一上下一丛丆丞丗; //Field offset: 0x188
	private float 丐专丙丁丛丑丕丂丛; //Field offset: 0x18C
	private Thread 丏丞丄丟丆丆丙与丌; //Field offset: 0x190
	private float 业丏一丄世丗专丌丘; //Field offset: 0x198
	private Terrain[] 丕丏丘丌丏不且丌上; //Field offset: 0x1A0

	public override bool 一丞三且丞一丗三丅
	{
		 get { } //Length: 253
	}

	public float 丆上上东丛丟不万丄
	{
		 get { } //Length: 175
	}

	public static NJGMapBase 三丄丌丛丏丅与丗丏
	{
		 get { } //Length: 391
	}

	public string 下丑不丗丞不丙万且
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public Vector3 丏世丂丝丒上三业专
	{
		 get { } //Length: 206
	}

	public static GameObject 丏世丏丂世丄丑丁丐
	{
		 get { } //Length: 196
		 set { } //Length: 86
	}

	public float 丏丟丑世丗七且与且
	{
		 get { } //Length: 9
	}

	public String[] 丘丘三三一三与丘丝
	{
		 get { } //Length: 475
	}

	public float 业世丙丘丗丂世一丄
	{
		 get { } //Length: 175
	}

	public Vector3 丝丝丒东三丈上丁三
	{
		 get { } //Length: 206
	}

	public Vector2 丟丞丈不丈丑丙东丝
	{
		 get { } //Length: 143
		 set { } //Length: 8
	}

	public NJGMapBase() { }

	private void Awake() { }

	public void CalcBounds() { }

	public static T CreateAsset(string 不专丆下不丈丑下不) { }

	public void GenerateMap() { }

	public MapItemType Get(string 丟丆丆丐丝丙万丑且) { }

	public MapItemType Get(int 丟丆丆丐丝丙万丑且) { }

	public float get_aspect() { }

	public float get_elapsed() { }

	public static NJGMapBase get_instance() { }

	public override bool get_isMouseOver() { }

	public Vector3 get_mapEulers() { }

	public String[] get_mapItemTypes() { }

	public Vector3 get_mapOrigin() { }

	public Vector2 get_mapSize() { }

	public float get_ortoSize() { }

	public string get_worldName() { }

	public static GameObject get_zonesRoot() { }

	public bool GetAnimateOnAction(int 丟丆丆丐丝丙万丑且) { }

	public bool GetAnimateOnVisible(int 丟丆丆丐丝丙万丑且) { }

	public int GetArrowDepth(int 丟丆丆丐丝丙万丑且) { }

	public int GetArrowSize(int 丟丆丆丐丝丙万丑且) { }

	public int GetBorderSize(int 丟丆丆丐丝丙万丑且) { }

	public Color GetColor(int 丟丆丆丐丝丙万丑且) { }

	public bool GetCustom(int 丟丆丆丐丝丙万丑且) { }

	public bool GetCustomArrow(int 丟丆丆丐丝丙万丑且) { }

	public bool GetCustomBorder(int 丟丆丆丐丝丙万丑且) { }

	public int GetDepth(int 丟丆丆丐丝丙万丑且) { }

	public float GetFadeOutAfter(int 丟丆丆丐丝丙万丑且) { }

	public bool GetHaveArrow(int 丟丆丆丐丝丙万丑且) { }

	public bool GetInteraction(int 丟丆丆丐丝丙万丑且) { }

	public String[] GetLevels() { }

	public bool GetLoopAnimation(int 丟丆丆丐丝丙万丑且) { }

	public int GetMapItemTypeIndex(string 丟丆丆丐丝丙万丑且) { }

	public bool GetRotate(int 丟丆丆丐丝丙万丑且) { }

	public int GetSize(int 丟丆丆丐丝丙万丑且) { }

	public bool GetUpdatePosition(int 丟丆丆丐丝丙万丑且) { }

	public Color GetZoneColor(string 丈丐丑丌丕丒丏丂与, string 丒丑一且三业丗丏且) { }

	public String[] GetZones(string 丈丐丑丌丕丒丏丂与) { }

	public static bool IsInRenderLayers(GameObject 丅丆丏丄七丂丑世七, LayerMask 丗丘丐丆丛丟三丑丟) { }

	public void set_mapSize(Vector2 丒丂丐丘丂三丅丐丕) { }

	public void set_worldName(string 丒丂丐丘丂三丅丐丕) { }

	public static void set_zonesRoot(GameObject 丒丂丐丘丂三丅丐丕) { }

	public void SetTexture(Texture2D 三专不丌丛丘丏万丌) { }

	private void Start() { }

	public void UpdateBounds() { }

	public void UpdateRenderSize() { }

	private void 专丘业丙丂丏上丝丒() { }

}
