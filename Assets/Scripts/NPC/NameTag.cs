using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>World-space label that turns to face the camera and hides when far away.</summary>
    public class NameTag : MonoBehaviour
    {
        [SerializeField] float showWithin = 18f;
        [SerializeField] GameObject visual;

        void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null) return;
            var toCamera = transform.position - cam.transform.position;
            bool show = toCamera.sqrMagnitude < showWithin * showWithin;
            var target = visual != null ? visual : gameObject;
            if (target != gameObject && target.activeSelf != show) target.SetActive(show);
            if (show) transform.rotation = Quaternion.LookRotation(toCamera, Vector3.up);
        }
    }
}
