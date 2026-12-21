//Type is in global namespace

public class MiniMapController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丗丂丄丑丘上世丕丗 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MiniMapController <>4__this; //Field offset: 0x20
		public Transform playerIcon; //Field offset: 0x28
		public float scaleSpeed; //Field offset: 0x30
		public float maxScale; //Field offset: 0x34
		private float <scale>5__2; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丗丂丄丑丘上世丕丗(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 丗万专丕丕与三丟七
	{
		public Int32[] types; //Field offset: 0x10

		public 丗万专丕丕与三丟七() { }

		internal bool 丘丕世丏丁下丘丏丄(NJGMapItem mapItem) { }

	}

	private const float 七丟丗专丐丁丈丛与; //Field offset: 0x0
	private const float 丁丛丆丘业下丝丞丞; //Field offset: 0x0
	private const float 三丌丛下丏丂与下世; //Field offset: 0x0
	private static readonly int 三丏丅七丅且丝丐丑; //Field offset: 0x0
	private const float 万上丏丗丂且丙三专; //Field offset: 0x0
	private static readonly int 丕丒专丙丈东东丑丙; //Field offset: 0x4
	private static readonly int 三丗东丒万丂丄丐七; //Field offset: 0x8
	[SerializeField]
	private NJGMap mapInstance; //Field offset: 0x20
	[Header("MiniMap Base")]
	[SerializeField]
	private UIWidget miniMapWidget; //Field offset: 0x28
	[SerializeField]
	private UISprite miniMapSpriteRenderQueue; //Field offset: 0x30
	[SerializeField]
	private UISprite miniMapSafePathSpriteRenderQueue; //Field offset: 0x38
	[SerializeField]
	private UISprite miniMapDangerPathSpriteRenderQueue; //Field offset: 0x40
	[SerializeField]
	private UISprite miniMapShuttlePathSpriteRenderQueue; //Field offset: 0x48
	[Header("WorldMap Base")]
	[SerializeField]
	private UIWidget worldMapWidget; //Field offset: 0x50
	[SerializeField]
	private UISprite worldMapSpriteRenderQueue; //Field offset: 0x58
	[SerializeField]
	private UISprite worldMapSafePathSpriteRenderQueue; //Field offset: 0x60
	[SerializeField]
	private UISprite worldMapDangerPathSpriteRenderQueue; //Field offset: 0x68
	[SerializeField]
	private UISprite worldMapShuttlePathSpriteRenderQueue; //Field offset: 0x70
	[Header("Safe Paths")]
	[SerializeField]
	private LineRenderer miniMapSafePathRenderer; //Field offset: 0x78
	[SerializeField]
	private LineRenderer worldMapSafePathRenderer; //Field offset: 0x80
	[Header("Danger Paths")]
	[SerializeField]
	private LineRenderer miniMapDangerPathRenderer; //Field offset: 0x88
	[SerializeField]
	private LineRenderer worldMapDangerPathRenderer; //Field offset: 0x90
	[Header("Shuttle Paths")]
	[SerializeField]
	private LineRenderer miniMapShuttlePathRenderer; //Field offset: 0x98
	[SerializeField]
	private LineRenderer worldMapShuttlePathRenderer; //Field offset: 0xA0
	[Header("MiniMap Texts")]
	[SerializeField]
	private UILabel miniMapTextLabelBase; //Field offset: 0xA8
	[SerializeField]
	private UIPanel miniMapTextsPanel; //Field offset: 0xB0
	[SerializeField]
	private Transform miniMapTextsRoot; //Field offset: 0xB8
	[Header("WorldMap Texts")]
	[SerializeField]
	private UILabel worldMapTextLabelBase; //Field offset: 0xC0
	[SerializeField]
	private UIPanel worldMapTextsPanel; //Field offset: 0xC8
	[SerializeField]
	private Transform worldMapTextsRoot; //Field offset: 0xD0
	[Header("Map Misc")]
	[SerializeField]
	private bool TextsUnderIcons; //Field offset: 0xD8
	[SerializeField]
	private AnimationCurve safeZoneBorderWidth; //Field offset: 0xE0
	[SerializeField]
	private AudioClip setMarkerSound; //Field offset: 0xE8
	private IDisposable 七丝丐东丞与与世万; //Field offset: 0xF0
	private UIPanel 丕丅丞万丛三丆一丏; //Field offset: 0xF8
	private Vector4 丆丁下丘丏三丟世丟; //Field offset: 0x100
	private Vector4 丈专丐丗与与丑丁丈; //Field offset: 0x110
	private Vector3 丌丙三丛丝一三三丕; //Field offset: 0x120
	private Vector3 东丝丘丄不丅丝丄下; //Field offset: 0x12C
	private int 丗丌丝丑上丄丏丏不; //Field offset: 0x138
	private bool 丕丆下丁丕丅不丅丟; //Field offset: 0x13C
	private Coroutine 丑专丌世丅一下丑丞; //Field offset: 0x140

	public bool 丅一丞业丆丂业丁世
	{
		 get { } //Length: 8
	}

	private float 与世东丛丌丕丐丌上
	{
		private get { } //Length: 189
	}

	private static MiniMapController() { }

	public MiniMapController() { }

	public NJGMapItem AddMiniMapIcon(GameObject 丂丂一丐一丒丞丁丂, int 一万丌丟一丐下丈万) { }

	private void Awake() { }

	public bool get_isWorldMapOpened() { }

	public void OnWorldMapTap(Vector2 丌丄丐丆丑丟丟丆不) { }

	public void PlayMapMarkerTapSound() { }

	public void RemoveMiniMapIcon(GameObject 丂丂一丐一丒丞丁丂) { }

	public void ScrollWorldMap(Vector2 且上丁丄不专丞丘丅) { }

	public void SetMiniMapTarget(GameObject 丂丂一丐一丒丞丁丂) { }

	public void ShowWorldMap(bool 丟丕丝丏丏丞一世七, bool 三丄世丁七且丂丑一 = false, bool 丗丞丈丆丆专一丗丞 = false) { }

	private void Start() { }

	public void U_MiniMapClick() { }

	public void U_WorlMapCloseClick() { }

	private void Update() { }

	public void ZoomWorldMap(float 丌丏不与丑丁丗丐东) { }

	private void 一丐丘下上丝七下丙(LineRenderer 万丆丄业丑三业丗丞, UIMapBase 业上业一丝不丞万且) { }

	internal UIMapIconBase[] 丂丞丕万丟七丄丙丁(Int32[] 上丄丂不一一丟与丐) { }

	private void 丄下丁丈上东世丘丌() { }

	private bool 下与下世丆下上丂丟(Vector2 丌丄丐丆丑丟丟丆不, Vector2 丟丕丝三三上丝丅丆) { }

	private void 丌丆丟下丄丘世下丆() { }

	[IteratorStateMachine(typeof(丗丂丄丑丘上世丕丗))]
	private IEnumerator 丌丕世丁丌丞丆丘丑(Transform 丛丑下丛丁与丐丘万, float 丟不丙丂丐上丏万丞, float 万丁专丆东丞丂丞不) { }

	private UIMapIconBase 丒丛丟丘丌三世丈东(int 丒丂丐丘丂三丅丐丕) { }

	private void 专万丝三东丑下不丛() { }

	private void 专丐丞不东丕丝且与(LineRenderer 万丆丄业丑三业丗丞, UIMapBase 业上业一丝不丞万且) { }

	internal void 丘丈世下下丑世与且(GameObject 丗三丞丑丐业与丄丐, int 丟丆丆丐丝丙万丑且) { }

	private void 丛丄丕丑丄丄且丌一() { }

	private void 丛与且丕丒业不丞一() { }

	private void 东世专丁三专世万上(LineRenderer 万丆丄业丑三业丗丞, UIMapBase 业上业一丝不丞万且) { }

	private float 丝丏丏丆不丑业且丆() { }

	private void 丝丏丝七世业丘下丁(Transform 丐七三丅丆七不丒丘, float 丆丆丄世不丆丘三丂) { }

	private void 丟丟丁且丙七不丄丌(Vector3 三上丘丒丁丆三丌丏, float 不丄丆三丅丞三上丈, Vector3 丑与万丄上与不丝专, float 七丆东丟丝东七下与) { }

}
