using UnityEngine;

namespace CubePuzzle
{
    /// <summary>
    /// Data asset that defines all face-edge connections for one cube level.
    /// Create one via Assets > Create > CubePuzzle > CubeTopology.
    ///
    /// Design notes:
    ///   - One asset per level. Swap the reference on CubeManager to change topology.
    ///   - Every connection must be stored twice: A→B and B→A.
    ///   - The 'toEdge' on each connection is the entry edge that becomes the floor
    ///     when the player arrives. CubeFace.Activate() reads this to set its Z-rotation.
    ///   - If a connection is missing, CubeManager logs a warning and cancels the transition.
    /// </summary>
    [CreateAssetMenu(fileName = "CubeTopology", menuName = "CubePuzzle/CubeTopology")]
    public class CubeTopology : ScriptableObject
    {
        // All directed face-edge connections for this level. Populated in the Inspector.
        [SerializeField] private FaceConnection[] connections;

        /// <summary>
        /// Given the face the player left and the edge they exited through, returns the
        /// destination face and the entry edge the player arrives on.
        /// The entry edge is the edge of the destination face that becomes the floor.
        /// Returns false if no matching connection is registered.
        /// </summary>
        public bool TryGetConnection(CubeFaceId fromFace, EdgeDirection fromEdge,
            out CubeFaceId toFace, out EdgeDirection toEdge)
        {
            // Linear scan is fine — there are at most 24 entries (6 faces × 4 edges).
            foreach (FaceConnection connection in connections)
            {
                if (connection.fromFace == fromFace && connection.fromEdge == fromEdge)
                {
                    toFace = connection.toFace;
                    toEdge = connection.toEdge;
                    return true;
                }
            }

            toFace = default;
            toEdge = default;
            return false;
        }
    }
}
