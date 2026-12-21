namespace UniqueEffects.Outline;

[DisallowMultipleComponent]
public sealed class OutlineRenderEffectManager : MonoBehaviour
{
	internal enum 丁丟与丈丂丄专丙下 : int
	{
		Alpha = 0,
		Premultiplied = 1,
		Additive = 2,
		Multiplicative = 3,
	}

	internal enum 丒业专不七世七一丞 : int
	{
		Kawase = 0,
		Gaussian = 1,
		Bilateral = 2,
	}

	[CompilerGenerated]
	private sealed class 丞上丁丌丕丅丘丛万 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OutlineRenderEffectManager <>4__this; //Field offset: 0x20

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
		public 丞上丁丌丕丅丘丛万(int <>1__state) { }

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

	private const string 上丄丅丘丌丗万丐三; //Field offset: 0x0
	private static readonly HashSet<OutlineEffectComponent> 丝丞丑丁下丒丒与丟; //Field offset: 0x0
	private const string 世丛万丅丐东丏三世; //Field offset: 0x0
	private const int 专丞丄业专丈一不丄; //Field offset: 0x0
	private const int 丅丛丑东不丆东丒丘; //Field offset: 0x0
	private const int 七丌丗丆与丑丏丒万; //Field offset: 0x0
	private const int 丒一业万丌丂业不专; //Field offset: 0x0
	private const int 丞下世业丟下丛丛东; //Field offset: 0x0
	private const int 丝丒七丂丄丗丙丟丄; //Field offset: 0x0
	private const int 一丕丕丐丐世世下不; //Field offset: 0x0
	private const string 丐丑七丕不不丗丅丞; //Field offset: 0x0
	private const float 且丙三丕业万世丌丝; //Field offset: 0x0
	private const string 丐下上丟丂三不丁业; //Field offset: 0x0
	private const string 丗丂丏业丕下丞万万; //Field offset: 0x0
	private const string 不丛丆七丐丅不业丛; //Field offset: 0x0
	private static readonly HashSet<CharacterDepthPrepassComponent> 丙且丂丕丘东丞丞且; //Field offset: 0x8
	private static readonly HashSet<Mesh> 且丁万不且与丟丙丑; //Field offset: 0x10
	private static readonly HashSet<Mesh> 丝业丄且丂丗丆丝丘; //Field offset: 0x18
	private static readonly Dictionary<SkinnedMeshRenderer, Mesh> 丆丆三丆且丛丌且下; //Field offset: 0x20
	private static readonly List<SkinnedMeshRenderer> 丅东一世东丈丘七不; //Field offset: 0x28
	private static readonly int 下且丏丆丁丞且丝丂; //Field offset: 0x30
	private static readonly int 丗东丟三丛丆丂三丈; //Field offset: 0x34
	private static readonly int 七不一丆丗丈丙丛与; //Field offset: 0x38
	private static readonly int 丐丟世丌一丘丑丏与; //Field offset: 0x3C
	private static readonly int 三下业不东丞丝丙不; //Field offset: 0x40
	private static readonly int 业丝丐世丐三丛七七; //Field offset: 0x44
	private static readonly int 丈且且且世与与丅丛; //Field offset: 0x48
	private static readonly int 三丞丌七上丐上丏三; //Field offset: 0x4C
	private static readonly int 丗上东七丛丌丈丄丒; //Field offset: 0x50
	private static readonly int 丌丒丛丈丝丆丗七且; //Field offset: 0x54
	private static readonly int 丑与丌丐丞下七丝且; //Field offset: 0x58
	private static readonly int 丞丏世丁业丝下丙丟; //Field offset: 0x5C
	private static readonly int 万丕丝丅丅不业丅丆; //Field offset: 0x60
	private static readonly int 三丛丆丈丅不丙万丟; //Field offset: 0x64
	private static readonly int 万七万丌丞丛世丄与; //Field offset: 0x68
	private static Camera[] 东东一丈丏丆丅丕丞; //Field offset: 0x70
	private static int 丂下丅三丟丙丕不丝; //Field offset: 0x78
	private static OutlineRenderEffectManager 三丄丌丛丏丅与丗丏; //Field offset: 0x80
	private static bool 丆专业丌丗丝丄丘丆; //Field offset: 0x88
	private static bool 不丝丏丁不业丒丛且; //Field offset: 0x89
	private static float 专丌丆丛丝世万丑丟; //Field offset: 0x8C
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
	private 丒业专不七世七一丞 blurMode; //Field offset: 0x38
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
	private 丁丟与丈丂丄专丙下 finalBlendMode; //Field offset: 0x68
	[SerializeField]
	private bool debugLogging; //Field offset: 0x6C
	private readonly Dictionary<OutlineEffectComponent, Material> 丙一丏丄且且专不丂; //Field offset: 0x70
	private Camera 七万丕丙业丞不不丕; //Field offset: 0x78
	private CommandBuffer 丑丆一丝三丈东丟万; //Field offset: 0x80
	private RenderTexture 不丝丙世丄丑七下丟; //Field offset: 0x88
	private Material 丝丈丝丄丙专上东不; //Field offset: 0x90
	private Material 上丐上上专丙一一丁; //Field offset: 0x98
	private Material 且丁丅丏丈丄丌丐丗; //Field offset: 0xA0
	private Material 七丌丞丈与丏三丂东; //Field offset: 0xA8
	private OutlineRenderEffectCameraHook 丏丁丙且专丂七万东; //Field offset: 0xB0
	private int 丝丘七三丝丘东丆丏; //Field offset: 0xB8
	private int 丕业丑七上丗丅丐丌; //Field offset: 0xBC
	private int 丙三七七丂丆丄丒万; //Field offset: 0xC0
	private readonly Dictionary<String, String> 一且七丑不丈丅丗专; //Field offset: 0xC8
	private readonly HashSet<OutlineEffectComponent> 专专世东专不丆上丌; //Field offset: 0xD0
	private Coroutine 丄七万上下丘丄丕丕; //Field offset: 0xD8
	private int 丌且丟专丁丏丙丛且; //Field offset: 0xE0

