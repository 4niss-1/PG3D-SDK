namespace HuaweiMobileServices.CloudDB;

public class CloudDBZone : JavaObjectWrapper
{

	public CloudDBZone(AndroidJavaObject javaObject) { }

	public CloudDBZone(CloudDBZoneConfig paramCloudDBZoneConfig) { }

	public ITask<double> ExecuteAverageQuery(CloudDBZoneQuery cloudDBZoneQuery, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<long> ExecuteCountQuery(CloudDBZoneQuery cloudDBZoneQuery, string fieldName, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<int> ExecuteDelete(ICloudDBZoneObject cloudDBZoneObject) { }

	public ITask<int> ExecuteDelete(IList<AndroidJavaObject> objectList) { }

	public ITask<int> ExecuteMaximumQuery(CloudDBZoneQuery cloudDBZoneQuery, string fieldName, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<int> ExecuteMinimalQuery(CloudDBZoneQuery cloudDBZoneQuery, string fieldName, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<CloudDBZoneSnapshot<T>> ExecuteQuery(CloudDBZoneQuery cloudDBZoneQuery, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<CloudDBZoneSnapshot<T>> ExecuteQueryUnsynced(CloudDBZoneQuery cloudDBZoneQuery) { }

	public ITask<int> ExecuteSumQuery(CloudDBZoneQuery cloudDBZoneQuery, string fieldName, CloudDBZoneQueryPolicy queryPolicy) { }

	public ITask<int> ExecuteUpsert(IList<AndroidJavaObject> objectList) { }

	public ITask<int> ExecuteUpsert(ICloudDBZoneObject cloudDBZoneObject) { }

	public CloudDBZoneConfig GetCloudDBZoneConfig() { }

	public ListenerHandler SubscribeSnapshot(CloudDBZoneQuery cloudDBZoneQuery, CloudDBZoneQueryPolicy cloudDBZoneQueryPolicy, Action<CloudDBZoneSnapshot<T>> mCloudDBZoneSnapshot, Action<AGConnectCloudDBException> mAGConnectCloudDBException) { }

}
