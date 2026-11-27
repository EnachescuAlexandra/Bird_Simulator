namespace BirdLife.Gameplay
{
    // Platform-specific presentation text; does not own input bindings or gameplay rules.
    internal static class MenuInstructions
    {
        public static string ForPlatform(bool xr, bool editor)
        {
            string controls = xr
                ? "QUEST\nLeft stick: steer and speed. Lean to steer when the stick is centered.\nMove both controllers for wingbeats, or use the right trigger.\nHold X to recenter; B changes view. Use the controller ray to select."
                : editor
                    ? "EDITOR\nA / D: steer. W / S: speed. Space: take off or flap.\nR: return to refuge. N: restart the food mission. Escape: pause.\nUse the mouse to select menu buttons."
                    : "ANDROID\nUse the on-screen steering control and flap button to fly.\nUse Return to Nest to recover and Restart to reset the mission.\nTap menu buttons and Pause to navigate.";
            return controls + "\n\nFood for Survival: collect 3 portions on the ground, then land at the refuge.\nFree Exploration has no mandatory objective.";
        }
    }
}
