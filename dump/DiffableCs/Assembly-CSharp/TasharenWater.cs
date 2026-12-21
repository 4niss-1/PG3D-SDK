//Type is in global namespace

[AddComponentMenu("Tasharen/Water")]
[ExecuteInEditMode]
[RequireComponent(typeof(Renderer))]
public class TasharenWater : MonoBehaviour
{
	internal enum 丗丈丄东七下丑丂丄 : int
	{
		Fastest = 0,
		Low = 1,
		Medium = 2,
		High = 3,
		Uber = 4,
	}

	private static bool 三丒东世丂丛专与下; //Field offset: 0x0
	public 丗丈丄东七下丑丂丄 quality; //Field offset: 0x20
	public LayerMask highReflectionMask; //Field offset: 0x24
	public LayerMask mediumReflectionMask; //Field offset: 0x28
	public bool keepUnderCamera; //Field offset: 0x2C
	private Transform 业专丑万丘丂丑世七; //Field offset: 0x30
	private Hashtable 七万丐丌不且三丗七; //Field offset: 0x38
	private RenderTexture 丐丐丌且专丘丟业丏; //Field offset: 0x40
	private int 一丐丕丞丈丅万丝丟; //Field offset: 0x48
	private Renderer 丏丒七丅东且三不丁; //Field offset: 0x50

	public LayerMask 一丕丝丙丛下丈丑世
	{
		 get { } //Length: 33
	}

	public bool 七三一七与丑丝世丌
	{
		 get { } //Length: 8
	}

	public int 三丟丗七一丒丞业丑
	{
		 get { } //Length: 31
	}

	public TasharenWater() { }

	private void Awake() { }

	public LayerMask get_reflectionMask() { }

	public int get_reflectionTextureSize() { }

	public bool get_useRefraction() { }

	public static 丗丈丄东七下丑丂丄 GetQuality() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnWillRenderObject() { }

	public static void SetQuality(丗丈丄东七下丑丂丄 丒丂丐上与丘丁世丒) { }

	private static void 丅丒丐丁不丝万且丗(ref Matrix4x4 丂不丟东且丘丄万丕, Vector4 丕丘一丁丛丁且丈丝) { }

	private static float 丅丗丏丅丗专丁丈上(float 丒丄丈丌丘七丐丈丙) { }

	private void 丆且丒丐丁丟下丕且(Camera 七不丏丙丐丟丑上业, Camera 不丞丌七丛世丞丅丅) { }

	private Camera 三丄丈一与三丄万丏(Camera 丙丂与丘丂丁丂丛丈, Material 丆丏丘业一且丝丘丕, int 丞东业一七丈丙丗与) { }

	private Vector4 下专专东丙且一丆丝(Camera 丏丙世丂丂丑丄丁专, Vector3 丈万一丗丕专丌丌丑, Vector3 丞丛丂专丌万专丂丈, float 丁丘世丟丟一丕丞丟) { }

	private void 丌不丁丏丂丟不丌下() { }

	private static void 丗世世丕丐业丑世丐(ref Matrix4x4 万丞业丐不丈丄七业, Vector4 丑不丌上丘丆一丅丕) { }

}
