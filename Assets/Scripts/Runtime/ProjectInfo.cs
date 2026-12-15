using UnityEngine;

namespace SandboxVR
{
    /// <summary>
    /// Small runtime marker used to confirm that the Sandbox VR project loaded.
    /// </summary>
    public sealed class ProjectInfo : MonoBehaviour
    {
        [SerializeField] private string projectName = "Sandbox VR";
        [SerializeField] private string targetHeadset = "PICO 4";

        private void Start()
        {
            Debug.Log($"[{projectName}] Runtime initialized. Target: {targetHeadset}.");
        }
    }
}
