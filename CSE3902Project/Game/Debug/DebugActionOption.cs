using System;

namespace CSE3902Project.Game.Debug;

public record DebugActionOption(string Category, string Label, Action Execute, bool CloseMenuAfter = false)
    : DebugOption(Category, Label);