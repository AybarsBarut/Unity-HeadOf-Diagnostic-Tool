using UnityEngine;
using System;

public enum DiagnosticLanguage
{
    English,
    Turkish
}

[Serializable]
public class CharacterHeadOffset
{
    public string characterName;
    public HelperBase character;
    public float headOffsetY = 0f;
    public bool usePercentage = true;
    [Range(0.7f, 1.0f)]
    public float headHeightPercentage = 0.9f;
}

public class HeadOfDiagnostic : MonoBehaviour
{
    [Header("Dil / Language")]
    public DiagnosticLanguage language = DiagnosticLanguage.Turkish;
    
    [Header("Karakter Tespiti")]
    public bool autoFindCharacters = true;
    
    [Header("Manuel Atama")]
    public HelperBase[] characters;
    
    [Header("Karakter Başına Ayarlar")]
    public CharacterHeadOffset[] characterOffsets;
    
    [Header("Görselleştirme")]
    public bool showGizmos = true;
    public float gizmoSphereSize = 0.1f;
    public Color headPositionColor = Color.green;
    
    [Header("Otomatik Düzeltme")]
    public bool autoFixHeadPositions = false;
    
    [Range(0.7f, 1.0f)]
    public float headHeightPercentage = 0.9f;


    private string Loc(string en, string tr)
    {
        return language == DiagnosticLanguage.English ? en : tr;
    }

    private void Start()
    {
        if (autoFindCharacters)
        {
            characters = FindObjectsOfType<HelperBase>();
            Debug.Log(Loc(
                $"Found {characters.Length} HelperBase characters in scene",
                $"Sahnede {characters.Length} HelperBase karakter bulundu"
            ));
        }
        
        DiagnoseAllCharacters();
        
        if (autoFixHeadPositions)
        {
            FixAllHeadPositions();
        }
    }


    [ContextMenu("Diagnose All Characters")]
    public void DiagnoseAllCharacters()
    {
        if (characters == null || characters.Length == 0)
        {
            Debug.LogWarning(Loc("No characters assigned!", "Karakter atanmadı!"));
            return;
        }

        Debug.Log(Loc("=== HeadOf Diagnostic ===", "=== HeadOf Tanılama ==="));
        
        foreach (var character in characters)
        {
            if (character == null) continue;
            
            string charName = character.gameObject.name;
            Vector3 bodyPos = character.transform.position;
            Vector3 headPos = character.Head.position;
            float headHeight = headPos.y;
            float bodyHeight = bodyPos.y;
            float relativeHeight = headHeight - bodyHeight;
            
            // Get character bounds to estimate total height
            Renderer[] renderers = character.GetComponentsInChildren<Renderer>();
            Bounds combinedBounds = new Bounds(bodyPos, Vector3.zero);
            foreach (var renderer in renderers)
            {
                combinedBounds.Encapsulate(renderer.bounds);
            }
            float totalHeight = combinedBounds.size.y;
            float headPercentage = relativeHeight / totalHeight;
            
            Debug.Log($"{charName}: {Loc("Head at", "Kafa")} {headPercentage * 100:F1}% {Loc("of height", "yükseklikte")}");
            
            if (headPercentage < 0.7f)
                Debug.LogWarning($"⚠️ {charName}: {Loc("HeadOf too low", "HeadOf çok alçak")} ({headPercentage * 100:F1}%)");
            else if (headPercentage > 1.0f)
                Debug.LogWarning($"⚠️ {charName}: {Loc("HeadOf above character", "HeadOf karakter üstünde")} ({headPercentage * 100:F1}%)");
            else
                Debug.Log($"✓ {charName} OK");
            
            LookAtController lookAtController = character.GetComponentInChildren<LookAtController>();
            if (lookAtController == null)
                Debug.LogError($"❌ {charName}: {Loc("No LookAtController", "LookAtController yok")}");
            
            Debug.Log("---");
        }
    }

    [ContextMenu("Fix All Head Positions")]
    public void FixAllHeadPositions()
    {
        if (characters == null || characters.Length == 0)
        {
            Debug.LogWarning(Loc("No characters assigned!", "Karakter atanmadı!"));
            return;
        }

        Debug.Log(Loc("=== Fixing HeadOf ===", "=== HeadOf Düzeltiliyor ==="));
        
        foreach (var character in characters)
        {
            if (character == null) continue;
            
            string charName = character.gameObject.name;
            
            // Check if there's a specific offset for this character
            CharacterHeadOffset specificOffset = null;
            if (characterOffsets != null)
            {
                foreach (var offset in characterOffsets)
                {
                    if (offset.character == character || offset.characterName == charName)
                    {
                        specificOffset = offset;
                        break;
                    }
                }
            }
            
            Renderer[] renderers = character.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                Debug.LogWarning($"{charName}: {Loc("No renderers, skipping", "Renderer yok, atlanıyor")}");
                continue;
            }
            
            Bounds combinedBounds = new Bounds(character.transform.position, Vector3.zero);
            foreach (var renderer in renderers)
            {
                combinedBounds.Encapsulate(renderer.bounds);
            }
            
            float totalHeight = combinedBounds.size.y;
            //written by Aybars Barut-2026
            float targetHeadHeight;
            
            if (specificOffset != null)
            {
                if (specificOffset.usePercentage)
                    targetHeadHeight = character.transform.position.y + (totalHeight * specificOffset.headHeightPercentage);
                else
                    targetHeadHeight = character.Head.position.y + specificOffset.headOffsetY;
            }
            else
            {
                targetHeadHeight = character.transform.position.y + (totalHeight * headHeightPercentage);
            }
            
            Vector3 oldHeadPos = character.Head.position;
            Vector3 newHeadPos = new Vector3(oldHeadPos.x, targetHeadHeight, oldHeadPos.z);
            character.Head.position = newHeadPos;
            
            float change = newHeadPos.y - oldHeadPos.y;
            Debug.Log($"✓ {charName}: {change:+0.00;-0.00}m");
        }
        
        Debug.Log(Loc("=== Complete ===", "=== Tamamlandı ==="));
    }


    private void OnDrawGizmos()
    {
        if (!showGizmos || characters == null) return;
        
        foreach (var character in characters)
        {
            if (character == null || character.Head == null) continue;
            
            // Draw sphere at head position
            Gizmos.color = headPositionColor;
            Gizmos.DrawSphere(character.Head.position, gizmoSphereSize);
            
            // Draw line from body to head
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(character.transform.position, character.Head.position);
        }
    }
}
