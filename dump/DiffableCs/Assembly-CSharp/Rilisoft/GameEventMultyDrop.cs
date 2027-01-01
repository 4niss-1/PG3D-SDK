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
	private float[] 丌七丕业丒七东丘且; //Field offset: 0x60
	private float[] 丏丞不上丗丆丁七丏; //Field offset: 0x68
	public bool _Test; //Field offset: 0x70
	public AnimationCurve curva; //Field offset: 0x78
	public UIWidget[][] widgets; //Field offset: 0x80
	private bool 七丌业丄丏丞丈丗丐; //Field offset: 0x88

	public GameEventMultyDrop() { }

	private void Awake() { }

	private void OnDisable() { }

	public void Show(GameEventItemData 丂一丈七丈丂且丂丑) { }

	public void Show(ClanItem 丂一丈七丈丂且丂丑) { }

	private void Update() { }

	private void 丁丅丐丐业丏丞上与(int 不丟丏丑丆丄丝丛丑) { }

	private void 与丆三丂丈丙万丒万(Transform 丂丞一与丘丗丄丗七, ref float 七下世丕三丞丟丐丈, int 不丟丏丑丆丄丝丛丑) { }

	private void 世上丆丝七万丘东丒() { }

	private void 丛东与上丝专丙丅丒(UIWidget 丙丟丌丑一业丌不东, ref float 丐业丁丞不丕且与七, int 不丟丏丑丆丄丝丛丑) { }

	private UIBasicSprite 丛丟东世丈三不上丘(int 不丟丏丑丆丄丝丛丑) { }

	private UIBasicSprite 丟专丄业东丌丒且丏(int 不丟丏丑丆丄丝丛丑) { }

}
