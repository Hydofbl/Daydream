// Anything that must go back to its start state when a new run begins (doors, pickups, NPC dialogs...).
// Run.ResetRun finds every component with this interface in the scene, also on inactive objects.
public interface IResettable
{
    void ResetForRun();
}
