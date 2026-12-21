//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Draw Call")]
[ExecuteInEditMode]
public class UIDrawCall : MonoBehaviour
{
	internal sealed class 与丟万丄丅且丟丌丑 : MulticastDelegate
	{

		public 与丟万丄丅且丟丌丑(object 丄丁丆业专世丛三且, IntPtr 万且丝丅丝专与世丕) { }

		public override IAsyncResult BeginInvoke(Material 丆丏丘业一且丝丘丕, AsyncCallback 与丅丞专丆丈丄且丞, object 丄丁丆业专世丛三且) { }

		public override void EndInvoke(IAsyncResult 丁丆丑丝丟丑丄丞丒) { }

		public override void Invoke(Material 丆丏丘业一且丝丘丕) { }

	}

	internal enum 丗丁丑七下丟丘与与 : int
	{
		None = 0,
		TextureMask = 1,
		SoftClip = 3,
		ConstrainButDontClip = 4,
	}

	private static 丆不丆丐丈世丕东丏<UIDrawCall> 上与丌上丙丝丏丅专; //Field offset: 0x0
	private const int 丌七丝丞丟丗丄东丙; //Field offset: 0x0
	private static 丆不丆丐丈世丕东丏<UIDrawCall> 丒丘丌丛丛专与业下; //Field offset: 0x8
	private static List<Int32[]> 丌丆业专丂丙东万丘; //Field offset: 0x10
	private static Int32[] 与丁丘丛上丏丝万丑; //Field offset: 0x18
	private static Int32[] 三三且与丄丆丒丈丕; //Field offset: 0x20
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
	public 丆不丆丐丈世丕东丏<Vector3> verts; //Field offset: 0x50
	[HideInInspector]
	public 丆不丆丐丈世丕东丏<Vector3> norms; //Field offset: 0x58
	[HideInInspector]
	public 丆不丆丐丈世丕东丏<Vector4> tans; //Field offset: 0x60
	[HideInInspector]
	public 丆不丆丐丈世丕东丏<Vector2> uvs; //Field offset: 0x68
	[HideInInspector]
	public 丆不丆丐丈世丕东丏<Color32> cols; //Field offset: 0x70
	private Material 丄三丐丈丞丗业三丕; //Field offset: 0x78
	private Texture 丟世丌丌上丆且丟丗; //Field offset: 0x80
	private Texture 七丁丙丗丒上丕丕丐; //Field offset: 0x88
	private Shader 丛丅丟世一七丁七丅; //Field offset: 0x90
	private int 丅丑上丐下世丒丛丄; //Field offset: 0x98
	private Transform 业专丑万丘丂丑世七; //Field offset: 0xA0
	private Mesh 丝丅丌丝万下丆不丁; //Field offset: 0xA8
	private MeshFilter 丝丝丙且东丑丙丕丆; //Field offset: 0xB0
	private MeshRenderer 世丈一丞业业丛丗丘; //Field offset: 0xB8
	private Material 丌丐万一丆丗东丒丟; //Field offset: 0xC0
	private Int32[] 且与一丛且丝丝丌丐; //Field offset: 0xC8
	private bool 不与丅丛一丏三上专; //Field offset: 0xD0
	private bool 七业丕丏上丘丏丟丏; //Field offset: 0xD1
	private int 丏东丛丞丂上七丑丏; //Field offset: 0xD4
	private int 丑丄且世丙丝丑丞丌; //Field offset: 0xD8
	public bool isDirty; //Field offset: 0xDC
	private bool 上且下东丟世下丆丂; //Field offset: 0xDD
	public 与丟万丄丅且丟丌丑 onRender; //Field offset: 0xE0
	private string 七丘丞专丐不丗丘丒; //Field offset: 0xE8
	private StringBuilder 世与丌丑丙丂丁丙且; //Field offset: 0xF0
	private string 丟丐专七丑丄丛三一; //Field offset: 0xF8

	public bool 七世丝丟丆万上丆不
	{
		 get { } //Length: 11
	}

	public Texture 丆上丁丁丈丂丑业与
	{
		 get { } //Length: 8
		 set { } //Length: 210
	}

