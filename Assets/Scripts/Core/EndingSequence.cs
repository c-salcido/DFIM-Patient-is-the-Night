using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

// Plays the ending cinematic, waits for it (and any dialogue it opens) to finish, then goes back to the main menu.
// The ending trigger's On Trigger Enter calls PlayEnding instead of PlayableDirector.Play.
public class EndingSequence : MonoBehaviour
{
    [SerializeField] private PlayableDirector endingCinematic;
    [SerializeField] private int mainMenuSceneIndex = 0;
    // Short hold on the last shot before cutting to the menu
    [SerializeField] private float delayBeforeMenu = 1.5f;

    private bool started;

    public void PlayEnding()
    {
        // The trigger can fire more than once (e.g. the player's collider re-enters it)
        if (started) return;
        started = true;

        StartCoroutine(EndingRoutine());
    }

    private IEnumerator EndingRoutine()
    {
        // Keeps the player still for the whole ending; released automatically when the menu loads
        CutsceneControlLock.Hold(this);

        endingCinematic.Play();

        // Wait for the timeline to finish, then for any dialogue that's still open
        while (endingCinematic.state == PlayState.Playing)
            yield return null;

        while (DialoguePresenter.Instance != null && DialoguePresenter.Instance.IsOpen)
            yield return null;

        yield return new WaitForSeconds(delayBeforeMenu);

        // The game is finished, so Continue shouldn't bring the player back to the ending
        GameSave.Delete();

        // Same as Return to menu: remove the kept player and camera rig so they don't follow into the menu
        DontDestroy.DestroyAll();
        SceneManager.LoadScene(mainMenuSceneIndex);
    }
}