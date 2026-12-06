using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Saves where the player is (level, position, unlocked abilities) in PlayerPrefs
// so the main menu's Continue button can put them back there.
public static class GameSave
{
    private const string SceneKey = "save_scene";
    private const string PosXKey = "save_x";
    private const string PosYKey = "save_y";
    private const string AbilitiesKey = "save_abilities";

    public static bool HasSave => PlayerPrefs.HasKey(SceneKey);

    // True while a saved game is loading, so the bedroom intro can skip itself
    public static bool IsContinuing { get; private set; }

    public static void Save(PlayerController player)
    {
        PlayerPrefs.SetInt(SceneKey, SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.SetFloat(PosXKey, player.transform.position.x);
        PlayerPrefs.SetFloat(PosYKey, player.transform.position.y);

        // Each unlocked ability is stored as one bit (DoubleJump = bit 0, WallJump = bit 1, Dash = bit 2)
        int mask = 0;
        foreach (PlayerAbility ability in Enum.GetValues(typeof(PlayerAbility)))
        {
            if (player.Model.HasAbility(ability))
                mask |= 1 << (int)ability;
        }
        PlayerPrefs.SetInt(AbilitiesKey, mask);

        PlayerPrefs.Save();
    }

    public static void Delete()
    {
        PlayerPrefs.DeleteKey(SceneKey);
        PlayerPrefs.DeleteKey(PosXKey);
        PlayerPrefs.DeleteKey(PosYKey);
        PlayerPrefs.DeleteKey(AbilitiesKey);
    }

    public static void Continue()
    {
        if (!HasSave) return;

        IsContinuing = true;
        // Subscribed before the load, so this runs before the PlayerController's own sceneLoaded handler,
        // which means the player also takes the saved spot as its respawn point
        SceneManager.sceneLoaded += PlacePlayer;
        SceneManager.LoadScene(PlayerPrefs.GetInt(SceneKey));
    }

    private static void PlacePlayer(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= PlacePlayer;
        IsContinuing = false;

        PlayerController player = UnityEngine.Object.FindObjectOfType<PlayerController>();
        if (player == null) return;

        Vector3 savedPos = new Vector3(PlayerPrefs.GetFloat(PosXKey), PlayerPrefs.GetFloat(PosYKey), player.transform.position.z);
        player.transform.position = savedPos;

        // Move the physics body too, otherwise the Rigidbody can snap the player back for a frame
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = savedPos;
            rb.velocity = Vector2.zero;
        }

        // Point the camera at the room the player was saved in (it happens before the first frame, so it's a cut, not a glide)
        CameraManager.SwitchToRoomAt(savedPos, player.transform);

        int mask = PlayerPrefs.GetInt(AbilitiesKey, 0);
        foreach (PlayerAbility ability in Enum.GetValues(typeof(PlayerAbility)))
        {
            if ((mask & (1 << (int)ability)) != 0)
                player.UnlockAbility(ability);
        }
    }
}