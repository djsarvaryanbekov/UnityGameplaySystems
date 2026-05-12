namespace Project.Systems.Interaction
{
    /// <summary>
    /// Anything in the world the player can interact with by pressing E.
    /// The player code never knows the concrete type — only this contract.
    /// </summary>
    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract(InteractionContext ctx);
        void Interact(InteractionContext ctx);
    }
}
