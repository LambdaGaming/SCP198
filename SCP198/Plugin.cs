using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace SCP198;

public class SCP198 : Plugin<Config>
{
	public override string Name => "SCP-198";
	public override string Description => "Adds a chance of possessing a picked up item with SCP-198";
	public override string Author { get; } = "OPGman";
    public override Version Version => new( 3, 0, 0 );
    public override Version RequiredApiVersion { get; } = new Version( LabApiProperties.CompiledVersion );

	public static SCP198 Instance = null!;
	public EventHandlers Events { get; } = new();

	public override void Enable()
	{
		Instance = this;
		CustomHandlersManager.RegisterEventsHandler( Events );
	}

	public override void Disable()
	{
		Instance = null!;
		CustomHandlersManager.UnregisterEventsHandler( Events );
	}
}
