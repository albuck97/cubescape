namespace CubePuzzle
{
    /// <summary>
    /// One of the four edges of a cube face.
    ///
    /// An edge plays two distinct roles in the topology:
    ///   Exit edge  — the edge the player walks off on the source face.
    ///   Entry edge — the edge the player arrives through on the destination face.
    ///                This edge is rotated to face world-down on arrival (becomes the floor).
    /// </summary>
    public enum EdgeDirection
    {
        Top,
        Right,
        Bottom,
        Left
    }
}
