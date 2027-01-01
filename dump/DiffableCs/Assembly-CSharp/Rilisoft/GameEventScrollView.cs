namespace Rilisoft;

public class GameEventScrollView : MonoBehaviour
{
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private GameEventItemData _item; //Field offset: 0x20
	[SerializeField]
	[三且丅丄专丈且丂丂]
	private string _uid; //Field offset: 0x28
	[CompilerGenerated]
	private Action<GameEventScrollView> 下业丐东不与三东与; //Field offset: 0x30
	[SerializeField]
	private UIBasicSprite _itemTexture; //Field offset: 0x38
	[SerializeField]
	private UILabel _testLabel; //Field offset: 0x40

	public event Action<GameEventScrollView> 下业丐东不与三东与
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public string 一上丄上丝丌丙丒丅
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 丐一丘丁丒三上丆丄
	{
		 get { } //Length: 204
	}

	public GameEventItemData 东丁上世世上丄丘上
	{
		 get { } //Length: 5
	}

	public GameEventScrollView() { }

	[CompilerGenerated]
	public void add_OnClickAction(Action<GameEventScrollView> 丁丗世下七丒丑丏丒) { }

	public GameEventItemData get_Item() { }

	public string get_Uid() { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClickAction(Action<GameEventScrollView> 丁丗世下七丒丑丏丒) { }

	public void SetContainer(GameEventItemData 三三东专与丗丏丁丝, string 不丟丏丑丆丄丝丛丑 = "") { }

	private void 丆一专丝丒丗丄世一() { }

	private UIBasicSprite 上专与丂丗丁丐东七() { }

}
