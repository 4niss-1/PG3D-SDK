namespace PGCompany.GameModeEvents;

internal class GMERewardConditionProgress : ISerializationCallbackReceiver
{
	[SerializeField]
	private int _points; //Field offset: 0x10
	[SerializeField]
	private int _points1; //Field offset: 0x14
	[SerializeField]
	private int _сompleteResult; //Field offset: 0x18
	[SerializeField]
	private int _completeUtcTime; //Field offset: 0x1C
	[SerializeField]
	private int _maxResetCount; //Field offset: 0x20
	private 丝且世丝丐业丏丂丟 _pointsContainer; //Field offset: 0x24
	private 丝且世丝丐业丏丂丟 _points1Container; //Field offset: 0x2C
	private 丝且世丝丐业丏丂丟 _completeResultContainer; //Field offset: 0x34
	private 丝且世丝丐业丏丂丟 _completeUtcTimeContainer; //Field offset: 0x3C
	private 丝且世丝丐业丏丂丟 _maxResetCountContainer; //Field offset: 0x44

	internal int CompleteResult
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public int CompleteUtcTime
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public int MaxResetCount
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public int Points
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public int Points1
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public GMERewardConditionProgress() { }

	internal int get_CompleteResult() { }

	public int get_CompleteUtcTime() { }

	public int get_MaxResetCount() { }

	public int get_Points() { }

	public int get_Points1() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	internal void set_CompleteResult(int 丁丗世下七丒丑丏丒) { }

	public void set_CompleteUtcTime(int 丁丗世下七丒丑丏丒) { }

	public void set_MaxResetCount(int 丁丗世下七丒丑丏丒) { }

	public void set_Points(int 丁丗世下七丒丑丏丒) { }

	public void set_Points1(int 丁丗世下七丒丑丏丒) { }

	internal bool 丂世业东七一业丟业(GMERewardConditionProgress 丝业丙丁丗丄丕丄丏) { }

	internal void 丕丘七不丏业丘丕世(GMERewardConditionProgress 丝业丙丁丗丄丕丄丏) { }

}
