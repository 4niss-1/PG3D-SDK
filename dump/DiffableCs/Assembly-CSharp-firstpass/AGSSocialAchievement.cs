//Type is in global namespace

public class AGSSocialAchievement : IAchievement, IAchievementDescription
{
	public readonly AGSAchievement achievement; //Field offset: 0x10
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private double <percentCompleted>k__BackingField; //Field offset: 0x20

	public string achievedDescription
	{
		 get { } //Length: 27
	}

	public bool completed
	{
		 get { } //Length: 27
	}

	public bool hidden
	{
		 get { } //Length: 27
	}

	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Texture2D image
	{
		 get { } //Length: 86
	}

	public DateTime lastReportedDate
	{
		 get { } //Length: 27
	}

	public double percentCompleted
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public int points
	{
		 get { } //Length: 26
	}

	public string title
	{
		 get { } //Length: 27
	}

	public string unachievedDescription
	{
		 get { } //Length: 27
	}

	public AGSSocialAchievement(AGSAchievement achievement) { }

	public AGSSocialAchievement() { }

	public string get_achievedDescription() { }

	public bool get_completed() { }

	public bool get_hidden() { }

	[CompilerGenerated]
	public string get_id() { }

	public Texture2D get_image() { }

	public DateTime get_lastReportedDate() { }

	[CompilerGenerated]
	public double get_percentCompleted() { }

	public int get_points() { }

	public string get_title() { }

	public string get_unachievedDescription() { }

	public void ReportProgress(Action<bool> callback) { }

	[CompilerGenerated]
	public void set_id(string value) { }

	[CompilerGenerated]
	public void set_percentCompleted(double value) { }

}
