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
	private 丅丂丈丄丆丟专丟万 _pointsContainer; //Field offset: 0x24
	private 丅丂丈丄丆丟专丟万 _points1Container; //Field offset: 0x2C
	private 丅丂丈丄丆丟专丟万 _completeResultContainer; //Field offset: 0x34
	private 丅丂丈丄丆丟专丟万 _completeUtcTimeContainer; //Field offset: 0x3C
	private 丅丂丈丄丆丟专丟万 _maxResetCountContainer; //Field offset: 0x44

	internal int CompleteResult
	{
		internal get { } //Length: 11
		internal set { } //Length: 69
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

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	internal void set_CompleteResult(int 丒丂丐丘丂三丅丐丕) { }

	public void set_CompleteUtcTime(int 丒丂丐丘丂三丅丐丕) { }

	public void set_MaxResetCount(int 丒丂丐丘丂三丅丐丕) { }

	public void set_Points(int 丒丂丐丘丂三丅丐丕) { }

	public void set_Points1(int 丒丂丐丘丂三丅丐丕) { }

	internal bool 丕丕丌丄丕专丄不丞(GMERewardConditionProgress 丟丁丆丗丆丂丆与丐) { }

	internal void 东丅丅万丅世丞丛丗(GMERewardConditionProgress 丟丁丆丗丆丂丆与丐) { }

}
