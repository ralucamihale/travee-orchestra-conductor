using System;
using System.Linq;
using UnityEngine;

namespace RoadGame
{
    public static class UOUtility
    {
        public static GameObject Create(string name, GameObject parent, params Type[] components)
        {
            var res = new GameObject(name, components);
            res.transform.parent = parent.transform;
            res.transform.localPosition = Vector3.zero;
            res.transform.localScale = Vector3.one;
            res.transform.localRotation = Quaternion.identity;
            return res;
        }

        public static void Destroy(GameObject go)
        {
            if (Application.isPlaying) {
                UnityEngine.Object.Destroy(go);
            } else {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
