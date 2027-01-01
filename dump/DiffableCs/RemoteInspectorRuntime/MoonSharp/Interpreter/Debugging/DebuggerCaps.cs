namespace MoonSharp.Interpreter.Debugging;

[Flags]
internal enum DebuggerCaps
{
	CanDebugSourceCode = 1,
	CanDebugByteCode = 2,
	HasLineBasedBreakpoints = 4,
}
