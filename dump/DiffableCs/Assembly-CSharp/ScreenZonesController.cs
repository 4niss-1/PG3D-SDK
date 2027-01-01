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

	[CompilerGenerated]
	private sealed class 丁丏丌一丗七且业丄
	{
		public Vector3 pos; //Field offset: 0x10
		public Comparison<Vector2> <>9__0; //Field offset: 0x20
		public Comparison<Vector2> <>9__1; //Field offset: 0x28

		public 丁丏丌一丗七且业丄() { }

		internal int 丏且丗丌丙丗且丏丑(Vector2 point1, Vector2 point2) { }

		internal int 世不不丂上上下业丈(Vector2 point1, Vector2 point2) { }

	}

	[CompilerGenerated]
	private sealed class 世业三三业丟一丆下
	{
		public Vector3 currentPosition; //Field offset: 0x10

		public 世业三三业丟一丆下() { }

		internal int 丟丒一专丈丙万不丛(Vector2 point1, Vector2 point2) { }

	}

	private class 丘专上七三丕三专丐
	{
		internal Vector3 丘丘丒下且七下丄丁; //Field offset: 0x10
		internal Vector2[] 世丑业丛丘不丆且丁; //Field offset: 0x20
		internal bool 且丏世丌丞丑丘丂下; //Field offset: 0x28

		public 丘专上七三丕三专丐() { }

	}

	private ControlSizeController 丙下丙且丈丒丆丄上; //Field offset: 0x20
	private Area[] 三丐且丅丌丑丆丟东; //Field offset: 0x28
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

	internal bool 一丆丘一丘丘丟三上(Vector3 丘丘丒下且七下丄丁, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, out Vector2[] 世丑业丛丘不丆且丁, bool 丅丝丏丌丐丒丙丈丄 = true) { }

	internal bool 七丝丄丟上丆丄与丂(Vector3 丘丘丒下且七下丄丁, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, out Vector2[] 世丑业丛丘不丆且丁, bool 丅丝丏丌丐丒丙丈丄 = true) { }

	private Vector3 丌丈丑一丕丞丄世丅(Vector3 丘丘丒下且七下丄丁, Vector3 不丆丈丄丛丆丁丏三, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 丆丐丂三丐丕丏一丗, bool 丅丝丏丌丐丒丙丈丄 = true) { }

	private bool 与丏七丕专丐丕与丘(Vector3 丘丘丒下且七下丄丁, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 丆丐丂三丐丕丏一丗, out Vector2[] 世丑业丛丘不丆且丁, bool 丅丝丏丌丐丒丙丈丄 = true) { }

	internal bool 丑丂上丞丝世万东三(Vector3 一一丛与丝丝丅丞丏, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 丆丐丂三丐丕丏一丗) { }

	private 丘专上七三丕三专丐 丒丅丂丏世丄丕丞丟(Vector3 一一丛与丝丝丅丞丏, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 丆丐丂三丐丕丏一丗) { }

	private 丘专上七三丕三专丐 丕万上丅丅丈丕丟丘(Vector3 专丞丞东丗丒丛世世, Vector3 一一丛与丝丝丅丞丏, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 下一东丘一丙万与丈, bool 丛丝丒丘东丟丐丝专 = false) { }

	internal Vector3 丕世丐丘丌丅专丄万(Vector3 一一丛与丝丝丅丞丏, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 丆丐丂三丐丕丏一丗) { }

	internal Vector3 丙丁万专不丁丙丞丂(Vector3 丘丘丒下且七下丄丁, Vector3 不丆丈丄丛丆丁丏三, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 丅丝丏丌丐丒丙丈丄 = true) { }

	private Vector3 丛一不丐丌三世且业(丘专上七三丕三专丐 七上业丄丙七三丏下, Vector3 下世东业丙丈丁丆丐, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 丆丐丂三丐丕丏一丗, bool 丅丝丏丌丐丒丙丈丄) { }

	internal Vector3 丝丁丕丅专丁丟丛与(Vector3 丘丘丒下且七下丄丁, Vector3 不丆丈丄丛丆丁丏三, float 万世丈丄丄丈丗丆丐, Vector3 一丑丛丒丁丗丛丝丏, bool 丅丝丏丌丐丒丙丈丄 = true) { }

}
