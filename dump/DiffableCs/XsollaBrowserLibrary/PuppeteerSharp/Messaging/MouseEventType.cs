namespace PuppeteerSharp.Messaging;

[JsonConverter(typeof(StringEnumConverter))]
internal enum MouseEventType
{
	MouseMoved = 0,
	MousePressed = 1,
	MouseReleased = 2,
	MouseWheel = 3,
}
