namespace UnityEngine.SocialPlatforms.Impl;

[Obsolete("Achievement is deprecated and will be removed in a future release.", False)]
public class Achievement : IAchievement
{
	private bool m_Completed; //Field offset: 0x10
	private bool m_Hidden; //Field offset: 0x11
	private DateTime m_LastReportedDate; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <id>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private double <percentCompleted>k__BackingField; //Field offset: 0x28

	public bool completed
	{
		 get { } //Length: 7
	}

	public bool hidden
	{
		 get { } //Length: 7
	}

	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DateTime lastReportedDate
	{
		 get { } //Length: 7
	}

	public double percentCompleted
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public Achievement(string id, double percentCompleted, bool completed, bool hidden, DateTime lastReportedDate) { }

	public bool get_completed() { }

	public bool get_hidden() { }

	[CompilerGenerated]
	public string get_id() { }

	public DateTime get_lastReportedDate() { }

	[CompilerGenerated]
	public double get_percentCompleted() { }

	[CompilerGenerated]
	public void set_id(string value) { }

	[CompilerGenerated]
	public void set_percentCompleted(double value) { }

	public void SetCompleted(bool value) { }

	public void SetHidden(bool value) { }

	public void SetLastReportedDate(DateTime date) { }

	public override string ToString() { }

}
