//Type is in global namespace

internal class WorldPosIndicationsController : MonoBehaviour
{
	internal static WorldPosIndicationsController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	[SerializeField]
	private Transform baseItemsRoot; //Field offset: 0x20
	[SerializeField]
	private Transform createdItemsRoot; //Field offset: 0x28
	private Dictionary<Type, GameObject> 丆丈丘丑东不丆丟丞; //Field offset: 0x30
	internal Texture[] 业丒下三丛七丒三丗; //Field offset: 0x38
	public Texture markEnemyTexture; //Field offset: 0x40
	internal Dictionary<Int32, Texture> 丟业万世丒丘丏丐丅; //Field offset: 0x48

	public WorldPosIndicationsController() { }

	private void Awake() { }

	public T CreateItem() { }

	public void HideItems() { }

	private void OnDestroy() { }

	public void RemoveItem(ref WorldPosIndicationItem 丂丛且丒且丈上不东) { }

	public void ShowItems() { }

	internal Texture 丂丗丑丟丈不丂不丒(int 丅丐丝与一丌丛丑丒) { }

}
