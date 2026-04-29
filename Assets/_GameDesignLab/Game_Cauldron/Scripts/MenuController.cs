using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class MenuController : MonoBehaviour
{
    public Animator fadeAnim;
    public static Animator fadeAnimUser;

    public static bool estaPausado;

    private void Awake()
    {
        fadeAnimUser = fadeAnim;
    }

    void Start()
    {
        fadeAnimUser.SetBool("LockFade", false);

        if (SceneManager.GetActiveScene().name == "CAULDRON_Menu")
        {
            estaPausado = false;
            Time.timeScale = 1;
        }
    }

    public void PausarJogo()
    {
        estaPausado = !estaPausado;
        if (estaPausado)
        {
            Time.timeScale = 0;
        }else
        {
            Time.timeScale = 1;
        }
    }

    public void ChangeScene(string sceneName)
    {
        StartCoroutine(FadeOut(2,sceneName));
    }

    public void AtivadorFadeSemTrocarScene()
    {
        FadesSemTrocarScene();
    }

    public static IEnumerator FadeOut(float FadeTime,string sceneName)
    {
        fadeAnimUser.SetTrigger("FadeOut");
        fadeAnimUser.SetBool("LockFade", true);

        float timer = 0;

        while (timer < FadeTime)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        SceneManager.LoadSceneAsync(sceneName);
        fadeAnimUser.SetBool("LockFade", false);
    }

    public static void FadesSemTrocarScene()
    {
        fadeAnimUser.SetBool("LockFade", false);
        fadeAnimUser.SetTrigger("FadeOut");
    }


    public void OpenMenu(GameObject MenuToOpen)
    {
        MenuToOpen.transform.DOScaleY(1, 0.3f).SetUpdate(true);
        MenuToOpen.transform.DOScaleX(1, 0.3f).SetUpdate(true);
    }

    public void CloseMenu(GameObject MenuToOpen)
    {
        MenuToOpen.transform.DOScaleY(0, 0.3f).SetUpdate(true);
        MenuToOpen.transform.DOScaleX(0, 0.3f).SetUpdate(true);
    }
}
