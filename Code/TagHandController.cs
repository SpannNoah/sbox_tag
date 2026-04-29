using Sandbox;
using Sandbox.Citizen;

public sealed class TagHandController : Component
{
	[Property] public CitizenAnimationHelper AnimHelper { get; set; }

	protected override void OnUpdate()
	{
		if ( Input.Down( "Attack1" ) )
		{
			AnimHelper.IkLeftHand.WorldPosition += GetComponent<PlayerController>().EyeTransform.Forward * 10;
		}
		if ( Input.Down( "Attack2" ) )
		{
			AnimHelper.IkRightHand.WorldPosition += GetComponent<PlayerController>().EyeTransform.Forward * 10;

		}
	}
}
