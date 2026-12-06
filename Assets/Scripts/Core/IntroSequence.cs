using UnityEngine;
using UnityEngine.Playables;

public class IntroSequence : MonoBehaviour
{
    [SerializeField] private PlayableDirector introCutscene;
    [SerializeField] private GameObject pressEnterPrompt;
    [SerializeField] private PlayableDirector wakeUpCutscene;

    // Things the intro timeline normally turns off itself (intro camera, intro text).
    // When the intro is skipped they have to be turned off here instead, or the intro camera keeps priority.
    [SerializeField] private GameObject[] hideWhenSkipped;

    private bool waitingForEnter;

    private void Awake()
    {
        pressEnterPrompt.SetActive(false);

        // Coming back from a save: don't replay the intro, the player is already where they left off
        if (GameSave.IsContinuing)
        {
            introCutscene.playOnAwake = false;
            introCutscene.Stop();

            foreach (GameObject obj in hideWhenSkipped)
            {
                if (obj != null) obj.SetActive(false);
            }

            enabled = false;
            return;
        }

        introCutscene.stopped += HandleIntroFinished;
    }
    
    private void OnDestroy() => introCutscene.stopped -= HandleIntroFinished;

    private void HandleIntroFinished(PlayableDirector _)
    {
        CutsceneControlLock.Hold(this);
        pressEnterPrompt.SetActive(true);
        waitingForEnter = true;
    }

    private void Update()
    {
        if (!waitingForEnter)
            return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            waitingForEnter = false;
            pressEnterPrompt.SetActive(false);
            wakeUpCutscene.Play();

            CutsceneControlLock.Release(this);
        }
    }
}