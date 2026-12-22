using UnityEngine;

namespace FastAndFractured.Customization
{
    public static class PreviewModel
    {
        private const string ANIMATION_NAMESPACE = "UnityEngine.Animations";
        private const int MAX_STRIP_PASSES = 4;
        private const string HOLDER_NAME = "[PreviewHolder]";

        public static GameObject Create(GameObject prefab, Transform parent)
        {
            var holder = new GameObject(HOLDER_NAME);
            holder.SetActive(false);
            GameObject model = Object.Instantiate(prefab, holder.transform);
            model.name = prefab.name;
            Strip(model);
            model.transform.SetParent(parent, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            Object.Destroy(holder);
            return model;
        }

        private static void Strip(GameObject model)
        {
            foreach (ParticleSystem particles in model.GetComponentsInChildren<ParticleSystem>(true))
                particles.gameObject.SetActive(false);
            for (int pass = 0; pass < MAX_STRIP_PASSES; pass++)
            {
                bool removed = false;
                foreach (MonoBehaviour behaviour in model.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (Keeps(behaviour) || IsRequiredByAnother(behaviour)) continue;
                    Object.DestroyImmediate(behaviour);
                    removed = true;
                }
                if (!removed) break;
            }
            foreach (AudioSource audio in model.GetComponentsInChildren<AudioSource>(true)) Object.DestroyImmediate(audio);
            foreach (WheelCollider wheel in model.GetComponentsInChildren<WheelCollider>(true)) Object.DestroyImmediate(wheel);
            foreach (Collider collider in model.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
            foreach (Rigidbody body in model.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(body);
        }

        private static bool IsRequiredByAnother(Component component)
        {
            System.Type type = component.GetType();
            foreach (Component other in component.GetComponents<Component>())
            {
                if (other == null || other == component) continue;
                foreach (RequireComponent require in other.GetType().GetCustomAttributes(typeof(RequireComponent), true))
                    if (Requires(require.m_Type0, type) || Requires(require.m_Type1, type) || Requires(require.m_Type2, type)) return true;
            }
            return false;
        }

        private static bool Requires(System.Type required, System.Type type) => required != null && required.IsAssignableFrom(type);

        private static bool Keeps(MonoBehaviour behaviour) =>
            behaviour == null || behaviour is CustomizationRig || behaviour is CustomizationAnchor ||
            (behaviour.GetType().Namespace ?? string.Empty).StartsWith(ANIMATION_NAMESPACE);
    }
}
