//Type is in global namespace

internal sealed class BonusItem : MonoBehaviour
{
	public bool isActive; //Field offset: 0x20
	public bool isPickedUp; //Field offset: 0x21
	public 东丌不丁万万万丒七 playerPicked; //Field offset: 0x28
	public AudioClip[] itemSounds; //Field offset: 0x30
	public GameObject[] itemMdls; //Field offset: 0x38
	private bool 丙上丒丝世丏丝且且; //Field offset: 0x40
	private bool 丏丗专丈丛丝丂丕丒; //Field offset: 0x41
	private bool 上丁丄丕与丘丅丈丕; //Field offset: 0x42
	public 三专与不丞东且丑丒 type; //Field offset: 0x44
	public double expireTime; //Field offset: 0x48
	public bool isTimeBonus; //Field offset: 0x50
	public int mySpawnNumber; //Field offset: 0x54
	public int myIndex; //Field offset: 0x58
	private Transform 一丂七丘丘丟丅丛下; //Field offset: 0x60
	[SerializeField]
	private float _timeForHideBonuse; //Field offset: 0x68
	private float 丑业丟世丝丌业丝且; //Field offset: 0x6C
	[SerializeField]
	private GameObject _particleHideEffect; //Field offset: 0x70

	public BonusItem() { }

	public void ActivateBonus(三专与不丞东且丑丒 丝下专丂下与丛东丏, Vector3 丘丘丒下且七下丄丁, double 丕丑丞丂且不世专丘, int 丘丛上下三专丒丒丑, int 丒丐丑万丝丗七丕丑) { }

	private void Awake() { }

	public void DeactivateBonus() { }

	public void PickupBonus(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void UpdateBonus() { }

	private void 丌世不丟丆丛丒丑丌(bool 丐丏下下万世与丕世 = true) { }

}