	private static int 丈丕丁世丌不丛丘东
	{
		private get { } //Length: 229
	}

	public static OutlineRenderEffectManager 下专专丆丞下东丂万
	{
		 get { } //Length: 585
	}

	internal static bool 丑丒三不与三丄丈业
	{
		internal get { } //Length: 706
	}

	private static OutlineRenderEffectManager() { }

	public OutlineRenderEffectManager() { }

	public static void BindSkinnedMesh(SkinnedMeshRenderer 丕一不万丞三丗丛业, Mesh 上丄业丒丝丏丕丗上) { }

	public static OutlineRenderEffectManager get_Instance() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public static bool PrepareOutlineNormals(Mesh 上丄业丒丝丏丕丗上) { }

	public static void PrepareOutlineNormals(Renderer 丕一不万丞三丗丛业) { }

	public static void PrepareOutlineNormals(OutlineEffectComponent 且丄下世业丄丂丛丐) { }

	public static void Register(OutlineEffectComponent 且丄下世业丄丂丛丐) { }

	public static void RegisterDepthPrepass(CharacterDepthPrepassComponent 且丄下世业丄丂丛丐) { }

	public static void SetDirty() { }

	public static void Unregister(OutlineEffectComponent 且丄下世业丄丂丛丐) { }

	public static void UnregisterDepthPrepass(CharacterDepthPrepassComponent 且丄下世业丄丂丛丐) { }

	private void Update() { }

	private Camera 一丂丒丛上丘万三丐() { }

	private static string 丁丒世丈业丑丂业业(object 丅丆丏丄七丂丑世七) { }

	private void 丂丒丐丅丅丐丅丙丐() { }

	private static Mesh 丂东不丆专丈丄上丝(Renderer 丕一不万丞三丗丛业) { }

	[IteratorStateMachine(typeof(丞上丁丌丕丅丘丛万))]
	private IEnumerator 丂丞且丟丆丌丞专丄() { }

	private static bool 七丌丐丙丐丘丑东一(Camera 三与丂丐丘丅不东不) { }

	private static void 七丑丑与丗丕丑丘丐(object 丅丆丏丄七丂丑世七) { }

	private bool 七且丒业丒不三丟下(OutlineEffectComponent 且丄下世业丄丂丛丐) { }

	private void 丄业丟且丗丙与下与() { }

	private void 丅七专丈丘丐丑丅一() { }

	private RenderTexture 丅丕丒丄丕丕世丄丞(int 三丁丟与丅丑丁丄丅, bool 丒丑与一业一东一丈, out RenderTexture 丅东上丙丈丕丛丒丟) { }

	private static void 万且丛丅丈丈丙丒万() { }

	private void 万丝丒丛不业丂丞且() { }

