namespace AppsFlyerSDK;

public class AFSDKValidateAndLogResult
{
	[CompilerGenerated]
	private AFSDKValidateAndLogStatus <status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Dictionary<string, object> <result>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<string, object> <errorData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <error>k__BackingField; //Field offset: 0x28

	public string error
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Dictionary<string, object> errorData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Dictionary<string, object> result
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AFSDKValidateAndLogStatus status
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private AFSDKValidateAndLogResult(AFSDKValidateAndLogStatus status, Dictionary<string, object> result, Dictionary<string, object> errorData, string error) { }

	[CompilerGenerated]
	public string get_error() { }

	[CompilerGenerated]
	public Dictionary<string, object> get_errorData() { }

	[CompilerGenerated]
	public Dictionary<string, object> get_result() { }

	[CompilerGenerated]
	public AFSDKValidateAndLogStatus get_status() { }

	public static AFSDKValidateAndLogResult Init(AFSDKValidateAndLogStatus status, Dictionary<string, object> result, Dictionary<string, object> errorData, string error) { }

	[CompilerGenerated]
	private void set_error(string value) { }

	[CompilerGenerated]
	private void set_errorData(Dictionary<string, object> value) { }

	[CompilerGenerated]
	private void set_result(Dictionary<string, object> value) { }

	[CompilerGenerated]
	private void set_status(AFSDKValidateAndLogStatus value) { }

}
