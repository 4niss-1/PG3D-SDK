//Type is in global namespace

public class ProgressBarHealth : MonoBehaviour
{
	public enum 不万丆丈丄一丝丅三
	{
		Off = 0,
		Health = 1,
		Armor = 2,
		Mech = 3,
		Demon = 4,
		Samurai = 5,
		injured = 6,
		Vehicle = 7,
	}

	public static bool ShowRealHealth; //Field offset: 0x0
	public Color[] barColors; //Field offset: 0x20
	public Color[] barBackColors; //Field offset: 0x28
	public GameObject healthBar; //Field offset: 0x30
	public Transform healthProgress; //Field offset: 0x38
	public UILabel healthLabel; //Field offset: 0x40
	public UISprite healthSprite; //Field offset: 0x48
	public UIBasicSprite barSprite; //Field offset: 0x50
	public UIBasicSprite barBackSprite; //Field offset: 0x58
	private float 东丆丒丞丞上万一上; //Field offset: 0x60
	public 不万丆丈丄一丝丅三 curTypeBar; //Field offset: 0x64
	private float 丈七七一丑丄与与丞; //Field offset: 0x68
	private float 丗丁丆与业与丒丈丝; //Field offset: 0x6C
	private StringBuilder 世丛且丘东丑丗丗丗; //Field offset: 0x70

	private float 丆丂丂三丗下丂丏下
	{
		 get { } //Length: 942
	}

	private float 且丅专丛丂丛丆世下
	{
		 get { } //Length: 976
	}

	private float 丛丝丛丁三且上丂一
	{
		 get { } //Length: 735
	}

	private static ProgressBarHealth() { }

	public ProgressBarHealth() { }

	public void SetTypeBar(不万丆丈丄一丝丅三 丂丆下丗专丄丒丑不) { }

	private void Start() { }

	private void Update() { }

	public void UpdateHealthBar(float 下丘丕丏且七一万丛 = -1) { }

	public void UpdateStringBuilder() { }

	private float 不丙丞专一丄下丗丆() { }

	private float 丑七专丆丗东丌丑丟() { }

	private float 丕丏丈丗丂不东丆丟() { }

}
