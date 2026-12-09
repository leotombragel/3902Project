using System;
using System.Linq;
using CSE3902Project.Game.Audio;
using CSE3902Project.Game.Entity;
using CSE3902Project.Game.Tiles;
using CSE3902Project.Game.Entity.State.Player_States;

namespace CSE3902Project.Game.Command;

public sealed class EnterPipeCommand : ICommand
{
    private readonly Player _player;
    private readonly Stage _stage;
    private readonly PipeDirection _inputDirection;
    private readonly Action<bool> _setBlackBackground;

    public SoundEffectFactory Sound = SoundEffectFactory.Instance;

    public MusicFactory Music = MusicFactory.Instance;

    public EnterPipeCommand(Player player, Stage stage, PipeDirection inputDirection, Action<bool> setBlackBackground)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(setBlackBackground);

        _player = player;
        _stage = stage;
        _inputDirection = inputDirection;
        _setBlackBackground = setBlackBackground;
    }

    public void Execute()
    {
        if (!_player.Movement.IsOnGround || _player.IsDead || !_player.AcceptsStateChanges) return;

        var playerHitbox = _player.StageHitbox;
        var entrance = _stage.PipeEntrances
            .FirstOrDefault(pipe =>
                pipe.Signature.EntranceDirection == _inputDirection &&
                playerHitbox.Intersects(pipe.InteractionBounds));
        if (entrance is null) return;

        Sound.PlayPipeTravelSfx();
        var pipeIndex = _stage.PipeEntrances.IndexOf(entrance);
        var exitPosition = _stage.GetPipeExitPosition(entrance);
        var exitBounds = _stage.PipeExitBounds[pipeIndex];

        _player.ChangeState(new PlayerEnteringPipeState(_player, entrance.Bounds, _inputDirection, () =>
        {
            if (pipeIndex == 0)
            {
                _setBlackBackground(true);
                Music.PlayUndergroundMusic();
            }
            else if (pipeIndex == 1)
            {
                _setBlackBackground(false);
                Music.PlayOverworldMusic();
            }
            _player.Movement.TeleportTo(exitPosition);

            if (entrance.Signature.HasExitAnimation)
            {
                _player.ChangeState(new PlayerExitingPipeState(
                    _player, exitBounds, entrance.Signature.ExitDirection));
            }
        }));
    }
}
