//Type is in global namespace

public class ClanTankPlaceableItemPoint : PGBehaviour
{
	public ClanTankBuildBase tankBuildBase; //Field offset: 0x50
	public 丙丝丂丝丒丌丒且七 itemType; //Field offset: 0x58
	public PlaceableItemSettings itemSettings; //Field offset: 0x60
	public string category; //Field offset: 0x68
	public string subcategory; //Field offset: 0x70
	public int placeId; //Field offset: 0x78
	public List<GameObject> enableOnActive; //Field offset: 0x80
	public List<GameObject> enableOnInactive; //Field offset: 0x88
	public List<GameObject> enableOnSelect; //Field offset: 0x90
	public bool Active; //Field offset: 0x98
	private float 业丗丑丐丗业丈专东; //Field offset: 0x9C

	public bool 一丕世丌丆丂丝丆世
	{
		 get { } //Length: 105
	}

	public ClanTankPlaceableItemPoint() { }

	public bool get_Selected() { }

	public virtual void Init(ClanTankBuildBase 丂世丄丘丐丞专世七, int 与一东专丐丑七不丟) { }

	public virtual void Select() { }

	public virtual bool Setup(PlaceableItemSettings 丁东东一专业丐丘丆) { }

	public void SetupPlaced() { }

	private void Start() { }

	public virtual void UpdateView() { }

	private void 不丛丐丏丆万且丑七() { }

}
