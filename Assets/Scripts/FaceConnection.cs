using System;

namespace CubePuzzle
{
    /// <summary>
    /// A single directed link between one face-edge and another face-edge.
    ///
    /// Connections are directional — store each pair twice in CubeTopology:
    ///   Front:Bottom → Bottom:Top   (player exits Front's bottom, enters Bottom's top)
    ///   Bottom:Top   → Front:Bottom (player exits Bottom's top, enters Front's bottom)
    ///
    /// The 'toEdge' field is the *entry edge* on the destination face.
    /// CubeFace.Activate() rotates the destination face so that edge faces world-down,
    /// making it the floor for the player to land on.
    /// </summary>
    [Serializable]
    public struct FaceConnection
    {
        /// <summary>The face the player is leaving from.</summary>
        public CubeFaceId fromFace;

        /// <summary>The edge on the source face the player exits through.</summary>
        public EdgeDirection fromEdge;

        /// <summary>The face the player arrives on.</summary>
        public CubeFaceId toFace;

        /// <summary>
        /// The edge on the destination face the player enters through.
        /// CubeFace rotates itself so this edge is at world-bottom (becomes the floor).
        /// </summary>
        public EdgeDirection toEdge;
    }
}
