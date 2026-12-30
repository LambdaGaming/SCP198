using InventorySystem.Items;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp914Events;
using LabApi.Events.CustomHandlers;
using static SCP198.SCP198;

namespace SCP198;

public class EventHandlers : CustomEventsHandler
{
	private static ushort SCPID = 0;

	public bool IsBlacklisted( ItemType item )
	{
		List<ItemType> CustomBlacklist = [];
		foreach ( string i in Instance.Config.BlacklistedItems )
			CustomBlacklist.Add( ( ItemType ) Enum.Parse( typeof( ItemType ), i, true ) );

		// Blacklist ammo and armor since they aren't part of the normal inventory
		if ( RealNames.Blacklist.Contains( item ) )
			return true;

		if ( !CustomBlacklist.IsEmpty() )
		{
			foreach ( ItemType blacklisted in CustomBlacklist )
				if ( blacklisted == item ) return true;
		}
		return false;
	}

	public override void OnPlayerPickedUpItem( PlayerPickedUpItemEventArgs ev )
	{
		// Prevents errors caused by picking up invalid items, and prevents starting items from being infected
		if ( ev.Player == null || ev.Item == null )
			return;

		if ( SCPID > 0 )
		{
			if ( ev.Item.Serial == SCPID && !Instance.Config.SuppressNotifications )
				ev.Player.SendBroadcast( string.Format( Instance.Config.BroadcastPickup, RealNames.Get( ev.Item.Type ) ), 6 );
		}
		else
		{
			float infectChance = UnityEngine.Random.Range( 0f, 100f );
			if ( !IsBlacklisted( ev.Item.Type ) && infectChance <= Instance.Config.PossessionChance )
			{
				SCPID = ev.Item.Serial;
				if ( !Instance.Config.SuppressNotifications )
					ev.Player.SendBroadcast( string.Format( Instance.Config.BroadcastPickup, RealNames.Get( ev.Item.Type ) ), 6 );
			}
		}
	}

	public override void OnPlayerUsingItem( PlayerUsingItemEventArgs ev )
	{
		if ( ev.UsableItem.Serial == SCPID )
		{
			ev.IsAllowed = false;
			if ( !Instance.Config.SuppressNotifications )
				ev.Player.SendBroadcast( Instance.Config.BroadcastItemUse, 6, shouldClearPrevious: true );
		}
	}

	public override void OnScp914ProcessedInventoryItem( Scp914ProcessedInventoryItemEventArgs ev )
	{
		if ( ev.Item.Serial == SCPID )
		{
			int randChance = UnityEngine.Random.Range( 0, 101 );
			if ( randChance <= Instance.Config.UpgradeDeathChance )
			{
				ev.Player.Kill( Instance.Config.DeathMessage );
			}
			else
			{
				ev.Player.SendBroadcast( Instance.Config.BroadcastUpgrade, 6 );
				SCPID = 0;
			}
		}
	}

	public override void OnPlayerDroppingItem( PlayerDroppingItemEventArgs ev )
	{
		if ( ev.Item.Serial == SCPID )
		{
			ev.IsAllowed = false;
			if ( !Instance.Config.SuppressNotifications )
				ev.Player.SendBroadcast( string.Format( Instance.Config.BroadcastDrop, RealNames.Get( ev.Item.Type ) ), 6, shouldClearPrevious: true );
		}
	}

	public override void OnPlayerThrowingProjectile( PlayerThrowingProjectileEventArgs ev )
	{
		if ( ev.ThrowableItem.Serial == SCPID )
		{
			ev.IsAllowed = false;
			if ( !Instance.Config.SuppressNotifications )
				ev.Player.SendBroadcast( Instance.Config.BroadcastItemUse, 6, shouldClearPrevious: true );
		}
	}

	public override void OnServerRoundStarted()
	{
		SCPID = 0;
	}
}
