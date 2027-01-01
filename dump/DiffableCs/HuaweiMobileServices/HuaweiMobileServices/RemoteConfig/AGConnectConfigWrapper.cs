namespace HuaweiMobileServices.RemoteConfig;

internal class AGConnectConfigWrapper : JavaObjectWrapper, IAGConnectConfig
{

	public bool DeveloperMode
	{
		 set { } //Length: 279
	}

	public AGConnectConfigWrapper(AndroidJavaObject javaObject) { }

	public void Apply(ConfigValues values) { }

	public void ApplyDefault(Dictionary<string, object> map) { }

	public void ApplyDefault(string xmlPath) { }

	public void ClearAll() { }

	public ITask<ConfigValues> Fetch() { }

	public ITask<ConfigValues> Fetch(long intervalSeconds) { }

	public Dictionary<string, object> GetMergedAll() { }

	public string GetSource(string key) { }

	public bool GetValueAsBoolean(string paramString) { }

	public byte[] GetValueAsByteArray(string paramString) { }

	public double GetValueAsDouble(string paramString) { }

	public long GetValueAsLong(string paramString) { }

	public string GetValueAsString(string paramString) { }

	public ConfigValues LoadLastFetched() { }

	public void set_DeveloperMode(bool value) { }

}
