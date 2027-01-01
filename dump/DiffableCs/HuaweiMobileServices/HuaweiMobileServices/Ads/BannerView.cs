namespace HuaweiMobileServices.Ads;

public class BannerView : JavaObjectWrapper
{

	public virtual string AdId
	{
		 get { } //Length: 87
	}

	public virtual IAdListener AdListener
	{
		 set { } //Length: 247
	}

	public virtual BannerAdSize BannerAdSize
	{
		 get { } //Length: 103
		 set { } //Length: 196
	}

	public virtual long BannerRefresh
	{
		 set { } //Length: 222
	}

	public virtual bool Loading
	{
		 get { } //Length: 103
	}

	public BannerView(AndroidJavaObject javaObject) { }

	public virtual void Destroy() { }

	public virtual string get_AdId() { }

	public virtual BannerAdSize get_BannerAdSize() { }

	public virtual bool get_Loading() { }

	public virtual void LoadAd(AdParam paramAdParam) { }

	public virtual void Pause() { }

	public virtual void Resume() { }

	public virtual void set_AdListener(IAdListener value) { }

	public virtual void set_BannerAdSize(BannerAdSize value) { }

	public virtual void set_BannerRefresh(long value) { }

}
