using System;

namespace CSE3902Project.Game.Debug;

public record DebugStepperOption(
    string Category,
    string Label,
    Func<string> GetDisplayValue,
    Action Decrement,
    Action Increment) : DebugOption(Category, Label);