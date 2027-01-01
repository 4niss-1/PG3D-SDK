//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Draw Call")]
[ExecuteInEditMode]
public class UIDrawCall : MonoBehaviour
{
	public enum 丏下丈丒下丌丘丄丞
	{
		None = 0,
		TextureMask = 1,
		SoftClip = 3,
		ConstrainButDontClip = 4,
	}

	public delegate 丝丌不丛丂丟丕上丙
	{

		public 丝丌不丛丂丟丕上丙(object 丈世世丝丄七丙丐丞, nint 专世丁不丞丘丈丄丑) { }

		public virtual IAsyncResult BeginInvoke(Material 丆万三七上七下一万, AsyncCallback 丈七丅丌业丏丒丑不, object 丈世世丝丄七丙丐丞) { }

		public virtual void EndInvoke(IAsyncResult 万丁丘三丅三丛丙世) { }

		public virtual void Invoke(Material 丆万三七上七下一万) { }

	}

	private static 与丂一丂丄且下丂一<UIDrawCall> 丌且丅七丗丞且三丐; //Field offset: 0x0
	private const int 丒丁世七丁下上丐东; //Field offset: 0x0
	private static 与丂一丂丄且下丂一<UIDrawCall> 不一三丑丘与万丁丈; //Field offset: 0x8
	private static List<int[]> 七丝丟丑丅丐丟丐丏; //Field offset: 0x10
	private static int[] 业丑丗世一丅丌且丒; //Field offset: 0x18
	private static int[] 丁丂丝丘丗东丌且丈; //Field offset: 0x20
	[HideInInspector]
	public int widgetCount; //Field offset: 0x20
	[HideInInspector]
	public int depthStart; //Field offset: 0x24
	[HideInInspector]
	public int depthEnd; //Field offset: 0x28
	[HideInInspector]
	public UIPanel manager; //Field offset: 0x30
	[HideInInspector]
	public UIPanel panel; //Field offset: 0x38
	[HideInInspector]
	public Texture2D clipTexture; //Field offset: 0x40
	[HideInInspector]
	public bool alwaysOnScreen; //Field offset: 0x48
	[HideInInspector]
	public 与丂一丂丄且下丂一<Vector3> verts; //Field offset: 0x50
	[HideInInspector]
	public 与丂一丂丄且下丂一<Vector3> norms; //Field offset: 0x58
	[HideInInspector]
	public 与丂一丂丄且下丂一<Vector4> tans; //Field offset: 0x60
	[HideInInspector]
	public 与丂一丂丄且下丂一<Vector2> uvs; //Field offset: 0x68
	[HideInInspector]
	public 与丂一丂丄且下丂一<Color32> cols; //Field offset: 0x70
	private Material 丏不丌丟上丄丒世丄; //Field offset: 0x78
	private Texture 三丏丆丒丏且丆丂且; //Field offset: 0x80
	private Texture 世丟丗丝业丛世丅世; //Field offset: 0x88
	private Shader 专与丑业丟万丕丞丙; //Field offset: 0x90
	private int 下丄专三下不丕丏万; //Field offset: 0x98
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0xA0
	private Mesh 三丑丏丈丆东丕三专; //Field offset: 0xA8
	private MeshFilter 丁丑丟下丐丌万丐丛; //Field offset: 0xB0
	private MeshRenderer 丝丛丐丐专丌七丂不; //Field offset: 0xB8
	private Material 丏上与丄一三丂丆丄; //Field offset: 0xC0
	private int[] 丞丁丞丒丏万丂一丁; //Field offset: 0xC8
	private bool 三与下世丅丅业不三; //Field offset: 0xD0
	private bool 一丑丌业丛上世东七; //Field offset: 0xD1
	private int 丘丈丝丆丅一专七世; //Field offset: 0xD4
	private int 丝丁世丞丆世丛与专; //Field offset: 0xD8
	public bool isDirty; //Field offset: 0xDC
	private bool 丕七与丒丑丛七与专; //Field offset: 0xDD
	public 丝丌不丛丂丟丕上丙 onRender; //Field offset: 0xE0
	private string 丑丑丄丒不丗丝丐丆; //Field offset: 0xE8
	private StringBuilder 世丛且丘东丑丗丗丗; //Field offset: 0xF0
	private string 一万与不万丞下丄丒; //Field offset: 0xF8

	public Material 丁丙丂丅三丛丌一丐
	{
		 get { } //Length: 5
		 set { } //Length: 131
	}

	public int 丆丑三且丝东丘丑七
	{
		 get { } //Length: 137
	}

