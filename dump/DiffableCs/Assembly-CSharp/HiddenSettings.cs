//Type is in global namespace

public sealed class HiddenSettings : ScriptableObject
{
	public string appsFlyerAppKey; //Field offset: 0x18
	public string appsFlyerDevAppKey; //Field offset: 0x20
	[SerializeField]
	private string cloudSynchronizerKey; //Field offset: 0x28
	public string devtodevSecretAmazon; //Field offset: 0x30
	public string devtodevSecretGoogle; //Field offset: 0x38
	public string devtodevSecretIos; //Field offset: 0x40
	public string devtodevSecretWsa; //Field offset: 0x48
	public string flurryAmazonApiKey; //Field offset: 0x50
	public string flurryAmazonDevApiKey; //Field offset: 0x58
	public string flurryAndroidApiKey; //Field offset: 0x60
	public string flurryAndroidDevApiKey; //Field offset: 0x68
	public string flurryIosApiKey; //Field offset: 0x70
	public string flurryIosDevApiKey; //Field offset: 0x78
	[SerializeField]
	internal string flurryHuaweiApiKey; //Field offset: 0x80
	[SerializeField]
	internal string flurrySamsungApiKey; //Field offset: 0x88
	[SerializeField]
	private string persistentCacheManagerKey; //Field offset: 0x90
	public string PhotonAppIdEncoded; //Field offset: 0x98
	public string PhotonAppIdPad; //Field offset: 0xA0
	public string PhotonAppIdSignatureEncoded; //Field offset: 0xA8
	public string PhotonAppIdSignaturePad; //Field offset: 0xB0
	public string PhotonAppIdSignatureZeroEncoded; //Field offset: 0xB8
	public string PhotonAppIdZeroEncoded; //Field offset: 0xC0
	public string PhotonAppIdBundlePad; //Field offset: 0xC8
	public string PhotonAppIdBundleZeroEncoded; //Field offset: 0xD0
	[SerializeField]
	private string playerPrefsKey; //Field offset: 0xD8

	public string CloudSynchronizerKey
	{
		 get { } //Length: 5
	}

	public string PersistentCacheManagerKey
	{
		 get { } //Length: 8
	}

	public string PlayerPrefsKey
	{
		 get { } //Length: 8
	}

	public HiddenSettings() { }

	public string get_CloudSynchronizerKey() { }

	public string get_PersistentCacheManagerKey() { }

	public string get_PlayerPrefsKey() { }

}
