//Type is in global namespace

internal sealed class ScreenZonesController : MonoBehaviour
{
	private class Area
	{
		public Transform TopLeft; //Field offset: 0x10
		public Transform BottomRight; //Field offset: 0x18
		public bool LeftHanded; //Field offset: 0x20
		public bool RightHanded; //Field offset: 0x21
		public GameObject Indication; //Field offset: 0x28

		public Area() { }

	}

	private class 丂上下不丕丒且万丘
	{
		internal Vector3 七万丁丞丒丒丘丛万; //Field offset: 0x10
		internal Vector2[] 与不丟不丞下且丝丟; //Field offset: 0x20
		internal bool 丄丕丂丕专丁丅上丘; //Field offset: 0x28

		public 丂上下不丕丒且万丘() { }

	}

	[CompilerGenerated]
	private sealed class 上且丞丁万专丛丝上
	{
		public Vector3 pos; //Field offset: 0x10
		public Comparison<Vector2> <>9__0; //Field offset: 0x20
		public Comparison<Vector2> <>9__1; //Field offset: 0x28

		public 上且丞丁万专丛丝上() { }

		internal int 丕丄世丛丑世丅与丈(Vector2 point1, Vector2 point2) { }

		internal int 丛世与丏丌丄世丈丌(Vector2 point1, Vector2 point2) { }

	}

	[CompilerGenerated]
	private sealed class 丞下丌世业丂丄丙丑
	{
		public Vector3 currentPosition; //Field offset: 0x10

		public 丞下丌世业丂丄丙丑() { }

		internal int 丙丝丘丆丟丗丙不东(Vector2 point1, Vector2 point2) { }

	}

	private ControlSizeController 万丌一与不丌丛不丟; //Field offset: 0x20
	private Area[] 丂七专三丘世丏东丝; //Field offset: 0x28
	[SerializeField]
	private GameObject ZoneBottonRight; //Field offset: 0x30
	[SerializeField]
	private GameObject ZoneTopLeft; //Field offset: 0x38
	[SerializeField]
	private Area[] Restricted; //Field offset: 0x40
	[SerializeField]
	private Area MapZone; //Field offset: 0x48
	[SerializeField]
	private Area ArsenalZone; //Field offset: 0x50

	public ScreenZonesController() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Update() { }

	internal bool 与丈丑三丑一丂丒丄(Vector3 七万丁丞丒丒丘丛万, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, out Vector2[] 与不丟不丞下且丝丟, bool 上丞丕丌丟丈七世丏 = true) { }

	private bool 丏丐丗东下世与丕丆(Vector3 七万丁丞丒丒丘丛万, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 专丑丌丌业丞专下万, out Vector2[] 与不丟不丞下且丝丟, bool 上丞丕丌丟丈七世丏 = true) { }

	internal Vector3 丒丗七丛丑丑丌七丑(Vector3 七万丁丞丒丒丘丛万, Vector3 不丐丕丕与丂三与丆, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 上丞丕丌丟丈七世丏 = true) { }

	private 丂上下不丕丒且万丘 丒业丂丟万丙丅东东(Vector3 丈万一丗丕专丌丌丑, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 专丑丌丌业丞专下万) { }

	private 丂上下不丕丒且万丘 专世一丗丆丐丗东东(Vector3 业丟丒专丑丞丕丞丑, Vector3 丈万一丗丕专丌丌丑, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 丘世丞世丙丞下丛万, bool 丞丒丟丛丏丙丙丘丛 = false) { }

	internal Vector3 丕丂世丂丈丘丟丘七(Vector3 七万丁丞丒丒丘丛万, Vector3 不丐丕丕与丂三与丆, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 上丞丕丌丟丈七世丏 = true) { }

	internal bool 丙丌丌丄丛三且丙上(Vector3 七万丁丞丒丒丘丛万, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, out Vector2[] 与不丟不丞下且丝丟, bool 上丞丕丌丟丈七世丏 = true) { }

	private Vector3 丙不丒丟万丙丂丁丞(丂上下不丕丒且万丘 业丑丞世丝丟丞丂丕, Vector3 东下业丙七丞下丞丆, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 专丑丌丌业丞专下万, bool 上丞丕丌丟丈七世丏) { }

	internal bool 业丅且下丗世万业与(Vector3 丈万一丗丕专丌丌丑, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 专丑丌丌业丞专下万) { }

	internal Vector3 东世七三万业丅丄丝(Vector3 丈万一丗丕专丌丌丑, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 专丑丌丌业丞专下万) { }

	private Vector3 丟丑一三不七专专丙(Vector3 七万丁丞丒丒丘丛万, Vector3 不丐丕丕与丂三与丆, float 与丗丄七丛一丅丝丝, Vector3 丆丆丄世不丆丘三丂, bool 专丑丌丌业丞专下万, bool 上丞丕丌丟丈七世丏 = true) { }

}
