namespace CubePuzzle
{
    /// <summary>
    /// Stable identifier for each of the six interior faces of the cube.
    /// Used as a key in CubeTopology connections and as the CubeManager's
    /// active-face tracker. Prefer this over strings or indices so renames
    /// produce compile errors rather than silent mismatches.
    /// </summary>
    public enum CubeFaceId
    {
        Front,
        Back,
        Left,
        Right,
        Top,
        Bottom
    }
}
