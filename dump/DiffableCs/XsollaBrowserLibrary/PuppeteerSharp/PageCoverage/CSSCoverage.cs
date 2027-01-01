namespace PuppeteerSharp.PageCoverage;

internal class CSSCoverage
{
	private readonly CDPSession _client; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Url", "Source"})]
	private readonly ConcurrentDictionary<string, ValueTuple<string, string>> _stylesheets; //Field offset: 0x18
	private readonly DeferredTaskQueue _callbackQueue; //Field offset: 0x20
	private readonly ILogger _logger; //Field offset: 0x28
	private bool _enabled; //Field offset: 0x30
	private bool _resetOnNavigation; //Field offset: 0x31

	public CSSCoverage(CDPSession client) { }

}
