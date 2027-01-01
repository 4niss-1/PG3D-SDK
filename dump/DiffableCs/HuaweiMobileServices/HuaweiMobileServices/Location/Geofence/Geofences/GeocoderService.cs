namespace HuaweiMobileServices.Location.Geofence.Geofences;

public class GeocoderService : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static GeocoderService() { }

	public GeocoderService(AndroidJavaObject javaObject) { }

	public GeocoderService() { }

	public GeocoderService(Locale locale) { }

	public ITask<IList<HWLocation>> GetFromLocation(GetFromLocationRequest getFromLocationRequest) { }

	public ITask<IList<HWLocation>> GetFromLocationName(GetFromLocationNameRequest getFromLocationNameRequest) { }

}
