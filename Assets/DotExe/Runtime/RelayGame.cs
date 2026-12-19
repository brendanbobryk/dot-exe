using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

namespace DotExe
{
    public sealed class RelayGame : MonoBehaviour
    {
        // Keep the original pace's records intact. The new pace has a separate local best.
        private string BestKey => run.InFoundry ? "Foundry.v1.bestTicks" : "RooftopRelay.v2.bestTicks";
        private readonly RelayInput input = new RelayInput();
        private Run run = new Run();
        private Stage stage;
        private SpriteDisplay display;
        private SoundBank sound;
        private int best;
        private double elapsed;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            best = PlayerPrefs.GetInt(BestKey, 0);
            display = new SpriteDisplay(transform);
            stage = new Stage(display);
            sound = new SoundBank(gameObject.AddComponent<AudioSource>());
        }

        private void OnEnable() => EnhancedTouchSupport.Enable();
        private void OnDisable() => EnhancedTouchSupport.Disable();

        private void OnDestroy()
        {
            display?.Dispose();
            sound?.Dispose();
        }

        private void Update()
        {
            display.Resize();
            input.Poll(display, run.Phase);
            if (input.SwitchCourse)
            {
                run = new Run(run.InFoundry ? Course.Relay : Course.Foundry);
                best = PlayerPrefs.GetInt(BestKey, 0);
                input.Clear();
            }
            else if (input.Restart || (input.Confirm && (run.Phase == Phase.Finished || run.Phase == Phase.Crashed)))
            {
                run = new Run(run.Level);
                Begin();
            }
            else if (run.Phase == Phase.Running)
            {
                if (input.Pause) Suspend();
                else Advance();
            }
            else if (input.Confirm || (input.Pause && run.Phase == Phase.Paused)) Begin();

            stage.Draw(run, display.View, run.Phase == Phase.Ready ? Time.unscaledTime : run.Seconds,
                best, input.Aim);
            display.EndFrame();
        }

        private void Begin()
        {
            elapsed = 0;
            input.Clear();
            run.Start();
        }

        private void Advance()
        {
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            Cue cues = Cue.None;
            while (elapsed >= Run.Tick && run.Phase == Phase.Running)
            {
                elapsed -= Run.Tick;
                cues |= run.Step(input.Consume());
            }
            if (cues != Cue.None) sound.Play(cues);
            if (run.Phase == Phase.Finished && (best == 0 || run.Ticks < best))
            {
                best = run.Ticks;
                PlayerPrefs.SetInt(BestKey, best);
                PlayerPrefs.Save();
            }
            if (run.Phase != Phase.Running) input.Clear();
        }

        private void Suspend()
        {
            run.Pause();
            input.Clear();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Suspend();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) Suspend();
        }
    }
}
