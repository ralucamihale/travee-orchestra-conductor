using UnityEngine;
using UnityEditor;

namespace SpaceMeasurement
{
    [CustomEditor(typeof(ProceduralCylinder))]
    public class ProceduralCylinderEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            ProceduralCylinder cyl = (ProceduralCylinder)target;

            if (GUILayout.Button("Generate Cylinder"))
            {
                cyl.Generate();
            }
        }
    }
}
