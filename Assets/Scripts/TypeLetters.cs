using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TypeLetters : MonoBehaviour
{
    public TextMeshProUGUI displayText;
    private string currentText = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
   
    void Update()
    {
        foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(key)) 
            {
                Debug.Log("Another key " + key);
                // Only update for valid keys (letters or space)
                if ((key >= KeyCode.A && key <= KeyCode.Z)) 
                {
                    Debug.Log("One more key");
                    currentText += key.ToString().Replace("Alpha", "");
                    displayText.text = currentText;  // Update the TextMeshProUGUI text here
                    Debug.Log("Current Text: " + currentText);
                    }
                }
            }
        
    }
}

