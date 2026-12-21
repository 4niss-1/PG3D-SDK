//Type is in global namespace

public class CurveAnimationEntry
{
	internal enum 丒且丙丄丛丙丏丟三 : int
	{
		Rotation = 0,
		Position = 1,
	}

	internal enum 且专一不丁丙丌且丙 : int
	{
		X = 0,
		Y = 1,
		Z = 2,
	}

	public 丒且丙丄丛丙丏丟三 entryType; //Field offset: 0x10
	public 且专一不丁丙丌且丙 entryAxis; //Field offset: 0x14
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
