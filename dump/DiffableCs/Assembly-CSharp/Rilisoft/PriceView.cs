namespace Rilisoft;

public class PriceView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UILabel> <>9__12_0; //Field offset: 0x8
		public static Action<GameObject> <>9__12_4; //Field offset: 0x10
		public static Action<GameObject> <>9__12_1; //Field offset: 0x18
		public static Action<UILabel> <>9__12_2; //Field offset: 0x20
		public static Action<GameObject> <>9__13_0; //Field offset: 0x28
		public static Action<UILabel> <>9__13_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void 丁丂丏丐丞专与丙丘(GameObject o) { }

		internal void 丄丁丝世三丆丂不丕(UILabel l) { }

		internal void 丅丆丛丅丐不丑丞专(GameObject o) { }

		internal void 丆丆丂且专三上与丅(UILabel l) { }

		internal void 丈与丄万丝下东丂丒(UILabel l) { }

		internal void 丘丂下万一丅下丘丈(GameObject o) { }

	}

	[CompilerGenerated]
	private sealed class 三丂丈万万万丁三万
	{
		public string text; //Field offset: 0x10

		public 三丂丈万万万丁三万() { }

		internal void 丆世丙丌丘万丐不东(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 东丄专丐丑与丏丟与
	{
		public string priceText; //Field offset: 0x10

		public 东丄专丐丑与丏丟与() { }

		internal void 丛丈丌上丌丛业丁丟(UILabel l) { }

	}

	[SerializeField]
	private UISprite _currencySprite; //Field offset: 0x20
	[SerializeField]
	private GameObject[] _disableIfFree; //Field offset: 0x28
	[SerializeField]
	private UILabel _labelFree; //Field offset: 0x30
	[SerializeField]
	private UILabel _labelPrice; //Field offset: 0x38
	[SerializeField]
	private UILabel[] _labelsPrice; //Field offset: 0x40
	[SerializeField]
	private UILabel[] _labelsRealPrice; //Field offset: 0x48
	[SerializeField]
	private GameObject _objCoins; //Field offset: 0x50
	[SerializeField]
	private GameObject _objGems; //Field offset: 0x58
	[CompilerGenerated]
	private Action 丐一丗世一上下丏东; //Field offset: 0x60

	public event Action 丐一丗世一上下丏东
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public PriceView() { }

	[CompilerGenerated]
	public void add_OnClicked(Action 丁丗世下七丒丑丏丒) { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClicked(Action 丁丗世下七丒丑丏丒) { }

	public void SetPrice(int 丘且丁丄丈丗丆丒与, bool 丟丕丄丂丛三丌业丂, string 一丏丑世丙丛东丏丐) { }

	public void SetRealPrice(string 丄七丏丝万万丈三且) { }

	private void 丘万丌下专丁丟丙丂() { }

	internal void 丟丏丑不丌丄上上七(丕万丑丗丏丟万东丟 丘且丁丄丈丗丆丒与, string 一丏丑世丙丛东丏丐 = null) { }

}