	public Texture 万三丘上丘丙七丙丟
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public static 丆不丆丐丈世丕东丏<UIDrawCall> 上丒与丌丘丂专与丅
	{
		 get { } //Length: 78
	}

	public Shader 下丛东丂上丑丟丝丅
	{
		 get { } //Length: 8
		 set { } //Length: 231
	}

	public Material 丒丁一丝丁世一世丕
	{
		 get { } //Length: 8
	}

	public int 丒丁丁东丆丟丝且业
	{
		 get { } //Length: 7
		 set { } //Length: 150
	}

	public int 专上丌丞万丗不丐丑
	{
		 get { } //Length: 133
		 set { } //Length: 319
	}

	public int 丗丑且丛丘不丌七下
	{
		 get { } //Length: 116
	}

	[Obsolete("Use UIDrawCall.activeList")]
	public static 丆不丆丐丈世丕东丏<UIDrawCall> 且七且丄上丌丂上东
	{
		 get { } //Length: 78
	}

	public int 东下丄一下丈丌丏与
	{
		 get { } //Length: 137
	}

	public Transform 东丙七丁一丟丗世丑
	{
		 get { } //Length: 136
	}

	public static 丆不丆丐丈世丕东丏<UIDrawCall> 丞丄万丏丒丛世丄上
	{
		 get { } //Length: 79
	}

	public Material 丟丏丟不丈丗丗丒丟
	{
		 get { } //Length: 5
		 set { } //Length: 131
	}

	private static UIDrawCall() { }

	public UIDrawCall() { }

	private void Awake() { }

	public static void ClearAll() { }

	public static int Count(UIPanel 丂丟上下丏不丝丒一) { }

	public static UIDrawCall Create(UIPanel 丂丟上下丏不丝丒一, Material 丆丏丘业一且丝丘丕, Texture 三专不丌丛丘丏万丌, Shader 下丛东丂上丑丟丝丅, Texture 丛丞丗三丑与下上专) { }

	public static void Destroy(UIDrawCall 与下丏万丑不下丏丂) { }

	public static 丆不丆丐丈世丕东丏<UIDrawCall> get_activeList() { }

	public Material get_baseMaterial() { }

	public Transform get_cachedTransform() { }

	public Material get_dynamicMaterial() { }

	public int get_finalRenderQueue() { }

	public static 丆不丆丐丈世丕东丏<UIDrawCall> get_inactiveList() { }

	public bool get_isClipped() { }

	public static 丆不丆丐丈世丕东丏<UIDrawCall> get_list() { }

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

	public void set_baseMaterial(Material 丒丂丐丘丂三丅丐丕) { }

	public void set_mainTexture(Texture 丒丂丐丘丂三丅丐丕) { }

	public void set_maskTexture(Texture 丒丂丐丘丂三丅丐丕) { }

	public void set_renderQueue(int 丒丂丐丘丂三丅丐丕) { }

	public void set_shader(Shader 丒丂丐丘丂三丅丐丕) { }

	public void set_sortingOrder(int 丒丂丐丘丂三丅丐丕) { }

	public void UpdateGeometry(int 不上丁丝不丁七与丙) { }

	private Material 万丆丌业丏不丟丏东() { }

	private void 上丁丘丏业丌丙丌下() { }

	private Int32[] 下丝丗丒丕丗丞丅丘(int 七东丐丘业上下丑丕, int 一丏三上专丒且上世) { }

	private void 丌丘丌丂下丕丘上丙(int 丄三东丂丘丅丅丄一, Vector4 丝丂丐丏丂上丆且丒, Vector2 丁丑下丗丂业丁丝丒, float 七丁七丆一丗丛丅丛) { }

	private void 丗丄三世丄专丄业丞() { }

	private void 且且下丌丙万丕丂丈() { }

	private void 世与丙上业丙丁丅丟() { }

	private static UIDrawCall 丟丄丗丑不三丏丄万(string 丆万丘丑七专丆七且, UIPanel 丆丘世丁一三丗丁丌, Material 丆丏丘业一且丝丘丕, Texture 三专不丌丛丘丏万丌, Shader 下丛东丂上丑丟丝丅, Texture 丛丞丗三丑与下上专) { }

	private static UIDrawCall 丟丄丗丑不三丏丄万(string 丆万丘丑七专丆七且) { }

}