	public static 与丂一丂丄且下丂一<UIDrawCall> 丈三丂丐丟丌业丄七
	{
		 get { } //Length: 78
	}

	public int 下下一世丑一专与丗
	{
		 get { } //Length: 133
		 set { } //Length: 159
	}

	public Material 丌丒丂东上丁丗丛丝
	{
		 get { } //Length: 8
	}

	public Shader 不丅与丟一丆业专丞
	{
		 get { } //Length: 8
		 set { } //Length: 231
	}

	public bool 与三三万丛七世丐万
	{
		 get { } //Length: 11
	}

	public Transform 与上丏与下丛不东下
	{
		 get { } //Length: 136
	}

	public int 丐丏丏丅与丞丞业专
	{
		 get { } //Length: 7
		 set { } //Length: 150
	}

	public Texture 丑专丗上世丟丗丛不
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public int 且丂丁世丑丙丑三专
	{
		 get { } //Length: 116
	}

	public Texture 且丙丒东东下不不丌
	{
		 get { } //Length: 8
		 set { } //Length: 210
	}

	public static 与丂一丂丄且下丂一<UIDrawCall> 业丏丝丛东丐丙丟丕
	{
		 get { } //Length: 79
	}

	[Obsolete("Use UIDrawCall.activeList")]
	public static 与丂一丂丄且下丂一<UIDrawCall> 丛东世三下丝丅丈丈
	{
		 get { } //Length: 78
	}

	private static UIDrawCall() { }

	public UIDrawCall() { }

	private void Awake() { }

	public static void ClearAll() { }

	public static int Count(UIPanel 丘业丟丏丕丕丟丙与) { }

	public static UIDrawCall Create(UIPanel 丘业丟丏丕丕丟丙与, Material 丆万三七上七下一万, Texture 万丄与丁丑世丅下与, Shader 不丅与丟一丆业专丞, Texture 专七业与丗与丅东丄) { }

	public static void Destroy(UIDrawCall 丑丝业且丙丗丞丏七) { }

	public static 与丂一丂丄且下丂一<UIDrawCall> get_activeList() { }

	public Material get_baseMaterial() { }

	public Transform get_cachedTransform() { }

	public Material get_dynamicMaterial() { }

	public int get_finalRenderQueue() { }

	public static 与丂一丂丄且下丂一<UIDrawCall> get_inactiveList() { }

	public bool get_isClipped() { }

	public static 与丂一丂丄且下丂一<UIDrawCall> get_list() { }

	public Texture get_mainTexture() { }

	public Texture get_maskTexture() { }

	public int get_renderQueue() { }

	public Shader get_shader() { }

	public int get_sortingOrder() { }

	public int get_triangles() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnWillRenderObject() { }

	public static void ReleaseAll() { }

	public static void ReleaseInactive() { }

	public void set_baseMaterial(Material 丁丗世下七丒丑丏丒) { }

	public void set_mainTexture(Texture 丁丗世下七丒丑丏丒) { }

	public void set_maskTexture(Texture 丁丗世下七丒丑丏丒) { }

	public void set_renderQueue(int 丁丗世下七丒丑丏丒) { }

	public void set_shader(Shader 丁丗世下七丒丑丏丒) { }

	public void set_sortingOrder(int 丁丗世下七丒丑丏丒) { }

	public void UpdateGeometry(int 丙丞丗三丞不丐专丄) { }

	private Material 丁丂丕丕世七三世丆() { }

	private int[] 丄丛丐丑下丛一三下(int 丘丅丕丁丗业丏与丕, int 三丌丌世且专丕丕丞) { }

	private static UIDrawCall 万丅世丘丁丕丕丞丗(string 丐丆不丞丕东丂不一, UIPanel 下丒丈丂丙不三上与, Material 丆万三七上七下一万, Texture 万丄与丁丑世丅下与, Shader 不丅与丟一丆业专丞, Texture 专七业与丗与丅东丄) { }

	private static UIDrawCall 万丅世丘丁丕丕丞丗(string 丐丆不丞丕东丂不一) { }

	private void 不不丂丗业一上不丈(int 丒丐丑万丝丗七丕丑, Vector4 丐丈丒七不丁三丆三, Vector2 七丈与丈专丐上丒丂, float 丄丏丘丐业丁丗丛丂) { }

	private void 不丏丁万丌丒丘丅一() { }

	private void 丐丘世丟七业丒东丙() { }

	private void 丑上丑丁万世世丞丙() { }

	private void 丘世丂业丁且丂丘上() { }

}
