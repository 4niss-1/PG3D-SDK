//Type is in global namespace

public class ProgressBarHealth : MonoBehaviour
{
	internal enum 丈三世丒丄专不丘丟 : int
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
	private float 丒丂东丂丗丕世下丅; //Field offset: 0x60
	public 丈三世丒丄专不丘丟 curTypeBar; //Field offset: 0x64
	private float 丈丐世丌丏丗东下丒; //Field offset: 0x68
	private float 东丘世下丈专丑丗下; //Field offset: 0x6C
	private StringBuilder 世与丌丑丙丂丁丙且; //Field offset: 0x70

	private float 丄丝丛且丁丈与世丌
	{
		private get { } //Length: 735
	}

	private float 与世七丌一丆丅丂丛
	{
		private get { } //Length: 976
	}

	private float 丐三丄丛丏丝丏丐丟
	{
		private get { } //Length: 942
	}

	private static ProgressBarHealth() { }

	public ProgressBarHealth() { }

	public void SetTypeBar(丈三世丒丄专不丘丟 丂丅专丈丆丌且世东) { }

	private void Start() { }

	private void Update() { }

	public void UpdateHealthBar(float 丌丞丒与丅万丛三丏 = -1) { }

	public void UpdateStringBuilder() { }

	private float 丈三上业下且丅上丗() { }

	private float 丌丐不丈三丘丁下丗() { }

	private float 丝丁丈丑丞丅东专万() { }

}
