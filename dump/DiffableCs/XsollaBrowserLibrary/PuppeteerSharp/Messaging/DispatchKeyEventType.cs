namespace PuppeteerSharp.Messaging;

[JsonConverter(typeof(StringEnumConverter))]
internal enum DispatchKeyEventType
{
	KeyDown = 0,
	RawKeyDown = 1,
	KeyUp = 2,
}
