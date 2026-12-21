namespace Rilisoft;

public class Scroll3dOfferItemCellView : BaseOfferItemCellView
{
	[CompilerGenerated]
	private sealed class 丈丘丆丕丌世丘丝东
	{
		public Scroll3dOfferItemCellView <>4__this; //Field offset: 0x10
		public ItemRecord weaponRecord; //Field offset: 0x18
		public CategoryNames category; //Field offset: 0x20
		public Action<GameObject, Vector3, Vector3, Single> applyModel; //Field offset: 0x28
		public WeaponSounds ws; //Field offset: 0x30
		public Func<Boolean> isCurrent; //Field offset: 0x38

		public 丈丘丆丕丌世丘丝东() { }

		internal void 丂七丑七一下且丑丅(GameObject ready) { }

		internal void 七丐丆丗丂丒与丙丅(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, float scaleCoefShop) { }

		internal void 不丆三三专与与丐丛(GameObject pref) { }

		internal void 丒业丏专东世丈专上(GameObject manipulateObject, Vector3 positionShop, Vector3 rotationShop, string readableName, float scaleCoefShop, int tier, int league) { }

	}

	[CompilerGenerated]
	private sealed class 上且丞丁万专丛丝上
	{
		public Scroll3dOfferItemCellView <>4__this; //Field offset: 0x10
		public int binding; //Field offset: 0x18
		public string itemId; //Field offset: 0x20
		public ItemRecord weaponRecord; //Field offset: 0x28

		public 上且丞丁万专丛丝上() { }

		internal void 七丌不丈丈丌丈下丌(GameObject loaded) { }

		internal bool 业丗丙丘丞三丝且丛() { }

	}

	private const float 丟不丙丂丐上丏万丞; //Field offset: 0x0
	private const float 丑丂下一丗业丑丝丅; //Field offset: 0x0
	[SerializeField]
	private Transform _body; //Field offset: 0x38
	[SerializeField]
	private Transform _centerObject; //Field offset: 0x40
	[SerializeField]
	private ButtonHandler _clickHandler; //Field offset: 0x48
	[SerializeField]
	private GameObject _modelHandler; //Field offset: 0x50
	private UIPanel 万丄丗东丟丐七丌且; //Field offset: 0x58
	[SerializeField]
	private AnimationCurve _scaleCurve; //Field offset: 0x60
	[SerializeField]
	private UIWidget _sizeBounds; //Field offset: 0x68
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x70
	private int 万三业万一七丒不丘; //Field offset: 0x78

	protected virtual ButtonHandler 七丟与丈丛东丐丒专
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 世丕丁七丞丑丗丐丒
	{
		private get { } //Length: 107
	}

	private UIPanel 丝丘不丗丏丛业丂丑
	{
		private get { } //Length: 187
	}

	public Scroll3dOfferItemCellView() { }

	public virtual void Set(OfferItem 丂丛且丒且丈上不东, Action<BaseOfferItemCellView> 与且丑丛丛世丟一三) { }

	public virtual void SetSelected(bool 万不三万丈东丙丏丗) { }

	protected virtual void Update() { }

	private UIBasicSprite 下专丆丙丟丑丈丁且() { }

	private void 丒万丕丙丂不丘丒丘() { }

	private void 丕三专且丙丐丁万丕() { }

	private void 丝一丛与丘丝丌专且(ItemRecord 业丐丕丐世上丅丝下, GameObject 丏丛专丟丗专丈业不, Func<Boolean> 七专丌三丄丗丈丌不) { }

	protected virtual ButtonHandler 丝世丑丝丛七丐丙丛() { }

	private void 丝丛丒丁一丕丅丌上() { }

	private UIPanel 丟丛丘专丗丅专专万() { }

}