	private void 三丐丝丑业丐三丕丝() { }

	private Material 三业上丕丗世三下丈(OutlineEffectComponent 且丄下世业丄丂丛丐) { }

	private static Material 上丁丘丏业丌丙丌下(string 上不丘丏丒丑丝丐丌) { }

	private static float 上上丛丙东丛丟丅丘(OutlineEffectComponent 且丄下世业丄丂丛丐, Vector3 丑丝丌不且万东世丗) { }

	private void 上丝下专丄七丒世七() { }

	private static void 下丁丕丝东丅丙七丘(out int 丗丌专专丞与且上丝, out int 丄丂不丈东专与丁丂) { }

	private static string 不万七丘丞丌丘丐丕(Camera 三与丂丐丘丅不东不) { }

	private static bool 不丙丆一丒上丟丕丗(Camera 丂丑丂与丗丆东七丙, Camera 一七丕丞丆丌丛丝丝) { }

	private void 不丝丑丟丟丏丏与丂() { }

	private void 与丒上丕丏丈与丄万() { }

	private static int 丏东一丈七七丆专业(Renderer 丕一不万丞三丗丛业) { }

	private static bool 丐丌三下世不丕丌与(Camera 三与丂丐丘丅不东不) { }

	private RenderTexture 丑七丒丛丑丏丁丁一() { }

	private bool 丒丏丂丏万丆丂丄丌() { }

	private void 丒专丘丝上丌上丞一() { }

	private static bool 专与丗下丂万丒东七(OutlineEffectComponent 且丄下世业丄丂丛丐) { }

	private static bool 丗丅丈万且丛丈东丙(Camera 三与丂丐丘丅不东不) { }

	private static RenderTextureDescriptor 丗丛丛业丅丛丌上丏(int 业丙丕丒丈东万丙丘, int 丗丕丒丏业丐三丗丟) { }

	private void 且丁丆丏丘丗下丛且() { }

	private void 且丕专一丁丏丙三东(OutlineEffectComponent 且丄下世业丄丂丛丐) { }

	private void 丕一世丂丕丞丏东丆(Material 丏与丆丁世一丅丂丌) { }

	private static Camera 丕丄丘东丈下下三一() { }

	private void 丕丅丟丂丛与丒丒丁(Material 丏与丆丁世一丅丂丌) { }

	internal void 丕丆一与丑且丂丞东(OutlineRenderEffectCameraHook 三丐不丆丏万丛丘丅, Camera 上丗丝三且丕丄丝不, RenderTexture 丛丞七不上丘丒丆上, RenderTexture 不丌万丙世丁丞丁丄) { }

	internal void 丕上专上丏丛万上万(OutlineRenderEffectCameraHook 三丐不丆丏万丛丘丅, Camera 上丗丝三且丕丄丝不) { }

	private static int 丕不七丘世丕丈丙下() { }

	private static void 丕丙七与丌丅不专丈() { }

	private RenderTexture 世丄丌丈业丑丗三三(out RenderTexture 丅东上丙丈丕丛丒丟) { }

	private void 世丏三七上丕丌丘七() { }

	private static int 丘丑丈丗丘丘丆万丙(Camera 三与丂丐丘丅不东不) { }

	private void 丘世万丅丌丙丈丐东() { }

	private static bool 丙专丌上三七丒专世() { }

	private void 业万东丌丄不丆世上(Renderer 丕一不万丞三丗丛业, Material 丏与丆丁世一丅丂丌) { }

	private void 业丒丒丂丏丄与三丝() { }

	private static void 业丝下丐东一万下丂(SkinnedMeshRenderer 丕一不万丞三丗丛业, Mesh 上丄业丒丝丏丕丗上) { }

	private static void 丛丈丞三丕丅丗丝且() { }

	private RenderTexture 丛丙与万与丛丅丅上(out RenderTexture 丅东上丙丈丕丛丒丟) { }

	private void 丝丛三丙且丁丄丒世(float 上丂丄下三丐丝丛丂) { }

	private void 丞丂世丙且丐丏万万() { }

	internal static bool 丞七丏丘丝上一丆且() { }

	private void 丞专三丑丈丁专上丏() { }

	private void 丟丈丒三业下业世丕() { }

	private RenderTexture 丟世一东东丁丘专丂(out RenderTexture 丅东上丙丈丕丛丒丟) { }

	private void 丟丟世世丆东一丌丈(string 且专丆丑与丂丟不与) { }

}
