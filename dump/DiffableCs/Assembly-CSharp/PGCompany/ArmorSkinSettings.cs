namespace PGCompany;

[CreateAssetMenu(fileName = "ArmorSkinSettings", menuName = "Rilisoft/SO/Armor Skin Settings")]
public class ArmorSkinSettings : ScriptableObject
{
	[SerializeField]
	private List<string> _armorIds; //Field offset: 0x18
	[SerializeField]
	private string _localizationKey; //Field offset: 0x20
	[SerializeField]
	private string _parentArmorId; //Field offset: 0x28
	[SerializeField]
	private Vector3 _positionShop; //Field offset: 0x30
	[SerializeField]
	private Vector3 _rotationShop; //Field offset: 0x3C
	[SerializeField]
	private float _scaleShop; //Field offset: 0x48

	public List<string> ArmorIds
	{
		 get { } //Length: 5
	}

	public bool IsFree
	{
		 get { } //Length: 111
	}

	internal bool IsFromAvatarSet
	{
		 get { } //Length: 84
	}

	internal int LevelOpen
	{
		 get { } //Length: 84
	}

	public string LocalizationKey
	{
		 get { } //Length: 27
	}

	public string Name
	{
		 get { } //Length: 7
	}

	internal Vector3 PositionShop
	{
		 get { } //Length: 19
	}

	internal 丕万丑丗丏丟万东丟 Price
	{
		 get { } //Length: 84
	}

	internal Vector3 RotationShop
	{
		 get { } //Length: 19
	}

	internal float ScaleShop
	{
		 get { } //Length: 6
	}

	internal int SkinIndex
	{
		 get { } //Length: 199
	}

	public ArmorSkinSettings() { }

	public List<string> get_ArmorIds() { }

	public bool get_IsFree() { }

	internal bool get_IsFromAvatarSet() { }

	internal int get_LevelOpen() { }

	public string get_LocalizationKey() { }

	public string get_Name() { }

	internal Vector3 get_PositionShop() { }

	internal 丕万丑丗丏丟万东丟 get_Price() { }

	internal Vector3 get_RotationShop() { }

	internal float get_ScaleShop() { }

	internal int get_SkinIndex() { }

	public List<int> 丆丆东专一专且专世() { }

	public int 三且丒丙丘一丁专专() { }

}
