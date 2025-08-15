using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject damageTextPrefab;
    public GameObject healthTextPrefab;

    public Canvas gameCanvas;
     
    private void Awake()
    {
        gameCanvas = FindObjectOfType<Canvas>();
        
    }

    private void OnEnable()
    {
        CharacterEvents.characterDamaged += CharacterTookDamage;
        CharacterEvents.characterHealed +=CharacterHealed;
    }

    private void OnDisable()
    {
        CharacterEvents.characterDamaged -=CharacterTookDamage;
        CharacterEvents.characterHealed -=CharacterHealed;
    }


    public void CharacterTookDamage(GameObject character, int damageReceived)
    {
        // Validasi Camera.main
        if (Camera.main == null)
        {
            Debug.LogError("Main camera is not found in the scene or not tagged as 'MainCamera'.");
            return;
        }

        // Validasi parameter character
        if (character == null)
        {
            Debug.LogError("Character is null! Make sure to pass a valid GameObject.");
            return;
        }

        // Validasi damageTextPrefab
        if (damageTextPrefab == null)
        {
            Debug.LogError("DamageTextPrefab is not assigned in the Inspector.");
            return;
        }

        // Validasi gameCanvas
        if (gameCanvas == null)
        {
            Debug.LogError("GameCanvas is not assigned in the Inspector.");
            return;
        }

        // Hitung posisi spawn
        Vector3 spawnPosition = Camera.main.WorldToScreenPoint(character.transform.position);

        // Instantiate damage text
        TMP_Text tmpText = Instantiate(damageTextPrefab, spawnPosition, Quaternion.identity, gameCanvas.transform)
            .GetComponent<TMP_Text>();

        // Set nilai damage pada teks
        tmpText.text = damageReceived.ToString();
    }

    public void CharacterHealed(GameObject character, int healthRestored)
    {
        Vector3 spawnPosition = Camera.main.WorldToScreenPoint(character.transform.position);

        TMP_Text tmpText = Instantiate(healthTextPrefab, spawnPosition, Quaternion.identity, gameCanvas.transform)
            .GetComponent<TMP_Text>();

        tmpText.text = healthRestored.ToString();
    }
}
