namespace Rilisoft;

public class GameEventOpenChestButtonsView : MonoBehaviour
{
	private static 丞丅丌丂丐丅丂丗丁 丐丟丌业丙丏且丑万; //Field offset: 0x0
	private bool 丗丑丙三且丕一丄丟; //Field offset: 0x20
	private 丁不一丒丂丗丆东丂 丏丞丂丈万丗丞丐丈; //Field offset: 0x28
	private Vector3 丝丗不丛丅三世东丄; //Field offset: 0x30
	private int 丟丝丘东专万丘丙丂; //Field offset: 0x3C
	private int 丐世丕不丆丆丄丂丗; //Field offset: 0x40
	private bool 丕七上下丟丛不丅丄; //Field offset: 0x44
	[SerializeField]
	private GameEventOpenChestView _leftButton; //Field offset: 0x48
	[SerializeField]
	private GameEventOpenChestView _rightButton; //Field offset: 0x50
	[SerializeField]
	private Vector3 _oneButtonPosition; //Field offset: 0x58
	[SerializeField]
	private UILabel[] _chestNameLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject _hint; //Field offset: 0x70
	[SerializeField]
	private float _hintsShowDelayInSeconds; //Field offset: 0x78

	private static GameEventOpenChestButtonsView() { }

	public GameEventOpenChestButtonsView() { }

	private void Awake() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void SetNeedHideOpenButtons(GameEventChestOpenButtonView 丂东丟三丆一上丒丂) { }

	public void Setup(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东) { }

	private void 丆一专丝丒丗丄世一() { }

	private void 三东丞不上丁丑丈与(string 丟七且丞丛东丗三丘, int 丘丙丝与专丆东丞丘) { }

	private void 世东丕七丒一专丞丛() { }

	private void 业三不东上丗丐丒一() { }

	private void 丟下下丝丕丁丘三业(int 丛且丈丕丅上下世不) { }

}
