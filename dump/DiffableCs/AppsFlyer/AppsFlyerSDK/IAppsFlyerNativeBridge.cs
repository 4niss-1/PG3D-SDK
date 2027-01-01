namespace AppsFlyerSDK;

public interface IAppsFlyerNativeBridge
{

	public bool isInit
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void addPushNotificationDeepLinkPath(string[] paths) { }

	public void anonymizeUser(bool shouldAnonymizeUser) { }

	public void attributeAndOpenStore(string appID, string campaign, Dictionary<string, string> userParams, MonoBehaviour gameObject) { }

	public void enableTCFDataCollection(bool shouldCollectTcfData) { }

	public void generateUserInviteLink(Dictionary<string, string> parameters, MonoBehaviour gameObject) { }

	public bool get_isInit() { }

	public string getAppsFlyerId() { }

	public void getConversionData(string objectName) { }

	public string getSdkVersion() { }

	public bool isSDKStopped() { }

	public void logAdRevenue(AFAdRevenueData adRevenueData, Dictionary<string, string> additionalParameters) { }

	public void recordCrossPromoteImpression(string appID, string campaign, Dictionary<string, string> parameters) { }

	public void recordLocation(double latitude, double longitude) { }

	public void sendEvent(string eventName, Dictionary<string, string> eventValues, bool onInAppResponse, string CallBackObjectName) { }

	public void set_isInit(bool value) { }

	public void setAdditionalData(Dictionary<string, string> customData) { }

	public void setAppInviteOneLinkID(string oneLinkId) { }

	public void setConsentData(AppsFlyerConsent appsFlyerConsent) { }

	public void setCurrencyCode(string currencyCode) { }

	public void setCustomerUserId(string id) { }

	public void setDeepLinkTimeout(long deepLinkTimeout) { }

	public void setHost(string hostPrefixName, string hostName) { }

	public void setIsDebug(bool shouldEnable) { }

	public void setMinTimeBetweenSessions(int seconds) { }

	public void setOneLinkCustomDomain(string[] domains) { }

	public void setPartnerData(string partnerId, Dictionary<string, string> partnerInfo) { }

	public void setPhoneNumber(string phoneNumber) { }

	public void setResolveDeepLinkURLs(string[] urls) { }

	public void setSharingFilter(string[] partners) { }

	public void setSharingFilterForAllPartners() { }

	public void setUserEmails(EmailCryptType cryptType, string[] userEmails) { }

	public void startSDK(bool onRequestResponse, string CallBackObjectName) { }

	public void stopSDK(bool isSDKStopped) { }

	public void subscribeForDeepLink(string objectName) { }

}
