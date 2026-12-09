using System;
using System.Collections.Generic;
using System.Linq;
using CSE3902Project.Game.Command;
using CSE3902Project.Game.Debug;
using CSE3902Project.Game.Input;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RectangleRuntime = Gum.GueDeriving.RectangleRuntime;

namespace CSE3902Project.Game.State;

public class DebugMenuState : IGameState
{
    private readonly GameplayState _gameplayState;
    private readonly KeyboardController _keyboardController = new();
    private readonly List<Action> _refreshCallbacks = [];
    private readonly StateManager _stateManager;

    private RectangleRuntime _backdrop;
    private DebugActions _debugActions;
    private bool _isRefreshing;
    private StackPanel _rootPanel;
    private readonly int _viewportHeight;

    public DebugMenuState(
        DebugActions debugActions,
        StateManager stateManager,
        GameplayState gameplayState,
        GraphicsDevice graphicsDevice)
    {
        _debugActions = debugActions;
        _stateManager = stateManager;
        _gameplayState = gameplayState;
        _viewportHeight = graphicsDevice.Viewport.Height;

        var closeCommand = new MenuActionCommand(CloseMenu);
        _keyboardController.RegisterPressCommand(Keys.Escape, closeCommand);
        _keyboardController.RegisterPressCommand(Keys.OemTilde, closeCommand);
    }

    public void Enter()
    {
        _keyboardController.SyncState();
        _debugActions = new DebugActions(_stateManager, _gameplayState);
        _refreshCallbacks.Clear();
        SetupUi(_viewportHeight);
        RefreshAll();
        _backdrop.AddToRoot();
        _rootPanel.AddToRoot();
    }

    public void Exit()
    {
        _rootPanel.RemoveFromRoot();
        _backdrop.RemoveFromRoot();
    }

    public void Update(GameTime gameTime)
    {
        _keyboardController.Update();
    }

    public void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
    }

    private void CloseMenu()
    {
        _gameplayState.SyncControllers();
        _stateManager.Pop();
    }

    private void RefreshAll()
    {
        _isRefreshing = true;
        try
        {
            foreach (var refresh in _refreshCallbacks)
                refresh();
        }
        finally
        {
            _isRefreshing = false;
        }
    }

    private void SetupUi(int viewportHeight)
    {
        const int panelWidth = 380;
        const int innerWidth = 356;

        _backdrop = new RectangleRuntime
        {
            IsFilled = true,
            FillColor = Color.Black * 0.78f,
            Width = panelWidth,
            HeightUnits = DimensionUnitType.PercentageOfParent,
            Height = 100f
        };
        _backdrop.Anchor(Anchor.TopLeft);

        _rootPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = 8f,
            X = 12,
            Y = 12,
            Width = innerWidth
        };
        _rootPanel.Anchor(Anchor.TopLeft);

        var headerRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12f,
            Width = innerWidth
        };

        var title = new Label
        {
            Text = "Debug Menu",
            Width = 120
        };

        var closeButton = new Button
        {
            Text = "Close",
            Width = 96,
            Height = 30
        };
        closeButton.Click += (_, _) => CloseMenu();

        headerRow.AddChild(title);
        headerRow.AddChild(closeButton);
        _rootPanel.AddChild(headerRow);

        var contentStack = new StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = 6f,
            Width = innerWidth - 24
        };

        foreach (var group in _debugActions.Options.GroupBy(o => o.Category))
        {
            contentStack.AddChild(new Label { Text = group.Key });
            foreach (var option in group)
                AddOptionControl(contentStack, option, innerWidth - 24);
        }

        var scrollViewer = new ScrollViewer
        {
            Width = innerWidth,
            Height = Math.Max(200, viewportHeight - 70)
        };
        scrollViewer.AddChild(contentStack);

        _rootPanel.AddChild(scrollViewer);
    }

    private void AddOptionControl(StackPanel parent, DebugOption option, int rowWidth)
    {
        switch (option)
        {
            case DebugActionOption action:
            {
                var button = new Button
                {
                    Text = action.Label,
                    Width = rowWidth,
                    Height = 32
                };
                button.Click += (_, _) =>
                {
                    action.Execute();
                    RefreshAll();
                    if (action.CloseMenuAfter) CloseMenu();
                };
                parent.AddChild(button);
                break;
            }
            case DebugToggleOption toggle:
            {
                var checkBox = new CheckBox
                {
                    Text = toggle.Label,
                    Width = rowWidth
                };
                _refreshCallbacks.Add(() => checkBox.IsChecked = toggle.Get());
                checkBox.Checked += (_, _) =>
                {
                    if (_isRefreshing) return;
                    toggle.Set(true);
                    RefreshAll();
                };
                checkBox.Unchecked += (_, _) =>
                {
                    if (_isRefreshing) return;
                    toggle.Set(false);
                    RefreshAll();
                };
                parent.AddChild(checkBox);
                break;
            }
            case DebugStepperOption stepper:
            {
                var row = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 6f,
                    Width = rowWidth
                };

                var nameLabel = new Label
                {
                    Text = stepper.Label,
                    Width = 50
                };
                var decButton = new Button
                {
                    Text = "-",
                    Width = 30,
                    Height = 28
                };
                var valueLabel = new Label
                {
                    WidthUnits = DimensionUnitType.Absolute,
                    Width = 80
                };
                var incButton = new Button
                {
                    Text = "+",
                    Width = 30,
                    Height = 28
                };

                decButton.Click += (_, _) =>
                {
                    stepper.Decrement();
                    RefreshAll();
                };
                incButton.Click += (_, _) =>
                {
                    stepper.Increment();
                    RefreshAll();
                };

                _refreshCallbacks.Add(() => valueLabel.Text = stepper.GetDisplayValue());

                row.AddChild(nameLabel);
                row.AddChild(decButton);
                row.AddChild(valueLabel);
                row.AddChild(incButton);
                parent.AddChild(row);
                break;
            }
            case DebugReadoutOption readout:
            {
                var label = new Label { Width = rowWidth };
                _refreshCallbacks.Add(() => label.Text = $"{readout.Label}: {readout.GetDisplayValue()}");
                parent.AddChild(label);
                break;
            }
        }
    }
}