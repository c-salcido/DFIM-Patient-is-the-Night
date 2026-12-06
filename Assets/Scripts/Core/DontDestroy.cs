using UnityEngine;

//this was made using this tutorial: https://www.youtube.com/watch?v=hzdADY2LkJU
public class DontDestroy : MonoBehaviour
{
    private static GameObject[] persistentObjects = new GameObject[3];
    public int objectIndex;

    // Static arrays can survive between Play sessions in the editor, so start every run empty
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSlots() => persistentObjects = new GameObject[3];

    void Awake()
    {
        if (persistentObjects[objectIndex] == null)
        {
            persistentObjects[objectIndex] = gameObject;
            DontDestroyOnLoad(gameObject);
        }
        else if (persistentObjects[objectIndex] != gameObject)
        {
            Destroy(gameObject);
        }
    }

    // Removes every persistent object (player, camera rig) so the next scene's own copies are used.
    // Called when going back to the main menu.
    public static void DestroyAll()
    {
        for (int i = 0; i < persistentObjects.Length; i++)
        {
            if (persistentObjects[i] != null)
                Destroy(persistentObjects[i]);
            persistentObjects[i] = null;
        }
    }
}