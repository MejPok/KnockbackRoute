using Assets.Code.Tutorial;
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialControl : MonoBehaviour
{
    public List<TutorialTrigger> tutorialTriggers = new();
    public TextMeshProUGUI tutorialText;

    public GameObject goIntoMainGame;


    public int triggerIndex;

    void Start()
    {
        triggerIndex = 0;    
    }

    private void Update()
    {
        for(int i = 0; i < tutorialTriggers.Count; i++)
        {
            if(i != triggerIndex)
            {
                tutorialTriggers[i].gameObject.SetActive(false);

            } else
            {
                tutorialTriggers[i].gameObject.SetActive(true);
                tutorialText.text = tutorialTriggers[i].tutorialTextDisplay;

                if (tutorialTriggers[i].PlayerInside)
                {
                    tutorialTriggers[i].gameObject.SetActive(false);
                    triggerIndex++;
                }
            }
        }

        if(triggerIndex == tutorialTriggers.Count - 1)
        {
            goIntoMainGame.SetActive(true);
        } else
        {
            goIntoMainGame.SetActive(false);

        }



    }

    public void exitTutorial()
    {
        DestroyManager.instance.DestroyTutorialObjects();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 2);
    }

}
