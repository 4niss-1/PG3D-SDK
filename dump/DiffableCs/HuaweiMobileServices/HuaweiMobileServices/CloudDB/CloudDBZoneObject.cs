namespace HuaweiMobileServices.CloudDB;

public class CloudDBZoneObject : JavaObjectWrapper, ICloudDBZoneObject
{

	public string ObjectTypeName
	{
		 get { } //Length: 103
	}

	public string PackageName
	{
		 get { } //Length: 103
	}

	public CloudDBZoneObject(AndroidJavaObject javaObject) { }

	public CloudDBZoneObject() { }

	public string get_ObjectTypeName() { }

	public string get_PackageName() { }

	public AndroidJavaObject GetObj() { }

	public void SetObj(AndroidJavaObject arg0) { }

}
