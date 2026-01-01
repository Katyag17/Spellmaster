using UnityEngine;

public class CheckWordButton : MonoBehaviour
{
    public WordManager wordManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wordManager = FindObjectOfType<WordManager>();
    }

    public void CheckWord()
    {
        if (wordManager != null)
        {
            wordManager.SubmitWord();
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
