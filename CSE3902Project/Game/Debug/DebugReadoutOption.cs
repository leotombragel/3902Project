using System;

namespace CSE3902Project.Game.Debug;

public record DebugReadoutOption(string Category, string Label, Func<string> GetDisplayValue)
    : DebugOption(Category, Label);