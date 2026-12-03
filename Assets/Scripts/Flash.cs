using System.Collections;
using UnityEngine;

public class Flash : MonoBehaviour
{
    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material whiteFlashMaterial;
    [SerializeField] private float flashTime = 0.1f;

    [SerializeField]private SpriteRenderer spriteRenderer;


    public void StartFlash()
    {
        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        
        spriteRenderer.material = whiteFlashMaterial;
        spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(flashTime);

        spriteRenderer.material = defaultMaterial;
    }
}