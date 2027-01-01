//Type is in global namespace

public class CurveAnimationEntry
{
	public enum 丁丞丙上丅丆丅丐业
	{
		Rotation = 0,
		Position = 1,
	}

	public enum 三与丅丞一东万丌三
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public 丁丞丙上丅丆丅丐业 entryType; //Field offset: 0x10
	public 三与丅丞一东万丌三 entryAxis; //Field offset: 0x14
	public float curveDelay; //Field offset: 0x18
	public AnimationCurve curve; //Field offset: 0x20
	private float _curveTime; //Field offset: 0x28

	public float curveTime
	{
		 get { } //Length: 136
	}

	public CurveAnimationEntry() { }

	public float get_curveTime() { }

}
