using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DOTweenUIColor))]
public class DOTweenUIColorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        DOTweenUIColor tweener = (DOTweenUIColor)target;
        if (GUILayout.Button("Set Target Color"))
        {
            tweener.SetCurrentColorAsTarget();
        }
    }
}
