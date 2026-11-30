using CSE3902Project.Game.Entity;
using CSE3902Project.Game.Tiles;
using Microsoft.Xna.Framework;

namespace CSE3902Project.Game.Collision;

/// pushes the player back out of a tile after they run into it
public class PlayerTileCollisionHandler
{
    public void HandleCollision(Player player, ITile tile, CollisionSide side)
    {
        //the overlap is how far we have to push the player back out
        Rectangle overlap = Rectangle.Intersect(player.StageHitbox, tile.Bounds);

        if (side == CollisionSide.Right)
        {
            player.Position -= new Vector2(overlap.Width, 0);
            player.Movement.Velocity = new Vector2(0, player.Movement.Velocity.Y);
        }
        else if (side == CollisionSide.Left)
        {
            player.Position += new Vector2(overlap.Width, 0);
            player.Movement.Velocity = new Vector2(0, player.Movement.Velocity.Y);
        }
        else if (side == CollisionSide.Bottom)
        {
            //landed on the tile
            player.Position -= new Vector2(0, overlap.Height);
            player.Movement.Velocity = new Vector2(player.Movement.Velocity.X, 0);
            player.Movement.IsOnGround = true;
            player.SwitchToInactiveState();
        }
        else if (side == CollisionSide.Top)
        {
            //bumped head. if going up this also hits the tile (breaks bricks, pops items out)
            if (player.Movement.Velocity.Y < 0)
            {
                tile.HitFromBelow();
            }

            player.Position += new Vector2(0, overlap.Height);
            player.Movement.Velocity = new Vector2(player.Movement.Velocity.X, 0);
        }
    }
}
