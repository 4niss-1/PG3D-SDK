namespace PuppeteerSharp.States;

internal class DisposedState : State
{

	public DisposedState(StateManager stateManager) { }

	public override void Dispose(LauncherBase p) { }

	public override Task EnterFromAsync(LauncherBase p, State fromState, TimeSpan timeSpan) { }

	public override Task ExitAsync(LauncherBase p, TimeSpan timeout) { }

	public override Task KillAsync(LauncherBase p) { }

	public override Task StartAsync(LauncherBase p) { }

}
