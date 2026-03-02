using UnityEngine;

namespace CubePuzzle
{
    /// <summary>
    /// Thin trigger placed inside the portal gap at each edge of a CubeFace.
    /// When the player overlaps it, it forwards the event to CubeManager.
    ///
    /// This script deliberately contains no transition logic — it only identifies
    /// which face and edge it belongs to and delegates everything else to CubeManager.
    /// The double-trigger guard (_isTransitioning) lives in CubeManager, not here.
    ///
    /// Setup requirements:
    ///   - Needs a Collider2D with Is Trigger = true on the same GameObject.
    ///   - The player GameObject must have the "Player" tag.
    ///   - ownerFace and exitEdge must be set correctly in the Inspector.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class FaceTransitionTrigger : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        // The face this trigger belongs to. Must match the CubeFace.FaceId of the parent face.
        [Tooltip("The face this trigger belongs to.")]
        [SerializeField] private CubeFaceId ownerFace;

        // Which edge portal this trigger guards. Together with ownerFace, uniquely identifies
        // which FaceConnection entry in CubeTopology to look up.
        [Tooltip("Which edge of the owner face this trigger guards.")]
        [SerializeField] private EdgeDirection exitEdge;

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Ignore anything that isn't the player.
            if (!other.CompareTag(PlayerTag))
                return;

            // Hand off to CubeManager. It will ignore the call if a transition is already running.
            CubeManager.Instance.BeginTransition(ownerFace, exitEdge);
        }
    }
}
