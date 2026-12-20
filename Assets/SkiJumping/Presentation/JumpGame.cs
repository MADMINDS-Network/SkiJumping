using UnityEngine;
using UnityEngine.InputSystem;

namespace SkiJumping
{
    public sealed class JumpGame : MonoBehaviour
    {
        [SerializeField] Shader alpine = null;
        [SerializeField] Shader winterSky = null;
        readonly JumpAttempt attempt = new JumpAttempt();
        JumpFrame frame;
        Camera view;
        JumperView jumper;
        HillView hill;
        JumpDisplay display;
        InputAction press;
        Material paint, sky;

        void Awake()
        {
            Application.targetFrameRate = 60;
            Initialise();
            Present(attempt.Advance(Time.realtimeSinceStartupAsDouble));
            press = new InputAction("Start or retry", InputActionType.Button, "<Pointer>/press");
#if UNITY_EDITOR
            press.AddBinding("<Keyboard>/space");
#endif
            press.performed += Press;
            press.Enable();
        }

        void Press(InputAction.CallbackContext input)
        {
            // An in-flight touch must never count as a press on a Retry button the player hasn't seen.
            if (frame.Phase != JumpPhase.Gate && frame.Phase != JumpPhase.Results) return;
            if (frame.Phase == JumpPhase.Results && input.control.device is Pointer pointer &&
                !display.OnButton(pointer.position.ReadValue())) return;
            Present(attempt.Advance(input.time, tap: true));
        }

        void Update()
        {
            Present(attempt.Advance(Time.realtimeSinceStartupAsDouble));
        }

        void OnDestroy()
        {
            press?.Dispose();
            if (Application.isPlaying)
            {
                Destroy(paint);
                Destroy(sky);
            }
        }

        public Camera Initialise()
        {
            paint = new Material(alpine);
            sky = new Material(winterSky);
            view = new GameObject("Follow camera", typeof(Camera)).GetComponent<Camera>();
            view.transform.SetParent(transform, false);
            view.tag = "MainCamera";
            view.gameObject.AddComponent<Skybox>().material = sky;
            view.nearClipPlane = 0.08f;
            view.farClipPlane = 850;
            view.allowHDR = false;
            hill = new HillView(transform, paint);
            jumper = new JumperView(transform, paint);
            display = new JumpDisplay(transform, view);
            return view;
        }

        public void Present(JumpFrame next)
        {
            frame = next;
            Vector3 feet = new Vector3(0, (float)frame.Height, (float)frame.Forward);
            float pitch = Mathf.Rad2Deg * (float)frame.DescentAngle;
            float snowPitch = Mathf.Atan((float)(JumpHill.SnowHeight(frame.Forward - 0.5) -
                JumpHill.SnowHeight(frame.Forward + 0.5))) * Mathf.Rad2Deg;
            float cameraPitch = pitch;
            if (frame.Phase == JumpPhase.Flight)
            {
                float time = (float)frame.PhaseSeconds;
                float flying = Mathf.Lerp(pitch - 9, snowPitch, (float)frame.SkiClosure);
                pitch = Mathf.Lerp(10.2f, flying, Mathf.SmoothStep(0, 1, time / 0.4f));
                cameraPitch = Mathf.Lerp(10.2f, 30, Mathf.SmoothStep(0, 1, time / 3.2f));
            }
            else if (frame.Phase >= JumpPhase.Landing)
            {
                pitch = snowPitch;
                cameraPitch = snowPitch - 5;
            }
            hill.Show(frame, feet, frame.Phase >= JumpPhase.Flight ? snowPitch : pitch);
            jumper.Pose(frame, feet, pitch);
            SetCamera(feet, cameraPitch);
            display.Show(frame);
        }

        void SetCamera(Vector3 feet, float pitch)
        {
            Vector3 eye, target;
            if (frame.FrontView)
            {
                eye = feet + new Vector3(-1.38f, 1.02f, 3.94f);
                target = feet + new Vector3(0.98f, 0.88f, 0.1f);
                view.fieldOfView = 39;
            }
            else
            {
                var alongHill = Quaternion.Euler(pitch, 0, 0);
                float fly = frame.Phase == JumpPhase.Flight
                    ? Mathf.SmoothStep(0, 1, (float)frame.PhaseSeconds / 1.1f) : 0;
                if (frame.Phase >= JumpPhase.Landing) fly = 1;
                float finish = frame.Phase == JumpPhase.Results ? 1 :
                    frame.Phase == JumpPhase.Landing ? Mathf.SmoothStep(0, 1, (float)frame.PhaseSeconds / JumpAttempt.OutrunSeconds) : 0;
                eye = feet + alongHill * new Vector3(0.78f * fly + 2.53f * finish,
                    1.64f + fly * 0.76f - 0.75f * finish, -4.2f - fly * 0.75f + finish * 2.65f);
                target = feet + alongHill * new Vector3(-1.25f * finish, 1.27f - 0.82f * finish, 2.4f - finish * 2.5f);
                view.fieldOfView = 54 - 13 * finish;
            }
            view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(target - eye));
        }
    }
}
