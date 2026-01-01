using UnityEngine;

public class Letter : MonoBehaviour
{
    private char letter;
    public bool isUsed  = false;

    private WordManager wordManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        wordManager = FindObjectOfType<WordManager>();
        wordManager.RegisterLetter(this);
    }

    private void OnMouseDown()
    {
        if (!isUsed)
        {   
            isUsed = true;
            wordManager.AddLetter(letter);
            gameObject.SetActive(false);
            Debug.Log("Letter Clicked: " + letter);
        } else {
            Debug.Log("The letter is used!");
        }
    }

    public void SetLetter(char newLetter)
    {
        letter = newLetter;
        ResetLetter();
    }

    public void ResetLetter()
    {
        isUsed = false;

        gameObject.SetActive(true);
        if (isUsed == false) {
            Debug.Log("false!");
        }

        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.enabled = true; // Force visibility
        }
            Debug.Log("Reappeared" + gameObject.name);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
