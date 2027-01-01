//Type is in global namespace

internal sealed class UICharacterPositionModyfier : PGBehaviour
{
	public class PositionDescription
	{
		[SerializeField]
		public CategoryNames Category; //Field offset: 0x10
		[SerializeField]
		public Transform Trans; //Field offset: 0x18

		public PositionDescription() { }

	}

	[CompilerGenerated]
	private sealed class 丂专万且丁七专专与
	{
		public Nullable<CategoryNames> itemCategory; //Field offset: 0x10

		public 丂专万且丁七专专与() { }

		internal bool 丛专万上丞丝丙丘七(PositionDescription c) { }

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
	private Vector3 丟丑与三一东丘丏与; //Field offset: 0x74
	private Quaternion 丛丂丆丅丅丝丕与下; //Field offset: 0x80
	private Vector3 丝且丈丁专丙丕上丞; //Field offset: 0x90

	public UICharacterPositionModyfier() { }

	private void OnEnable() { }

	public void SetPosition(Nullable<CategoryNames> 专丗丑丄下丕世万丌, string 丘专丙丟丌下丝丈丂 = null) { }

	private void Update() { }

	private void 一七丁丐丅七三三三(Vector3 一一丛与丝丝丅丞丏, Quaternion 不专且丕三丏丏丟专, Vector3 一丑丛丒丁丗丛丝丏) { }

}
