//Type is in global namespace

internal sealed class BonusItem : MonoBehaviour
{
	public bool isActive; //Field offset: 0x20
	public bool isPickedUp; //Field offset: 0x21
	public 万不丝丐丝丘丈且丌 playerPicked; //Field offset: 0x28
	public AudioClip[] itemSounds; //Field offset: 0x30
	public GameObject[] itemMdls; //Field offset: 0x38
	private bool 万丐丝三且丁七世丐; //Field offset: 0x40
	private bool 丙丏且丅一丟东丛丕; //Field offset: 0x41
	private bool 丘丘且万丛世下丙七; //Field offset: 0x42
	public 丆一专丅丏一丂丞丒 type; //Field offset: 0x44
	public double expireTime; //Field offset: 0x48
	public bool isTimeBonus; //Field offset: 0x50
	public int mySpawnNumber; //Field offset: 0x54
	public int myIndex; //Field offset: 0x58
	private Transform 不丘丘丏东丂东丅世; //Field offset: 0x60
	[SerializeField]
	private float _timeForHideBonuse; //Field offset: 0x68
	private float 丆上七丙世丛丌丑三; //Field offset: 0x6C
	[SerializeField]
	private GameObject _particleHideEffect; //Field offset: 0x70

	public BonusItem() { }

	public void ActivateBonus(丆一专丅丏一丂丞丒 丟丆丆丐丝丙万丑且, Vector3 七万丁丞丒丒丘丛万, double 一丐且丗丅万丝三丑, int 丐丆不一一丘丞丆丙, int 丄三东丂丘丅丅丄一) { }

	private void Awake() { }

	public void DeactivateBonus() { }

	public void PickupBonus(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public void UpdateBonus() { }

	private void 万且下业丅东丐东万(bool 丟丕丝丏丏丞一世七 = true) { }

}
