using UnityEngine;

namespace BmcArcade.Core
{
    [RequireComponent(typeof(Collider))]
    public class NearMissTriggerRelay : MonoBehaviour
    {
        [SerializeField] private OvertakeManager overtakeManager;
        [SerializeField] private bool isLeftSide;

        private void Reset()
        {
            Collider col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            overtakeManager?.RegisterTriggerEnter(other, isLeftSide);
        }

        private void OnTriggerExit(Collider other)
        {
            overtakeManager?.RegisterTriggerExit(other, isLeftSide);
        }
    }
}
