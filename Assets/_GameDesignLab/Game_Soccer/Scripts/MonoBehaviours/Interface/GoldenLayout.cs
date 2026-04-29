using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(LayoutGroup))]
public class GoldenLayout : MonoBehaviour
{
    [SerializeField] private Vector2 offset;

    private LayoutGroup layoutGroup;

    private void Awake()
    {
        layoutGroup = GetComponent<LayoutGroup>();
    }


    public void ClearLayout()
    {
        layoutGroup.enabled = true;
    }


    public void SetLayout(GameObject[] goldenRects)
    {
        StartCoroutine(UpdateLayout(goldenRects));
    }

    private IEnumerator UpdateLayout(GameObject[] goldenRects)
    {
        yield return new WaitForEndOfFrame();


        layoutGroup.enabled = false;

        for (int i = 0; i < goldenRects.Length; i++)
        {
            int j = i + 4;
            if ((j % 3).Equals(2))
            {
                //raises the golden display a little
                goldenRects[i].GetComponent<RectTransform>().anchoredPosition += offset;
            }
        }
    }
}
