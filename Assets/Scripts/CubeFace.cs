using UnityEngine;

namespace CubePuzzle
{
    /// <summary>
    /// Represents one interior face of the cube. Attached to a face root GameObject
    /// that parents all of that face's walls, platforms, and transition triggers.
    ///
    /// Key design facts:
    ///   - All faces share the same world position (origin). Only one is active at a time.
    ///   - The face rotates around the Z-axis on activation so the entry edge is world-down.
    ///     All child objects (walls, spawn points, triggers) rotate with it.
    ///   - Spawn points are children of this GameObject, so their world positions are
    ///     automatically correct after the rotation is applied.
    /// </summary>
    public class CubeFace : MonoBehaviour
    {
        // The stable identifier used by CubeManager and CubeTopology to reference this face.
        [field: SerializeField] public CubeFaceId FaceId { get; private set; }

        [Header("Entry Spawn Points")]
        // Each spawn point is positioned on solid ground just inside the corresponding portal.
        // They must NOT sit over the portal gap itself, or the player will fall through on arrival.
        [Tooltip("Spawn point used when the player enters via the Top edge of this face.")]
        [SerializeField] private Transform spawnFromTop;

        [Tooltip("Spawn point used when the player enters via the Right edge of this face.")]
        [SerializeField] private Transform spawnFromRight;

        [Tooltip("Spawn point used when the player enters via the Bottom edge of this face.")]
        [SerializeField] private Transform spawnFromBottom;

        [Tooltip("Spawn point used when the player enters via the Left edge of this face.")]
        [SerializeField] private Transform spawnFromLeft;

        /// <summary>
        /// Activates this face for gameplay:
        ///   1. Enables the GameObject (walls, triggers, renderers all come alive).
        ///   2. Rotates the face so the entry edge faces world-down (becomes the floor).
        ///   3. Returns the world-space spawn position the player should be placed at.
        /// Called by CubeManager.ActivateFace() during a transition.
        /// </summary>
        public Vector3 Activate(EdgeDirection entryEdge)
        {
            gameObject.SetActive(true);

            // Rotate the face so the entry edge ends up at world-bottom.
            // All child objects (walls, platforms, triggers) inherit this rotation.
            float zRotation = GetRotationForEntry(entryEdge);
            transform.rotation = Quaternion.Euler(0f, 0f, zRotation);

            // The spawn point rotates with the face, so its world position is already correct.
            return GetSpawnPoint(entryEdge).position;
        }

        /// <summary>Disables the face. All child colliders and triggers go inactive.</summary>
        public void Deactivate()
        {
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Returns the Z-rotation (degrees) that places the given entry edge at world-bottom.
        ///
        /// Visualisation — rotate the face so the named edge is at the bottom:
        ///   Bottom  →   0°   Natural orientation; no rotation needed.
        ///   Top     → 180°   Flip the face upside-down.
        ///   Left    → +90°   CCW: the left edge swings down to world-bottom.
        ///   Right   →  −90°  CW:  the right edge swings down to world-bottom.
        /// </summary>
        private static float GetRotationForEntry(EdgeDirection entryEdge)
        {
            return entryEdge switch
            {
                EdgeDirection.Bottom => 0f,
                EdgeDirection.Top    => 180f,
                EdgeDirection.Left   => 90f,
                EdgeDirection.Right  => -90f,
                _                   => 0f
            };
        }

        /// <summary>
        /// Returns the spawn Transform for the given entry edge.
        /// These are child GameObjects placed on solid ground near each portal.
        /// </summary>
        private Transform GetSpawnPoint(EdgeDirection entryEdge)
        {
            return entryEdge switch
            {
                EdgeDirection.Top    => spawnFromTop,
                EdgeDirection.Right  => spawnFromRight,
                EdgeDirection.Bottom => spawnFromBottom,
                EdgeDirection.Left   => spawnFromLeft,
                _                   => spawnFromBottom
            };
        }
    }
}
