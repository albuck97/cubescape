using System.Collections;
using UnityEngine;

namespace CubePuzzle
{
    /// <summary>
    /// Singleton coordinator for the cube puzzle. Responsibilities:
    ///   - Registers all CubeFace instances and keeps track of which one is active.
    ///   - Receives transition requests from FaceTransitionTrigger.
    ///   - Consults CubeTopology to resolve where the player goes next.
    ///   - Runs the transition coroutine that swaps faces and repositions the player.
    ///
    /// Gravity is always world-down. The face geometry rotates to align the entry edge
    /// with world-bottom, so the player's controls (left/right/jump) never need to change.
    /// </summary>
    public class CubeManager : MonoBehaviour
    {
        // How long to block re-triggering after a transition completes.
        // Prevents the player from immediately walking into the next portal on arrival.
        private const float TransitionCooldown = 0.5f;

        public static CubeManager Instance { get; private set; }

        [Header("Data")]
        // The ScriptableObject that maps face-edges to their connected face-edges.
        [SerializeField] private CubeTopology topology;

        [Header("References")]
        // All six CubeFace components. Order does not matter; they are looked up by FaceId.
        [SerializeField] private CubeFace[] faces;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Rigidbody2D playerRigidbody;

        [Header("Settings")]
        [SerializeField] private CubeFaceId startingFace = CubeFaceId.Front;
        // The entry edge used on the very first activation (determines the face's initial rotation).
        [SerializeField] private EdgeDirection startingEntryEdge = EdgeDirection.Bottom;

        private CubeFaceId _activeFaceId;
        private bool _isTransitioning;

        private void Awake()
        {
            // Standard singleton: destroy duplicates, keep the first instance.
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            // Ensure a clean state: deactivate all faces, then activate the starting face.
            // Without this, multiple faces could be active on the first frame if the
            // scene was saved with them enabled.
            foreach (CubeFace face in faces)
                face.Deactivate();

            ActivateFace(startingFace, startingEntryEdge);
        }

        /// <summary>
        /// Entry point for face transitions. Called by FaceTransitionTrigger when the
        /// player overlaps an edge trigger on the active face.
        /// Looks up the destination in CubeTopology and starts the transition coroutine.
        /// </summary>
        public void BeginTransition(CubeFaceId fromFace, EdgeDirection exitEdge)
        {
            // Guard: ignore triggers while a transition is already running.
            if (_isTransitioning)
                return;

            // Resolve the destination from the data asset.
            if (!topology.TryGetConnection(fromFace, exitEdge, out CubeFaceId toFace, out EdgeDirection entryEdge))
            {
                Debug.LogWarning($"[CubeManager] No connection defined from {fromFace}:{exitEdge}.");
                return;
            }

            StartCoroutine(TransitionRoutine(fromFace, toFace, entryEdge));
        }

        private IEnumerator TransitionRoutine(CubeFaceId fromFace, CubeFaceId toFace, EdgeDirection entryEdge)
        {
            _isTransitioning = true;

            // Reset ground state first (also zeroes velocity and angular velocity) while
            // the Rigidbody is still Dynamic, then switch to Kinematic to freeze physics.
            // OnCollisionExit2D is not guaranteed to fire when a face is instantly deactivated,
            // so we reset manually to avoid stale ground contacts carrying into the next face.
            if (playerTransform.TryGetComponent<PlayerController>(out PlayerController controller))
                controller.ResetGroundState();

            playerRigidbody.bodyType = RigidbodyType2D.Kinematic;

            // Deactivate current face (disables all its colliders, triggers, renderers).
            CubeFace currentFace = GetFace(_activeFaceId);
            currentFace?.Deactivate();

            // One-frame pause to let Unity fully process the deactivation before activating the next face.
            yield return null;

            // Activate the new face: rotates it for the entry edge and moves the player to the spawn point.
            ActivateFace(toFace, entryEdge);

            // Re-enable player physics now that the face is ready.
            playerRigidbody.bodyType = RigidbodyType2D.Dynamic;

            // Cooldown: prevents immediate re-trigger if the player spawns near another portal.
            yield return new WaitForSeconds(TransitionCooldown);
            _isTransitioning = false;
        }

        /// <summary>
        /// Activates the given face with the given entry orientation and moves the player
        /// to the face's corresponding spawn point.
        /// </summary>
        private void ActivateFace(CubeFaceId faceId, EdgeDirection entryEdge)
        {
            CubeFace face = GetFace(faceId);
            if (face == null)
            {
                Debug.LogError($"[CubeManager] Face {faceId} not found in the faces array.");
                return;
            }

            // Activate returns the world-space spawn position after applying the rotation.
            Vector3 spawnPosition = face.Activate(entryEdge);
            playerTransform.position = spawnPosition;
            _activeFaceId = faceId;
        }

        /// <summary>Returns the CubeFace with the matching FaceId, or null if not found.</summary>
        private CubeFace GetFace(CubeFaceId faceId)
        {
            foreach (CubeFace face in faces)
            {
                if (face.FaceId == faceId)
                    return face;
            }
            return null;
        }
    }
}
