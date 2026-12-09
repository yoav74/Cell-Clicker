namespace CellClicker.Platform
{
    /// <summary>
    /// Decides which save wins when the phone's save and the cloud's disagree (see DECISIONS.md).
    /// The game implements it, because only the game knows what "progress" means in its own save data.
    /// </summary>
    public interface ISaveConflictRule
    {
        /// <summary>True to replace the phone's save with the cloud's; false to keep the phone's and upload it.</summary>
        bool KeepCloud(SaveFile local, SaveFile cloud);
    }
}
