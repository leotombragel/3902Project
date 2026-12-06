using System;

namespace CSE3902Project.Game.Debug;

public record DebugToggleOption(string Category, string Label, Func<bool> Get, Action<bool> Set)
    : DebugOption(Category, Label);