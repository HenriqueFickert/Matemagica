using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DOTweenUIMovement))]
public class DOTweenUIMovementEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        DOTweenUIMovement tweener = (DOTweenUIMovement)target;
        if (GUILayout.Button("Set Target Position"))
        {
            tweener.SetCurrentPositionAsTarget();
        }
    }
}
