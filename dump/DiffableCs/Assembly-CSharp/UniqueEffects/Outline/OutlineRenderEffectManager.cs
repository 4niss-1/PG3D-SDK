namespace UniqueEffects.Outline;

[DisallowMultipleComponent]
public sealed class OutlineRenderEffectManager : MonoBehaviour
{
	public enum 丅丑东丕万丝下丈丂
	{
		Alpha = 0,
		Premultiplied = 1,
		Additive = 2,
		Multiplicative = 3,
	}

	public enum 不丟丝丕丏丄丈丑上
	{
		Kawase = 0,
		Gaussian = 1,
		Bilateral = 2,
	}

	[CompilerGenerated]
	private sealed class 丛七丟丈丛丕与且丌 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OutlineRenderEffectManager <>4__this; //Field offset: 0x20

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
		public 丛七丟丈丛丕与且丌(int <>1__state) { }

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

	private const string 丌丛丂丏丝丛丄万不; //Field offset: 0x0
	private static readonly HashSet<OutlineEffectComponent> 七丈七七丅与万丛丐; //Field offset: 0x0
	private const string 东东东丝丈丏东三丘; //Field offset: 0x0
	private const int 丑丂万且丘丒丈世丕; //Field offset: 0x0
	private const int 丒丗下丘丝丗专丌丆; //Field offset: 0x0
	private const int 业丆一丐丄丏丙与丆; //Field offset: 0x0
	private const int 下丕业上丕世丏一丄; //Field offset: 0x0
	private const int 世丆丝丅丑丕且丁丒; //Field offset: 0x0
	private const int 丏丐丑丐丛丙与丂丂; //Field offset: 0x0
	private const int 丒丐丈丈丄与丐丏且; //Field offset: 0x0
	private const string 上七丟丘专丘三丗丅; //Field offset: 0x0
	private const float 丕丂丁丈丟专万三一; //Field offset: 0x0
	private const string 世七东丕下丅丄东三; //Field offset: 0x0
	private const string 一丈下世丙丘一不丑; //Field offset: 0x0
	private const string 下七东丏七丝丌一丆; //Field offset: 0x0
	private static readonly HashSet<CharacterDepthPrepassComponent> 丝丙丅丐丂专上丏丟; //Field offset: 0x8
	private static readonly HashSet<Mesh> 丏下丐丒丂一专与专; //Field offset: 0x10
	private static readonly HashSet<Mesh> 下不东丙丏丈东丁与; //Field offset: 0x18
	private static readonly Dictionary<SkinnedMeshRenderer, Mesh> 丅专三上丙丕三且丞; //Field offset: 0x20
	private static readonly List<SkinnedMeshRenderer> 丞丄丑不丘丐丆万三; //Field offset: 0x28
	private static readonly int 不丟世丛万下丅东丘; //Field offset: 0x30
	private static readonly int 丁丛世丕丒丌万丁上; //Field offset: 0x34
	private static readonly int 世丄丌丆与丝丒不一; //Field offset: 0x38
	private static readonly int 丑丘不丒丄与丛与丟; //Field offset: 0x3C
	private static readonly int 业上万丆三万丞丆下; //Field offset: 0x40
	private static readonly int 丛上世下丙下丐七万; //Field offset: 0x44
	private static readonly int 东丁丘不七丙丏七世; //Field offset: 0x48
	private static readonly int 丟业与七且丆丟专专; //Field offset: 0x4C
	private static readonly int 丈七丌丛丙丝丒专丑; //Field offset: 0x50
	private static readonly int 丈丈一丝丟丐七万丒; //Field offset: 0x54
	private static readonly int 丌丕丅丕东专丝专专; //Field offset: 0x58
	private static readonly int 丄丏丟丝丁丁三且与; //Field offset: 0x5C
	private static readonly int 东与一丄丐丙且丛世; //Field offset: 0x60
	private static readonly int 丐三丐丘东丄丟丁且; //Field offset: 0x64
	private static readonly int 丏丂丈丒丐丟丗业世; //Field offset: 0x68
	private static Camera[] 丘丄万丙丂丏下丛丂; //Field offset: 0x70
	private static int 丈东丅上丌万丌上丄; //Field offset: 0x78
	private static OutlineRenderEffectManager 丆丐丗丘与丒丟丛万; //Field offset: 0x80
	private static bool 丒丌丐万且丄丂丗丐; //Field offset: 0x88
	private static bool 丗丁丛丌丝丛丙七世; //Field offset: 0x89
	private static float 丑丗丄丄丁不丒丂万; //Field offset: 0x8C
	[Header("Outline")]
	[SerializeField]
	private float minOffset; //Field offset: 0x20
	[SerializeField]
	private float maxOffset; //Field offset: 0x24
	[SerializeField]
	private float minDistance; //Field offset: 0x28
	[SerializeField]
	private float maxDistance; //Field offset: 0x2C
	[Range(1, 4)]
	[SerializeField]
	private int downsample; //Field offset: 0x30
	[Range(0, 8)]
	[SerializeField]
	private int blurIterations; //Field offset: 0x34
	[SerializeField]
	private 不丟丝丕丏丄丈丑上 blurMode; //Field offset: 0x38
	[FormerlySerializedAs("blurOffset")]
	[SerializeField]
	private float minBlurOffset; //Field offset: 0x3C
	[SerializeField]
	private bool blurOffsetByDistance; //Field offset: 0x40
	[SerializeField]
	private float maxBlurOffset; //Field offset: 0x44
	[SerializeField]
	private float blurMinDistance; //Field offset: 0x48
	[SerializeField]
	private float blurMaxDistance; //Field offset: 0x4C
	[SerializeField]
	private bool separateBlurPasses; //Field offset: 0x50
	[SerializeField]
	private float bilateralDepthThreshold; //Field offset: 0x54
	[SerializeField]
	private float intensity; //Field offset: 0x58
	[Header("Near Camera Cull")]
	[SerializeField]
	private bool hideNearCamera; //Field offset: 0x5C
	[Min(0)]
	[SerializeField]
	private float hideDistance; //Field offset: 0x60
	[Min(0)]
	[SerializeField]
	private float showDistance; //Field offset: 0x64
	[SerializeField]
	private 丅丑东丕万丝下丈丂 finalBlendMode; //Field offset: 0x68
	[SerializeField]
	private bool debugLogging; //Field offset: 0x6C
	private readonly Dictionary<OutlineEffectComponent, Material> 东三丟七丌丆丁丐丆; //Field offset: 0x70
	private Camera 专丞七丂丗丕丁丏丅; //Field offset: 0x78
	private CommandBuffer 丛丝丝丕丝专上与七; //Field offset: 0x80
	private RenderTexture 丏不丕丌七丐且丗丏; //Field offset: 0x88
	private Material 业不丗专丙丕丒丙丛; //Field offset: 0x90
	private Material 七与丑丏丈世丐丑一; //Field offset: 0x98
	private Material 东丝丘东丐丅丄一七; //Field offset: 0xA0
	private Material 万上专东丂与且丕上; //Field offset: 0xA8
	private OutlineRenderEffectCameraHook 不丅与丝上三丂丏一; //Field offset: 0xB0
	private int 丒世丏业丟丘丁丝世; //Field offset: 0xB8
	private int 丏下丗丅七丌丒万上; //Field offset: 0xBC
	private int 丘专专丕丟丆丛下下; //Field offset: 0xC0
	private readonly Dictionary<string, string> 丘丘丂丒世东业万丙; //Field offset: 0xC8
	private readonly HashSet<OutlineEffectComponent> 一世业丐一丝业丅丝; //Field offset: 0xD0
	private Coroutine 丞不丐丈东不上丙上; //Field offset: 0xD8
	private int 丟丗丘丗万丘丒专丞; //Field offset: 0xE0

