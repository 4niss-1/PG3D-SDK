//Type is in global namespace

internal sealed class UICharacterPositionModyfier : PGBehaviour
{
	internal class PositionDescription
	{
		[SerializeField]
		public CategoryNames Category; //Field offset: 0x10
		[SerializeField]
		public Transform Trans; //Field offset: 0x18

		public PositionDescription() { }

	}

	[CompilerGenerated]
	private sealed class 丅丗丙丗专丘三下丕
	{
		public Nullable<CategoryNames> itemCategory; //Field offset: 0x10

		public 丅丗丙丗专丘三下丕() { }

		internal bool 丌下世下丒与丌下且(PositionDescription c) { }

	}

	[SerializeField]
	private float lerpParam; //Field offset: 0x50
	[SerializeField]
	private Transform basePoint; //Field offset: 0x58
	[SerializeField]
	private StoreCharacterHelper storeCharacterHelper; //Field offset: 0x60
	[SerializeField]
	private List<PositionDescription> _positions; //Field offset: 0x68
	[SerializeField]
	private bool moveOnEnable; //Field offset: 0x70
	[SerializeField]
	private bool useBPoffset; //Field offset: 0x71
	private Vector3 丕丛一不丈三业业业; //Field offset: 0x74
	private Quaternion 不丞且丅三万专丌三; //Field offset: 0x80
	private Vector3 丐七万丏不丕世丐丛; //Field offset: 0x90

	public UICharacterPositionModyfier() { }

	private void OnEnable() { }

	public void SetPosition(Nullable<CategoryNames> 丂丅东且下一下东七, string 丅丅丈东三丈且东世 = null) { }

	private void Update() { }

	private void 丗丞丝与一东丂七丂(Vector3 丈万一丗丕专丌丌丑, Quaternion 丗丈东丟七三丞丟且, Vector3 丆丆丄世不丆丘三丂) { }

}
