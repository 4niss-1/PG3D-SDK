namespace HuaweiMobileServices.RemoteConfig;

public class ConfigValues : JavaObjectWrapper
{

	public ConfigValues(AndroidJavaObject javaObject) { }

	public virtual bool containKey(string paramString) { }

	public virtual bool getValueAsBoolean(string paramString) { }

	public virtual byte[] getValueAsByteArray(string paramString) { }

	public virtual double getValueAsDouble(string paramString) { }

	public virtual long getValueAsLong(string paramString) { }

	public virtual string getValueAsString(string paramString) { }

}
