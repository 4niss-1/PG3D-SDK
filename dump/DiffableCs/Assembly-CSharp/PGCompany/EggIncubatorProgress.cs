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

	public EggIncubatorProgress(string 丛与丝丙丗丙丆七万, int 丛丕专三下丐丅丘丘) { }

	public int get_DataServerId() { }

	public override string ToString() { }

	internal static Dictionary<string, object> 丂丕丙东丙一丅且三(EggIncubatorProgress 丝且丁丞不丁丁丝丘) { }

	internal static EggIncubatorProgress 丄三丅丗且万丌业丘(Dictionary<string, object> 七上业丄丙七三丏下) { }

}
