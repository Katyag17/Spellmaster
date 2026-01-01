using UnityEngine;

public class ResetWordButton : MonoBehaviour
{
    public WordManager wordManager;
    private Letter letter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (wordManager == null)
        {
            wordManager = FindObjectOfType<WordManager>();
        }
    }

    public void ResetWord()
    {
        if (wordManager != null)
        {
            wordManager.ResetWord();
            //Letter[] allLetters = FindObjectsOfType<Letter>();
            //Debug.Log(allLetters.Length);

            foreach (Letter letter in wordManager.GetAllLetters())
            {
                //letter.isUsed = false;
                //letter.gameObject.SetActive(true); // Forces reactivation
                //Debug.Log("I reset the letter!");
                letter.ResetLetter();
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
