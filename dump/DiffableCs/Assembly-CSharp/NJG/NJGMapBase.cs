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

		internal void 七业万丞一丅七丐丐(Action a) { }

	}

	public class MapItemType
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

		public void 一七丑丘与丟丄丐下(string 丝下丌丒丄丏丄上丗) { }

		public void 万丆三上丑上丅世且(string 丝下丌丒丄丏丄上丗) { }

		public void 丏七丙丐丑丝业丁丟(string 丝下丌丒丄丏丄上丗) { }

	}

	public class MapLevel
	{
		public string level; //Field offset: 0x10
		public List<MapZone> zones; //Field offset: 0x18
		public bool folded; //Field offset: 0x20
		public bool itemsFolded; //Field offset: 0x21
		public bool deleteRequest; //Field offset: 0x22

		public MapLevel() { }

	}

	public class MapZone
	{
		public string type; //Field offset: 0x10
		public Color color; //Field offset: 0x18
		public float fadeOutAfterDelay; //Field offset: 0x28
		public bool folded; //Field offset: 0x2C
		public int depth; //Field offset: 0x30
		public bool deleteRequest; //Field offset: 0x34

		public MapZone() { }

	}

	public enum 一丌丛不丝丛丝丒丟
	{
		ARGB32 = 5,
		RGB24 = 3,
	}

	public enum 一丟丝丝三丑丌东丄
	{
		TextureMask = 0,
		ColorMask = 1,
	}

	public enum 丈丐一丕七三丐与丆
	{
		XZDefault = 0,
		XYSideScroller = 1,
	}

	public enum 与丈不专丛一丑丙三
	{
		Once = 0,
		ScreenChange = 1,
		Dynamic = 2,
	}

	public enum 丑丆专不丕一丈丐万
	{
		General = 0,
		Icons = 1,
		Zones = 2,
		_LastDoNotUse = 3,
	}

	public enum 世丗丏东七丂丙丞丛
	{
		Skybox = 1,
		Depth = 3,
		Color = 2,
		Nothing = 4,
	}

	public const string VERSION; //Field offset: 0x0
	private static NJGMapBase 与上丐丅丂业万丒丈; //Field offset: 0x0
	private static GameObject 丟不三与万丄丄上丂; //Field offset: 0x8
	[SerializeField]
	public UIMiniMapBase miniMap; //Field offset: 0x20
	[SerializeField]
	public UIWorldMapBase worldMap; //Field offset: 0x28
	public Action<string> onWorldNameChanged; //Field offset: 0x30
	[SerializeField]
	public Color zoneColor; //Field offset: 0x38
	public List<MapItemType> mapItems; //Field offset: 0x48
	public List<MapLevel> levels; //Field offset: 0x50
	[SerializeField]
	public 与丈不专丛一丑丙三 renderMode; //Field offset: 0x58
	public bool persistOnLevelLoad; //Field offset: 0x5C
	public bool renderOnLevelLoad; //Field offset: 0x5D
	public bool dontDestroy; //Field offset: 0x5E
	[SerializeField]
	public float dynamicRenderTime; //Field offset: 0x60
	public 丈丐一丕七三丐与丆 orientation; //Field offset: 0x64
	public 丑丆专不丕一丈丐万 screen; //Field offset: 0x68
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
	public 一丌丛不丝丛丝丒丟 textureFormat; //Field offset: 0x10C
	[SerializeField]
	public 世丗丏东七丂丙丞丛 cameraClearFlags; //Field offset: 0x110
	public Color cameraBackgroundColor; //Field offset: 0x114
	public bool transparentTexture; //Field offset: 0x124
	public bool optimize; //Field offset: 0x125
	public bool generateMipmaps; //Field offset: 0x126
	public int boundsOffset; //Field offset: 0x128
	public int layer; //Field offset: 0x12C
	public List<Action> queue; //Field offset: 0x130
	public Camera mCam; //Field offset: 0x138
	private Vector2 丌丑且丈丈丙丛不丟; //Field offset: 0x140
	private Bounds 三丞上丂东丐世七万; //Field offset: 0x148
	[SerializeField]
	private string mWorldName; //Field offset: 0x160
	private string 专丅丘丅丂丆一下丝; //Field offset: 0x168
	private Vector3 丛一丏丝东业七世三; //Field offset: 0x170
	private Vector3 丕业丑丅丌业与下丟; //Field offset: 0x17C
	private float 业丏丆丞不丄丂丌业; //Field offset: 0x188
	private float 丏东东丄三丐丗世丁; //Field offset: 0x18C
	private Thread 万上丗丑万三丗世丂; //Field offset: 0x190
	private float 东七丌丂世丙与丟与; //Field offset: 0x198
	private Terrain[] 丆上丛丕丞丆丌丕丗; //Field offset: 0x1A0

	public Vector2 丁丙专丛丘丕不七丘
	{
		 get { } //Length: 143
		 set { } //Length: 8
	}

	public Vector3 七三业丂丛不不七丞
	{
		 get { } //Length: 206
	}

	public string[] 丅丒一丕七业丝丗丁
	{
		 get { } //Length: 475
	}

	public static NJGMapBase 丆丐丗丘与丒丟丛万
	{
		 get { } //Length: 391
	}

	public string 丈上三不丕丘丐丆丁
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	public virtual bool 下丂上丐丕丆丆丁丗
	{
		 get { } //Length: 253
	}

	public static GameObject 与丂一与丆丏且世丑
	{
		 get { } //Length: 196
		 set { } //Length: 86
	}

	public float 世一不不丙丑丈世丞
	{
		 get { } //Length: 175
	}

	public float 丘丂丅丞专七下丒丛
	{
		 get { } //Length: 175
	}

	public Vector3 业丄丛丙丏丌丛丏丞
	{
		 get { } //Length: 206
	}

	public float 东与丅万三万丂丕业
	{
		 get { } //Length: 9
	}

	public NJGMapBase() { }

	private void Awake() { }

	public void CalcBounds() { }

	public static T CreateAsset(string 丑专丕丏丐丛丏丏三) { }

	public void GenerateMap() { }

	public MapItemType Get(string 丝下专丂下与丛东丏) { }

	public MapItemType Get(int 丝下专丂下与丛东丏) { }

	public float get_aspect() { }

	public float get_elapsed() { }

	public static NJGMapBase get_instance() { }

	public virtual bool get_isMouseOver() { }

	public Vector3 get_mapEulers() { }

	public string[] get_mapItemTypes() { }

	public Vector3 get_mapOrigin() { }

	public Vector2 get_mapSize() { }

	public float get_ortoSize() { }

	public string get_worldName() { }

	public static GameObject get_zonesRoot() { }

	public bool GetAnimateOnAction(int 丝下专丂下与丛东丏) { }

	public bool GetAnimateOnVisible(int 丝下专丂下与丛东丏) { }

	public int GetArrowDepth(int 丝下专丂下与丛东丏) { }

	public int GetArrowSize(int 丝下专丂下与丛东丏) { }

	public int GetBorderSize(int 丝下专丂下与丛东丏) { }

	public Color GetColor(int 丝下专丂下与丛东丏) { }

	public bool GetCustom(int 丝下专丂下与丛东丏) { }

	public bool GetCustomArrow(int 丝下专丂下与丛东丏) { }

	public bool GetCustomBorder(int 丝下专丂下与丛东丏) { }

	public int GetDepth(int 丝下专丂下与丛东丏) { }

	public float GetFadeOutAfter(int 丝下专丂下与丛东丏) { }

	public bool GetHaveArrow(int 丝下专丂下与丛东丏) { }

	public bool GetInteraction(int 丝下专丂下与丛东丏) { }

	public string[] GetLevels() { }

	public bool GetLoopAnimation(int 丝下专丂下与丛东丏) { }

	public int GetMapItemTypeIndex(string 丝下专丂下与丛东丏) { }

	public bool GetRotate(int 丝下专丂下与丛东丏) { }

	public int GetSize(int 丝下专丂下与丛东丏) { }

	public bool GetUpdatePosition(int 丝下专丂下与丛东丏) { }

	public Color GetZoneColor(string 丕丘丆丛丁丛下丈丄, string 下丄丌丙丂丅一丐丏) { }

	public string[] GetZones(string 丕丘丆丛丁丛下丈丄) { }

	public static bool IsInRenderLayers(GameObject 丛且丈丕丅上下世不, LayerMask 丛丘专丈丒东丐丝丒) { }

	public void set_mapSize(Vector2 丁丗世下七丒丑丏丒) { }

	public void set_worldName(string 丁丗世下七丒丑丏丒) { }

	public static void set_zonesRoot(GameObject 丁丗世下七丒丑丏丒) { }

	public void SetTexture(Texture2D 万丄与丁丑世丅下与) { }

	private void Start() { }

	public void UpdateBounds() { }

	public void UpdateRenderSize() { }

	private void 丏丞上丈丞丐丏丄万() { }

}
