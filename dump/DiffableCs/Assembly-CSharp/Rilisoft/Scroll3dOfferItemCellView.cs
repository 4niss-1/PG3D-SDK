namespace Rilisoft;

public class Scroll3dOfferItemCellView : BaseOfferItemCellView
{
	[CompilerGenerated]
	private sealed class 丁丏丌一丗七且业丄
	{
		public Scroll3dOfferItemCellView <>4__this; //Field offset: 0x10
		public int binding; //Field offset: 0x18
		public string itemId; //Field offset: 0x20
		public ItemRecord weaponRecord; //Field offset: 0x28

		public 丁丏丌一丗七且业丄() { }

		internal void 与业丗丁与丕丅业不(GameObject loaded) { }

		internal bool 丘丝世丝丅业丈万丁() { }

	}

	[CompilerGenerated]
	private sealed class 丙丈业丒不丕丌丂丆
	{
		public Scroll3dOfferItemCellView <>4__this; //Field offset: 0x10
		public ItemRecord weaponRecord; //Field offset: 0x18
		public CategoryNames category; //Field offset: 0x20
		public Action<GameObject, Vector3, Vector3, float> applyModel; //Field offset: 0x28
		public WeaponSounds ws; //Field offset: 0x30
		public Func<bool> isCurrent; //Field offset: 0x38

		public 丙丈业丒不丕丌丂丆() { }

		internal void 丈七丘丂一丕与丛上(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

		internal void 丑丗不丐丂且世丑上(GameObject ready) { }

		internal void 丛业丘且丟丟丂丒丁(GameObject pref) { }

		internal void 丝丑三上丑丄丏与三(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, float scaleCoefShop) { }

	}

	private const float 丐上业丄不专丘丁七; //Field offset: 0x0
	private const float 丏七丗世丁丏下世丄; //Field offset: 0x0
	[SerializeField]
	private Transform _body; //Field offset: 0x38
	[SerializeField]
	private Transform _centerObject; //Field offset: 0x40
	[SerializeField]
	private ButtonHandler _clickHandler; //Field offset: 0x48
	[SerializeField]
	private GameObject _modelHandler; //Field offset: 0x50
	private UIPanel 丛丝三丘丗丘丌三专; //Field offset: 0x58
	[SerializeField]
	private AnimationCurve _scaleCurve; //Field offset: 0x60
	[SerializeField]
	private UIWidget _sizeBounds; //Field offset: 0x68
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x70
	private int 万七丞丘丂丒七万丝; //Field offset: 0x78

	private UIPanel 七七不丌丑丟丄丏丌
	{
		 get { } //Length: 187
	}

	protected override ButtonHandler 丙东与丑丝丐下丌业
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 丛丟东世丈三不上丘
	{
		 get { } //Length: 107
	}

	public Scroll3dOfferItemCellView() { }

	public override void Set(OfferItem 丂一丈七丈丂且丂丑, Action<BaseOfferItemCellView> 丒丞丑丐东丒丟丙丙) { }

	public override void SetSelected(bool 丆下一三世丈丞丆东) { }

	protected override void Update() { }

	private void 七东丒丌东世且与世(ItemRecord 丏不上丟丘丞丐东丘, GameObject 丂万丁不上丐专丛丝, Func<bool> 丑丂丛东丟丅丕丛业) { }

	private UIBasicSprite 丄丈上万丞世万丄丘() { }

	private UIPanel 丈世不丂且丐丙与丟() { }

	protected override ButtonHandler 丕丄丒丛丌丝丄与丙() { }

	private void 丙东丄丁且丂万世万() { }

	private void 东上下丝丙丑丕丏丟() { }

	private void 丟丂丏且且丒丒丅不() { }

}
