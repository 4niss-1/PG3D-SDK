//Type is in global namespace

internal class WorldPosIndicationsController : MonoBehaviour
{
	internal static WorldPosIndicationsController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	[SerializeField]
	private Transform baseItemsRoot; //Field offset: 0x20
	[SerializeField]
	private Transform createdItemsRoot; //Field offset: 0x28
	private Dictionary<Type, GameObject> 万丌丝丞丈丟专丑世; //Field offset: 0x30
	internal Texture[] 丅丅一丙丑不东丑三; //Field offset: 0x38
	public Texture markEnemyTexture; //Field offset: 0x40
	internal Dictionary<int, Texture> 业三下万万下三丝上; //Field offset: 0x48

	public WorldPosIndicationsController() { }

	private void Awake() { }

	public T CreateItem() { }

	public void HideItems() { }

	private void OnDestroy() { }

	public void RemoveItem(ref WorldPosIndicationItem 丂一丈七丈丂且丂丑) { }

	public void ShowItems() { }

	internal Texture 下东丄丄东丟丘万且(int 不丟丏丑丆丄丝丛丑) { }

}
