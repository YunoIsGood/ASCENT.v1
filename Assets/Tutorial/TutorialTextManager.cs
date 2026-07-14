using System.Collections;
using UnityEngine;
using TMPro;

public class TutorialTextManager : MonoBehaviour
{
    [Header("Text Settings")]
    public TextMeshProUGUI tutorialText;
    public float typingSpeed = 0.1f;

    [Header("Animation Settings")]
    public GameObject imageFrame1;
    public GameObject imageFrame2;
    public float animationSpeed = 0.15f;


    void Start()
    {
        Time.timeScale = 1;
        SoundManager.instance.PlayBGM("90s");
    }

    private bool isTyping = false;

    public void PlayText(string message)
    {
        StopAllCoroutines(); 
        StartCoroutine(TypeSentence(message));
        StartCoroutine(AnimateCharacter());
    }

    IEnumerator TypeSentence(string message)
    {
        isTyping = true;
        tutorialText.text = "";

        foreach (char letter in message.ToCharArray())
        {
            tutorialText.text += letter;
            
            if (letter != ' ')
            {
                SoundManager.instance.PlaySFX("text");
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    IEnumerator AnimateCharacter()
    {
        while (isTyping)
        {
            imageFrame1.SetActive(false);
            imageFrame2.SetActive(true);
            yield return new WaitForSeconds(animationSpeed);

            if (!isTyping) break;

            imageFrame1.SetActive(true);
            imageFrame2.SetActive(false);
            yield return new WaitForSeconds(animationSpeed);
        }

        imageFrame1.SetActive(true);
        imageFrame2.SetActive(false);
    }
}