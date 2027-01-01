//Type is in global namespace

public class MiniMapController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 丆丅一丏丟一三丛三
	{
		public int[] types; //Field offset: 0x10

		public 丆丅一丏丟一三丛三() { }

		internal bool 丞丙丏丌丟丂丌不丟(NJGMapItem mapItem) { }

	}

	[CompilerGenerated]
	private sealed class 且丝丐丂业丟七下世 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MiniMapController <>4__this; //Field offset: 0x20
		public Transform playerIcon; //Field offset: 0x28
		public float scaleSpeed; //Field offset: 0x30
		public float maxScale; //Field offset: 0x34
		private float <scale>5__2; //Field offset: 0x38

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 且丝丐丂业丟七下世(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private const float 且丝丆东且丐万一丒; //Field offset: 0x0
	private const float 上丞东三且丐万下东; //Field offset: 0x0
	private const float 丘业丄专丆七七丕丕; //Field offset: 0x0
	private static readonly int 丗丙丏东一与丌丂丅; //Field offset: 0x0
	private const float 丝丁丁且丆丕丝丕丕; //Field offset: 0x0
	private static readonly int 不且万丒丁丌丅专丝; //Field offset: 0x4
	private static readonly int 下七世丙丞丙丁专专; //Field offset: 0x8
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
	private IDisposable 丆丒丆丝丌丙与丈且; //Field offset: 0xF0
	private UIPanel 丌丗丕丈下丙丆丝丛; //Field offset: 0xF8
	private Vector4 七一业丏丅业丐丑丄; //Field offset: 0x100
	private Vector4 七丄丏丄与且丁丌三; //Field offset: 0x110
	private Vector3 七丗世丁丕丑东世一; //Field offset: 0x120
	private Vector3 世世丈上东世丌且丒; //Field offset: 0x12C
	private int 丏丞业不丁丂丆丏丛; //Field offset: 0x138
	private bool 丞下丄业下不万丞丂; //Field offset: 0x13C
	private Coroutine 万丟且上一业丝丐丟; //Field offset: 0x140

	private float 丘丒三丕丁丑与且丌
	{
		 get { } //Length: 189
	}

	public bool 丝丐丘丅专丟丏不一
	{
		 get { } //Length: 8
	}

	private static MiniMapController() { }

	public MiniMapController() { }

	public NJGMapItem AddMiniMapIcon(GameObject 丁丈丝东东下下与丗, int 丄丝丁下七上丆且丌) { }

	private void Awake() { }

	public bool get_isWorldMapOpened() { }

	public void OnWorldMapTap(Vector2 且丕丈丐丐丒世业丐) { }

	public void PlayMapMarkerTapSound() { }

	public void RemoveMiniMapIcon(GameObject 丁丈丝东东下下与丗) { }

	public void ScrollWorldMap(Vector2 丙丁一东东丛一丄且) { }

	public void SetMiniMapTarget(GameObject 丁丈丝东东下下与丗) { }

	public void ShowWorldMap(bool 丐丏下下万世与丕世, bool 下丌丐丙世万丅丝且 = false, bool 七丝丏丞丙丕丗上一 = false) { }

	private void Start() { }

	public void U_MiniMapClick() { }

	public void U_WorlMapCloseClick() { }

	private void Update() { }

	public void ZoomWorldMap(float 专丗专丐丅丈丐丕丁) { }

	[IteratorStateMachine(typeof(且丝丐丂业丟七下世))]
	private IEnumerator 丅万丙丆且三丞丈一(Transform 丐且不丌与不丂不一, float 丐上业丄不专丘丁七, float 万丘丘上丗世丝丟丏) { }

	private UIMapIconBase 丆丗东丐丟且与专丂(int 丁丗世下七丒丑丏丒) { }

	private void 丈丁丏丄丙丘丑专丟() { }

	private void 上且七丕丂七丙丘丙(LineRenderer 丌丞万丑丂丏丌丘丗, UIMapBase 丟丅丞丅业万丞万一) { }

	private void 丌丅丙下丐与丆一丏(Vector3 下丂丌上与丁丆丐丝, float 三丆丛丒丘与世丑专, Vector3 丅世丐丁下万丙丁东, float 丟丒万丟丗丄业丝丁) { }

	private bool 丌丌丂东丕三丗丛丁(Vector2 且丕丈丐丐丒世业丐, Vector2 万下丆七丗丘丟与与) { }

	private void 丌世丟丛丂世一丝丑() { }

	internal void 不丒七丛丛东丌丞丄(GameObject 世丝丐丌丄三不丌丁, int 丝下专丂下与丛东丏) { }

	private void 不丕丙丂丞丙丈丄业() { }

	internal UIMapIconBase[] 不丘万丐业上丆丕业(int[] 丛丑七丂丒丅万丐七) { }

	private void 丐业丝丅丁丕专丘丌(LineRenderer 丌丞万丑丂丏丌丘丗, UIMapBase 丟丅丞丅业万丞万一) { }

	private void 丐丛丛丗不丛下丗东(Transform 丆丄丒下丆专丄下丆, float 一丑丛丒丁丗丛丝丏) { }

	private void 丑丏世丟丙丞丝丗三(LineRenderer 丌丞万丑丂丏丌丘丗, UIMapBase 丟丅丞丅业万丞万一) { }

	private float 且三且且丕专且丟丛() { }

	private void 且丗万丕丂三业丛丑() { }

	private void 丘丙丈七上丄丏丌与() { }

}
