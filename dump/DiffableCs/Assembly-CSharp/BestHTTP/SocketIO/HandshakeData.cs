namespace BestHTTP.SocketIO;

public sealed class HandshakeData
{
	[CompilerGenerated]
	private string <Sid>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<string> <Upgrades>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TimeSpan <PingInterval>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private TimeSpan <PingTimeout>k__BackingField; //Field offset: 0x28

	public TimeSpan PingInterval
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public TimeSpan PingTimeout
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public string Sid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public List<string> Upgrades
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HandshakeData() { }

	private static object Get(Dictionary<string, object> from, string key) { }

	[CompilerGenerated]
	public TimeSpan get_PingInterval() { }

	[CompilerGenerated]
	public TimeSpan get_PingTimeout() { }

	[CompilerGenerated]
	public string get_Sid() { }

	[CompilerGenerated]
	public List<string> get_Upgrades() { }

	private static int GetInt(Dictionary<string, object> from, string key) { }

	private static string GetString(Dictionary<string, object> from, string key) { }

	private static List<string> GetStringList(Dictionary<string, object> from, string key) { }

	public bool Parse(string str) { }

	[CompilerGenerated]
	private void set_PingInterval(TimeSpan value) { }

	[CompilerGenerated]
	private void set_PingTimeout(TimeSpan value) { }

	[CompilerGenerated]
	private void set_Sid(string value) { }

	[CompilerGenerated]
	private void set_Upgrades(List<string> value) { }

	public override string ToString() { }

}
