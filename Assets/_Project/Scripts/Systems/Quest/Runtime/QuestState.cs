namespace Project.Systems.Quest
{
    public enum QuestState
    {
        Inactive,
        Active,
        Completed,  // all objectives done, reward not yet granted
        Rewarded    // reward delivered, quest closed
    }
}
