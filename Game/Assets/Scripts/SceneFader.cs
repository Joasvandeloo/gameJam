using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    public CanvasGroup fade;
    public float speed = 2f;

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void PlayGame()
    {
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        fade.blocksRaycasts = true;

        while (fade.alpha < 1)
        {
            fade.alpha += Time.deltaTime * speed;
            yield return null;
        }

        SceneManager.LoadScene("SampleScene");
    }

    IEnumerator FadeIn()
    {
        fade.alpha = 1;
        fade.blocksRaycasts = true;

        while (fade.alpha > 0)
        {
            fade.alpha -= Time.deltaTime * speed;
            yield return null;
        }

        fade.blocksRaycasts = false;
    }
}