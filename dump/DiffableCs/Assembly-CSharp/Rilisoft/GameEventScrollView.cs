namespace Rilisoft;

public class GameEventScrollView : MonoBehaviour
{
	[SerializeField]
	[丟世世三下一七丆丄]
	private GameEventItemData _item; //Field offset: 0x20
	[SerializeField]
	[丟世世三下一七丆丄]
	private string _uid; //Field offset: 0x28
	[CompilerGenerated]
	private Action<GameEventScrollView> 丐万丙上丛世不丁丁; //Field offset: 0x30
	[SerializeField]
	private UIBasicSprite _itemTexture; //Field offset: 0x38
	[SerializeField]
	private UILabel _testLabel; //Field offset: 0x40

	public event Action<GameEventScrollView> 丐万丙上丛世不丁丁
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public GameEventItemData 与上万丞丒专丟七丘
	{
		 get { } //Length: 5
	}

	public string 专上丐丂世丁丘一一
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 丗三丟丗丞丕丝丛上
	{
		private get { } //Length: 204
	}

	public GameEventScrollView() { }

	[CompilerGenerated]
	public void add_OnClickAction(Action<GameEventScrollView> 丒丂丐丘丂三丅丐丕) { }

	public GameEventItemData get_Item() { }

	public string get_Uid() { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClickAction(Action<GameEventScrollView> 丒丂丐丘丂三丅丐丕) { }

	public void SetContainer(GameEventItemData 丈专丂七专丑业与丈, string 丅丐丝与一丌丛丑丒 = "") { }

	private UIBasicSprite 下上丑且丗丟上上丆() { }

	private void 丒丝专下专丐丛丛专() { }

}
