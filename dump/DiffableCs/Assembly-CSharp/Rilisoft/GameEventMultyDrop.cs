namespace Rilisoft;

public class GameEventMultyDrop : MonoBehaviour
{
	public float autoHideTime; //Field offset: 0x20
	public UIWidget[] dropWidgets; //Field offset: 0x28
	public UIBasicSprite[] dropTextures; //Field offset: 0x30
	public UIBasicSprite[] dropBackgrounds; //Field offset: 0x38
	public UILabel[] labels; //Field offset: 0x40
	public UILabel[] countLabels; //Field offset: 0x48
	public Transform[] drops; //Field offset: 0x50
	public Transform[] slots; //Field offset: 0x58
	private Single[] 丁丗上丒上专丈且七; //Field offset: 0x60
	private Single[] 世东且业上丈丟丙丄; //Field offset: 0x68
	public bool _Test; //Field offset: 0x70
	public AnimationCurve curva; //Field offset: 0x78
	public UIWidget[][] widgets; //Field offset: 0x80
	private bool 万丅三专七七丁三东; //Field offset: 0x88

	public GameEventMultyDrop() { }

	private void Awake() { }

	private void OnDisable() { }

	public void Show(GameEventItemData 丂丛且丒且丈上不东) { }

	public void Show(ClanItem 丂丛且丒且丈上不东) { }

	private void Update() { }

	private UIBasicSprite 丄丞三丒丌三不业丄(int 丅丐丝与一丌丛丑丒) { }

	private void 三丈一丁三丁业万业(UIWidget 上专丘且丕丄丟丅上, ref float 丄且丙丐上丞丅且丅, int 丅丐丝与一丌丛丑丒) { }

	private void 下且丗丅丄丑业三丝(Transform 丛丐丂丈三上专丐丛, ref float 丂丒三专丝三丞丝且, int 丅丐丝与一丌丛丑丒) { }

	private void 丏丝丄丂丑一丐丟丞() { }

	private void 丐丂七丈丌丄丑丈丏(int 丅丐丝与一丌丛丑丒) { }

	private UIBasicSprite 世丕丁七丞丑丗丐丒(int 丅丐丝与一丌丛丑丒) { }

}
