//Type is in global namespace

public class GliderShop : MonoBehaviour
{
	private const string 专丅丒七不专丐万与; //Field offset: 0x0
	public 不丄丙丄世专丕下专 GliderType; //Field offset: 0x20
	public string ShopAnimationClipName; //Field offset: 0x28
	public SkinnedMeshRenderer Arms; //Field offset: 0x30
	public GameObject StopObjectForSkinSetting; //Field offset: 0x38
	public Animation Animation; //Field offset: 0x40
	public string customNameShopPersAnimation; //Field offset: 0x48
	[Header("Подъем перса в магазине с глайдером")]
	public float ShopYOffset; //Field offset: 0x50
	[Header("Отклонение по X в магазине с глайдером")]
	public float ShopXOffset; //Field offset: 0x54
	[HideInInspector]
	public Quaternion InitialRotation; //Field offset: 0x58
	[SerializeField]
	internal bool hidePlayer; //Field offset: 0x68
	public Vector3 shopCharPivotOffset; //Field offset: 0x6C
	private Animator 丄丙且丗一不丁丙三; //Field offset: 0x78
	private int 丏下七上丈东丐一下; //Field offset: 0x80

	public GliderShop() { }

	private void Awake() { }

	internal void 丐丐世丁东丆专丆世() { }

}