	internal static bool 一丆万一上丄丝与丕
	{
		 get { } //Length: 706
	}

	private static int 且丌七丁一丗一与丕
	{
		 get { } //Length: 229
	}

	public static OutlineRenderEffectManager 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 585
	}

	private static OutlineRenderEffectManager() { }

	public OutlineRenderEffectManager() { }

	public static void BindSkinnedMesh(SkinnedMeshRenderer 下丝东上丁且丄上不, Mesh 丝七丆丐丘丛丞丒丄) { }

	public static OutlineRenderEffectManager get_Instance() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public static bool PrepareOutlineNormals(Mesh 丝七丆丐丘丛丞丒丄) { }

	public static void PrepareOutlineNormals(Renderer 下丝东上丁且丄上不) { }

	public static void PrepareOutlineNormals(OutlineEffectComponent 业丕业业丙丄与丂丂) { }

	public static void Register(OutlineEffectComponent 业丕业业丙丄与丂丂) { }

	public static void RegisterDepthPrepass(CharacterDepthPrepassComponent 业丕业业丙丄与丂丂) { }

	public static void SetDirty() { }

	public static void Unregister(OutlineEffectComponent 业丕业业丙丄与丂丂) { }

	public static void UnregisterDepthPrepass(CharacterDepthPrepassComponent 业丕业业丙丄与丂丂) { }

	private void Update() { }

	private static void 一丂三一丕业丅丆丞(Object 丛且丈丕丅上下世不) { }

	private RenderTexture 一万丟不丕丏且丄丏(out RenderTexture 业七丟丄丐丙下三且) { }

	private RenderTexture 丁丈丌下丆三丝丏丈(out RenderTexture 业七丟丄丐丙下三且) { }

	private void 丁东七丏上不丈丙丅() { }

	private static bool 七丁丂一丒丁三丟丒(Camera 万丅丐万丄丁丘一丆) { }

	private bool 七上丂丈丁业丏丅专(OutlineEffectComponent 业丕业业丙丄与丂丂) { }

	private void 七上丕丐丂丐丆上一() { }

	private void 丄丆七下不丕丕且丐() { }

	private static bool 丄丏丝丏丆丟丅不丟(Camera 三丒丗丘三丈东丄丄, Camera 丁丑丗丂万与下丂丞) { }

	private void 丅丁丒丝东丏丅万丞(Material 丗一丗世丟三丟丘业) { }

	private static string 丅七下专丏丁一丌三(Camera 万丅丐万丄丁丘一丆) { }

	private void 丆一一三丂且丅丙丑() { }

	private static bool 丆一万与丝丏丙且三(Camera 万丅丐万丄丁丘一丆) { }

	private void 丆一丐丐一丙不丂下() { }

	private void 丆丁丁丟下上丆丘丁() { }

	private static Camera 丆且业丝丙丐世丗专() { }

	private static string 万一丐专丙丘业丏丅(Object 丛且丈丕丅上下世不) { }

	private void 万上丏丛丈丘丒上不(Material 丗一丗世丟三丟丘业) { }

	private void 丈与丈万丂丞丁丐丛() { }

	private static void 丈丒丂专不上丏丝专() { }

	private static Mesh 丈丒丕下丗世一万与(Renderer 下丝东上丁且丄上不) { }

	private void 丈丘专丏一世丑丏丁() { }

	private static void 丈丙七与业丑丞丂上(SkinnedMeshRenderer 下丝东上丁且丄上不, Mesh 丝七丆丐丘丛丞丒丄) { }

	private static void 丈丟丆丅丒三与上专(out int 专下丕一世丁万丁丈, out int 下与业下丂丌且丐丒) { }

	private RenderTexture 三且万世三丛丅一丛(int 不丂七丈丐不丂下丕, bool 丐业丂一丟丘丞丄丟, out RenderTexture 业七丟丄丐丙下三且) { }

	private static void 上丂不丁上丏且三丗() { }

	private static float 上上七三丗丞丌七丆(OutlineEffectComponent 业丕业业丙丄与丂丂, Vector3 丙一丗上丝丁丁与世) { }

	private static RenderTextureDescriptor 上丒丅业业下丐丄丒(int 丟专七且丂丛丞专丌, int 丁丞丆丐丑不下丑世) { }

	private void 下且上丑上丕业丁三() { }

	private static int 下丕三丟丛七万丟丆() { }

	private void 下丝丈丝七且一与丙(float 丄世丌丘三丙上丐丟) { }

	internal void 丌且丕丝不且丝丄上(OutlineRenderEffectCameraHook 世丈丅丄丄丆万一丑, Camera 丛一丏七丌丙丈不丏, RenderTexture 下丛一世丛不七世丙, RenderTexture 丒下丅丞丛不丝业上) { }

	private void 不七万丝业丆下专丗() { }

	private void 不丐丅丂丗三丁下且() { }

	private static void 与丐上丑万丛丏丅且() { }

	private void 丏丘丌且丄三丕丞丛(string 下上丞丐专三丁三丕) { }

	private static int 丐丌专丁丏丅丒丑丗(Camera 万丅丐万丄丁丘一丆) { }

	private static int 丐不丐丗业丆丟丑丐(Renderer 下丝东上丁且丄上不) { }

	private void 丐丙丙丟丘丈丅丗且() { }

	internal void 丑丞丏丞丗一丟丂一(OutlineRenderEffectCameraHook 世丈丅丄丄丆万一丑, Camera 丛一丏七丌丙丈不丏) { }

	private void 专丂丘世一丆东丈七() { }

	private static bool 丗七丛七丗东丂七业() { }

	private void 丗与且丈下不丁丅丕() { }

	private RenderTexture 且一丄七丒业业丈丒() { }

	private bool 世专丞丈丟三世丄不() { }

	[IteratorStateMachine(typeof(丛七丟丈丛丕与且丌))]
	private IEnumerator 世东万丝丘东且与丘() { }

	private static bool 丘上丙丌丘丒丂丄丈(OutlineEffectComponent 业丕业业丙丄与丂丂) { }

	private static Material 丘世丂业丁且丂丘上(string 丛丌东丟丟丙丌丕七) { }

	private static bool 丙丄专丒上丈专丕专(Camera 万丅丐万丄丁丘一丆) { }

	private Material 丙且上丌三丕且丏三(OutlineEffectComponent 业丕业业丙丄与丂丂) { }

	private RenderTexture 业一且丙丝东万下下(out RenderTexture 业七丟丄丐丙下三且) { }

	private void 业丝丞下丛丐七丈丂() { }

	private void 丛下与丌丆丐且丁下(Renderer 下丝东上丁且丄上不, Material 丗一丗世丟三丟丘业) { }

	private void 丛丟丈丁丞一丏丝丗() { }

	private Camera 东业丒丛丘丁丐与丘() { }

	private void 丝丕与东万东丅丘丘(OutlineEffectComponent 业丕业业丙丄与丂丂) { }

	internal static bool 丞专丙丌丑东丛且东() { }

}
