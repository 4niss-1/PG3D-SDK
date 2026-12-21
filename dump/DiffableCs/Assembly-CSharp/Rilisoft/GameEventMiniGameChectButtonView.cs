namespace Rilisoft;

public class GameEventMiniGameChectButtonView : MonoBehaviour, 丁丗丝丄丈业丟不上<不下东丂三丅专丑下, 丝三丄世丁不丗丐丅>, 丅丆上与丘丒丈下丆<GameEventMiniGameChectButtonView>
{
	internal enum 丝三丄世丁不丗丐丅 : int
	{
		Default = 0,
		Ready = 1,
		Done = 2,
	}

	private 丝三丄世丁不丗丐丅 万丐丛丁世丁下丗丗; //Field offset: 0x20
	[CompilerGenerated]
	private 不下东丂三丅专丑下 <丏丐丙专丘丂上丒万>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Action<GameEventMiniGameChectButtonView> 业丑丄东丄不丞丅丕; //Field offset: 0x30
	[SerializeField]
	private UIBasicSprite _texture; //Field offset: 0x38
	[SerializeField]
	private UILabel _name; //Field offset: 0x40
	[SerializeField]
	private PriceView _spinPrice; //Field offset: 0x48
	[SerializeField]
	private GameObject _default; //Field offset: 0x50
	[SerializeField]
	private GameObject _ready; //Field offset: 0x58
	[SerializeField]
	private GameObject _done; //Field offset: 0x60
	[SerializeField]
	private UILabel _detailsCountLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject _spinAvailable; //Field offset: 0x70

	public override event Action<GameEventMiniGameChectButtonView> 业丑丄东丄不丞丅丕
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public override 丝三丄世丁不丗丐丅 一丒丕丁丝世丘丒丝
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public private override 不下东丂三丅专丑下 业三下丁不丌丏且东
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GameEventMiniGameChectButtonView() { }

	[CompilerGenerated]
	public override void add_Clicked(Action<GameEventMiniGameChectButtonView> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	public override 不下东丂三丅专丑下 get_Context() { }

	public override 丝三丄世丁不丗丐丅 get_Parameter() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public override void remove_Clicked(Action<GameEventMiniGameChectButtonView> 丒丂丐丘丂三丅丐丕) { }

	public override void set_Parameter(丝三丄世丁不丗丐丅 丒丂丐丘丂三丅丐丕) { }

	public override void Setup(不下东丂三丅专丑下 丅且下丛一丏世丗不, 丝三丄世丁不丗丐丅 上丅丒丏一不丈不不) { }

	public void U_Click() { }

	public void U_ShowInfo() { }

	private void 丁世下世上业下丞丘(int 丅丆丏丄七丂丑世七) { }

	private void 丒丝专下专丐丛丛专() { }

	[CompilerGenerated]
	private void 丝丛万一一专丛丐一(不下东丂三丅专丑下 丒丂丐丘丂三丅丐丕) { }

}
