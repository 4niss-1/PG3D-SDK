namespace Xsolla.Core;

internal class OrderTrackerByCentrifugo : OrderTracker
{

	public OrderTrackerByCentrifugo(OrderTrackingData trackingData) { }

	[CompilerGenerated]
	private void <OnOrderStatusUpdate>b__3_0() { }

	private void OnClose() { }

	private void OnError() { }

	private void OnOrderStatusUpdate(OrderStatusData data) { }

	private void ReplaceSelfByShortPolling() { }

	public override void Start() { }

	public override void Stop() { }

}
