namespace PGCompany;

public class EggIncubatorProgress
{
	[SerializeField]
	public string DataId; //Field offset: 0x10
	[SerializeField]
	public int Id; //Field offset: 0x18
	[SerializeField]
	public long IncubationStart; //Field offset: 0x20
	public int IncubationTime; //Field offset: 0x28
	[SerializeField]
	public bool IsReady; //Field offset: 0x2C
	[Obsolete]
	[SerializeField]
	public int Rating; //Field offset: 0x30
	[Obsolete]
	[SerializeField]
	public int Wins; //Field offset: 0x34

	public int DataServerId
	{
		 get { } //Length: 94
	}

	public EggIncubatorProgress() { }

	public EggIncubatorProgress(string 丏东丙丛上丕丞丘不, int 丞丛专丏丐丈丏丌七) { }

	public int get_DataServerId() { }

	public virtual string ToString() { }

	internal static EggIncubatorProgress 丈万一丏专丞丞丞丛(Dictionary<String, Object> 业丑丞世丝丟丞丂丕) { }

	internal static Dictionary<String, Object> 世业丑下七不一东丝(EggIncubatorProgress 丙丗世丙与专丅丟丑) { }

}
