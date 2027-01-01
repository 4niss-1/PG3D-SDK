//Type is in global namespace

[AddComponentMenu("Tasharen/Water")]
[ExecuteInEditMode]
[RequireComponent(typeof(Renderer))]
public class TasharenWater : MonoBehaviour
{
	public enum 丒丑丁丈世丒丅不业
	{
		Fastest = 0,
		Low = 1,
		Medium = 2,
		High = 3,
		Uber = 4,
	}

	private static bool 上丟丝丏丁丌丕不东; //Field offset: 0x0
	public 丒丑丁丈世丒丅不业 quality; //Field offset: 0x20
	public LayerMask highReflectionMask; //Field offset: 0x24
	public LayerMask mediumReflectionMask; //Field offset: 0x28
	public bool keepUnderCamera; //Field offset: 0x2C
	private Transform 丑上丁丞专丏下丘丝; //Field offset: 0x30
	private Hashtable 丅丕丑丄丘丟丟丕丞; //Field offset: 0x38
	private RenderTexture 与丂东丏一丆世丏丗; //Field offset: 0x40
	private int 专丘丈七丆丆上丂与; //Field offset: 0x48
	private Renderer 业丄丛丌丑丌丅一丙; //Field offset: 0x50

	public int 三一丛丛丘万丘世业
	{
		 get { } //Length: 31
	}

	public bool 且七丝丒下且专丁丒
	{
		 get { } //Length: 8
	}

	public LayerMask 丙万丞丝上丗丞丝丞
	{
		 get { } //Length: 33
	}

	public TasharenWater() { }

	private void Awake() { }

	public LayerMask get_reflectionMask() { }

	public int get_reflectionTextureSize() { }

	public bool get_useRefraction() { }

	public static 丒丑丁丈世丒丅不业 GetQuality() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnWillRenderObject() { }

	public static void SetQuality(丒丑丁丈世丒丅不业 丝丛丅丅丄不丙丏东) { }

	private Vector4 丄丂丟业丒丄丌与丙(Camera 东丟丘下丞丛业丂丟, Vector3 一一丛与丝丝丅丞丏, Vector3 丄业丗万丈与与丐七, float 上丗丟一丐丒丌丟丑) { }

	private void 丆业丆丛且丄东丛丑() { }

	private static void 丈丅丗丑丂丘丐丝丁(ref Matrix4x4 丁丕丞不丗丙世丝丟, Vector4 丟丘丅丞丑丟丅丈丂) { }

	private static void 三丂七且丏丘丗丟一(ref Matrix4x4 丆丞丙丆丌业三丝丒, Vector4 丁丑一与丁与丛丛丐) { }

	private void 与且丏丝丄一业丝三(Camera 丁专业丛三下不专丘, Camera 丒丂丞丂下丕丒丑丗) { }

	private Camera 且丑三东丟丗万丐丟(Camera 丐与丆丟三七专丘东, Material 丆万三七上七下一万, int 且丞丕丟专丗下世丟) { }

	private static float 丟丝业东丄丘丁不三(float 东丞丗下不丒丘丏不) { }

}
