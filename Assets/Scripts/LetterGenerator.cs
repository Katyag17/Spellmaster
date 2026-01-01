using UnityEngine;

public class LetterGenerator : MonoBehaviour
{
    private GameObject[] letterPrefabs;
    private GameObject[] spawnedLetters;
    void LoadLetterModels()
    {
    
        letterPrefabs = Resources.LoadAll<GameObject>("uppercase");

        if (letterPrefabs.Length == 0)
        {
            Debug.LogError("No letter models found");

        }

    }

        public void GenerateRandomLetters()
        {
            if (spawnedLetters != null)
            {
                foreach (GameObject letter in spawnedLetters)
                {
                    if (letter != null)
                    {
                        Destroy(letter);
                    }
                }
            }

            spawnedLetters = new GameObject[9];

            float startX = 0f;
            float startY = 0f;
            float startZ = 0f;

            float spacing = 2f;

            for (int i = 0; i < 9; i++)
            {
                GameObject randomLetterPrefab = letterPrefabs[Random.Range(0, letterPrefabs.Length)];

                Vector3 position = new Vector3(startX + (i * spacing), startY, startZ);

                GameObject letterObject = Instantiate(randomLetterPrefab, position, Quaternion.identity);

                spawnedLetters[i] = letterObject;

                Letter letterScript = letterObject.GetComponent<Letter>();

                if (letterScript != null)
                {
                    letterScript.SetLetter(randomLetterPrefab.name[0]);
                }

            }
        }
    
    public void ReshuffleLetters()
    {
        foreach (GameObject letter in spawnedLetters)
        {
            if (letter != null)
            {
                Destroy(letter);
            }
        }
        GenerateRandomLetters();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadLetterModels();

        GenerateRandomLetters();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}