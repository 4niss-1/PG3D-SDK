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

		internal void 丈一东万丄七与丙与(GameObject o) { }

		internal void 上丄丐上丒上丆七与(UILabel l) { }

		internal void 下丒丂上丝丟丝丘一(UILabel l) { }

		internal void 丘万丕丘丅不不万专(GameObject o) { }

		internal void 丛且丁丁丞丂丗丅东(GameObject o) { }

		internal void 丟丄七业丘专万丒丕(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丗丂丞专东丞一三丟
	{
		public string text; //Field offset: 0x10

		public 丗丂丞专东丞一三丟() { }

		internal void 丑丏下丘丄丅下七丕(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丝丗丒丏丛三业丛丒
	{
		public string priceText; //Field offset: 0x10

		public 丝丗丒丏丛三业丛丒() { }

		internal void 东丈一丝丌丝一七丙(UILabel l) { }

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
	private Action 丁丙丞丞丛与丂一丗; //Field offset: 0x60

	public event Action 丁丙丞丞丛与丂一丗
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public PriceView() { }

	[CompilerGenerated]
	public void add_OnClicked(Action 丒丂丐丘丂三丅丐丕) { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClicked(Action 丒丂丐丘丂三丅丐丕) { }

	public void SetPrice(int 丕业丕丄三丏丗七专, bool 丛且丗东东上丑一丆, string 丗丌七且丏丈与丙一) { }

	public void SetRealPrice(string 丁业丞万丌丄丘丕上) { }

	private void 一丟丄丂丅丘丈世丌() { }

	internal void 丁下丒丟丙不世丈丙(丘东丏不丟七丌一一 丕业丕丄三丏丗七专, string 丗丌七且丏丈与丙一 = null) { }

}
