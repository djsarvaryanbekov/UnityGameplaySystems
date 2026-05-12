namespace Project.Systems.LevelGen
{
    /// <summary>
    /// Anything that can draw a DungeonResult. PrimitiveDungeonRenderer uses cubes; you could
    /// add a TilemapDungeonRenderer without touching the generator.
    /// </summary>
    public interface IDungeonRenderer
    {
        void Render(DungeonResult result);
        void Clear();
    }
}
