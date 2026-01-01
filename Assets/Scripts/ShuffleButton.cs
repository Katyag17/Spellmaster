using UnityEngine;
//using UnityEngine.UI;

public class ShuffleButton : MonoBehaviour
{
    public LetterGenerator letterGenerator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (letterGenerator == null)
        {
            letterGenerator = FindObjectOfType<LetterGenerator>();
        }
    }

    public void ReshuffleLetters()
    {
        if (letterGenerator != null)
        {
            letterGenerator.ReshuffleLetters();
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
