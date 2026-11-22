// Run in the connected Editor, stopped: unity command script eval_file tests/quest-alignment-regression.cs
// Transient objects/device only; never saves scenes or changes physical devices.

if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode) throw new System.Exception("Run stopped, outside a user's Play session.");
if (UnityEngine.InputSystem.InputSystem.GetDevice<UnityEngine.InputSystem.XR.XRHMD>() != null) throw new System.Exception("Disconnect the test/simulator HMD first; never modify an existing device.");
var original = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
bool originalDirty = original.isDirty;
var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Additive);
UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
UnityEngine.InputSystem.XR.XRHMD head = null;
var results = new System.Collections.Generic.List<string>();
int checks = 0;
const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
void Set(object o, string name, object value) => o.GetType().GetField(name, flags).SetValue(o, value);
object Call(object o, string name, params object[] args) => o.GetType().GetMethod(name, flags).Invoke(o, args);
void Near(float actual, float expected, string name) {
    checks++;
    if (float.IsNaN(actual) || Mathf.Abs(actual - expected) > .0002f) throw new System.Exception(name + ": " + actual + " != " + expected);
}
try {
    head = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.XR.XRHMD>();
    void Tracked(bool tracked) {
        using (var state = UnityEngine.InputSystem.LowLevel.StateEvent.From(head, out var ptr)) {
            UnityEngine.InputSystem.InputControlExtensions.WriteValueIntoEvent(head.isTracked, tracked ? 1f : 0f, ptr);
            UnityEngine.InputSystem.InputControlExtensions.WriteValueIntoEvent(head.trackingState, (int)(UnityEngine.XR.InputTrackingState.Position | UnityEngine.XR.InputTrackingState.Rotation), ptr);
            UnityEngine.InputSystem.InputControlExtensions.WriteValueIntoEvent(head.deviceRotation, Quaternion.identity, ptr);
            UnityEngine.InputSystem.InputControlExtensions.WriteValueIntoEvent(head.devicePosition, Vector3.zero, ptr);
            UnityEngine.InputSystem.LowLevel.InputState.Change(head, ptr);
        }
    }
    Tracked(true);
    var bird = new GameObject("IsolatedBird").transform;
    var visual = new GameObject("Visual").transform; visual.SetParent(bird, false);
    var baseline = new Vector3(.015f, .02f, -.03f); visual.localPosition = baseline;
    var origin = new GameObject("IsolatedOrigin").AddComponent<Unity.XR.CoreUtils.XROrigin>();
    var camera = new GameObject("IsolatedHMD").AddComponent<Camera>(); camera.transform.SetParent(origin.transform, false); origin.Camera = camera;
    var anchor = new GameObject("IsolatedAnchor").transform;
    var view = new GameObject("IsolatedView").AddComponent<BirdLife.Flight.VRViewpoint>();
    Set(view,"origin",origin); Set(view,"bird",bird); Set(view,"observationPoint",anchor); Set(view,"following",true);
    var posture = new GameObject("IsolatedPosture").AddComponent<BirdLife.Flight.QuestFlightPosture>();
    Set(posture,"viewpoint",view); Call(posture,"Awake");
    void Apply(float start = 0f, float blend = 1f) {
        Set(posture,"visualFrame",Time.frameCount); Set(posture,"frameStartOffset",start); Set(posture,"frameBlend",blend);
        Call(posture,"ApplyVisualAlignment");
    }
    // Production transform path: different bird/origin headings, translations and independent looking.
    foreach (float birdYaw in new[] {0f, 45f, 90f, 180f, 270f})
    foreach (float originYaw in new[] {0f, 90f, 225f})
    foreach (float lean in new[] {-.30f, -.15f, 0f, .15f, .30f}) {
        bird.SetPositionAndRotation(new Vector3(12f,3f,-8f), Quaternion.Euler(0f,birdYaw,0f));
        anchor.position = bird.TransformPoint(new Vector3(0f,.10f,.13f));
        origin.transform.SetPositionAndRotation(new Vector3(-4f,2f,7f),Quaternion.Euler(0f,originYaw,0f));
        camera.transform.position = anchor.position + bird.TransformVector(new Vector3(lean, .07f, -.08f));
        camera.transform.rotation = Quaternion.Euler(30f, originYaw + 73f, 12f);
        var headPosition = camera.transform.position; var rootPosition = bird.position; var rootRotation = bird.rotation;
        posture.InvalidateCalibration(); Apply();
        Near(visual.localPosition.x,baseline.x + Mathf.Clamp(lean,-.18f,.18f),"local compensation independent of calibration/yaw");
        Near(visual.localPosition.y,baseline.y,"no vertical correction"); Near(visual.localPosition.z,baseline.z,"no longitudinal correction");
        Near((camera.transform.position-headPosition).magnitude,0f,"camera untouched");
        Near((bird.position-rootPosition).magnitude,0f,"motor root untouched"); Near(Quaternion.Angle(bird.rotation,rootRotation),0f,"no heading command");
        Near(Quaternion.Angle(visual.localRotation,Quaternion.identity),0f,"visual never rotated");
    }
    results.Add("75 transform combinations: calibration invalid, independent head/origin/bird rotations, translated roots, +/- clamp, preserved Y/Z/rotation/camera/root");
    camera.transform.position = anchor.position + bird.right * .15f; Apply();
    camera.transform.rotation = Quaternion.Euler(75f, 323f, 20f); Apply(); Near(visual.localPosition.x, baseline.x+.15f,"head rotation alone");
    camera.transform.position = anchor.position; Apply(); Near(visual.localPosition.x,baseline.x,"neutral return after yaw");
    results.Add("Independent looking and neutral return do not retain an accumulated offset");
    camera.transform.position = anchor.position + bird.right*.15f; Apply(0f,.25f);
    Near(visual.localPosition.x,baseline.x+.0375f,"one smoothing step");
    Call(posture,"BeforeRender"); Near(visual.localPosition.x,baseline.x+.0375f,"no double smoothing");
    camera.transform.position = anchor.position + bird.right*.10f;
    Call(posture,"BeforeRender"); Near(visual.localPosition.x,baseline.x+.025f,"late pose uses same frame start/blend");
    results.Add("Repeated before-render callbacks do not compound smoothing and use the latest camera pose");
    Set(view,"perspective",BirdLife.Flight.VRViewpoint.Perspective.ThirdPerson); Apply(); Near((visual.localPosition-baseline).magnitude,0f,"third-person restore");
    Set(view,"perspective",BirdLife.Flight.VRViewpoint.Perspective.FirstPerson); Apply(); Near(visual.localPosition.x,baseline.x+.10f,"first-person return");
    Set(posture,"visualAlignmentEnabled",false); Apply(); Near((visual.localPosition-baseline).magnitude,0f,"feature disabled restore");
    Set(posture,"visualAlignmentEnabled",true); Set(view,"following",false); Apply(); Near((visual.localPosition-baseline).magnitude,0f,"suspend restore");
    Set(view,"following",true); Tracked(false); Apply(); Near(visual.localPosition.x,baseline.x,"lost tracking target");
    Tracked(true); posture.InvalidateCalibration(); Apply(); Near(visual.localPosition.x,baseline.x+.10f,"recovery without lean calibration");
    // Same origin placement APIs used by explicit X recenter, not an automatic camera correction.
    origin.MoveCameraToWorldLocation(anchor.position); Apply(); Near(visual.localPosition.x,baseline.x,"explicit recenter target");
    var resetDelta = new Vector3(30f,-2f,10f); bird.position += resetDelta; anchor.position += resetDelta; origin.transform.position += resetDelta;
    posture.InvalidateCalibration(); Apply(); Near(visual.localPosition.x,baseline.x,"shared reset translation");
    results.Add("Perspective/feature/suspend restore, tracking recovery, explicit recenter target and reset/restart translation hygiene");
    // Exercise the real follow rotation on the hierarchy, including the old failing sequence.
    Set(view,"turnFollowEnabled",true); Set(view,"immediateTurnFollow",true);
    Set(view,"turnFollowReady",true); Set(view,"turnFollowYawOffset",0f);
    // Negative control: the former leaned-camera pivot leaves a real neutral-return residual.
    origin.transform.rotation=Quaternion.identity;
    var oldNeutral=new Vector3(0f,1.6f,0f);
    origin.transform.position=anchor.position-oldNeutral;
    camera.transform.localPosition=oldNeutral+Vector3.right*.15f;
    origin.transform.RotateAround(camera.transform.position,Vector3.up,90f);
    camera.transform.localPosition=oldNeutral;
    Near((camera.transform.position-anchor.position).magnitude,Mathf.Sqrt(2f)*.15f,"former camera pivot reproduces 21.2cm artificial residual");
    results.Add("Negative control reproduces the former 21.2cm geometric residual after 15cm lean/90-degree yaw/neutral return");
    foreach (var mode in new[] {BirdLife.Flight.VRViewpoint.Perspective.FirstPerson, BirdLife.Flight.VRViewpoint.Perspective.ThirdPerson}) {
        Set(view,"perspective",mode); Set(view,"following",true); Set(view,"recoveringTurnFollow",false);
        bird.SetPositionAndRotation(new Vector3(7f,2f,-3f),Quaternion.identity);
        Call(view,"UpdateAnchor"); origin.transform.rotation=Quaternion.identity;
        var neutralLocal=new Vector3(0f,1.6f,0f);
        camera.transform.localPosition=neutralLocal; camera.transform.localRotation=Quaternion.identity;
        origin.transform.position=anchor.position-neutralLocal;
        for (int quarter=0; quarter<8; quarter++) {
            camera.transform.localPosition=neutralLocal+Vector3.right*.15f;
            for (int tick=1; tick<=60; tick++) {
                var beforeAnchor=anchor.position;
                bird.rotation=Quaternion.Euler(0f,quarter*90f+tick*1.5f,0f);
                Call(view,"UpdateAnchor"); origin.transform.position+=anchor.position-beforeAnchor;
                var trackedPosition=camera.transform.localPosition; var trackedRotation=camera.transform.localRotation;
                Call(view,"FollowBirdTurn",false,1f/60f); Apply();
                Near(Mathf.DeltaAngle(origin.transform.eulerAngles.y,bird.eulerAngles.y),0f,"immediate heading correspondence");
                Near((camera.transform.localPosition-trackedPosition).magnitude,0f,"tracked local position unchanged by yaw");
                Near(Quaternion.Angle(camera.transform.localRotation,trackedRotation),0f,"tracked local rotation unchanged by yaw");
                var error=bird.InverseTransformVector(camera.transform.position-anchor.position);
                Near(error.x,.15f,"lean preserved across real 90-degree follow");
                Near(error.z,0f,"no pivot-induced longitudinal drift");
                Near(visual.localPosition.x,baseline.x+(mode==BirdLife.Flight.VRViewpoint.Perspective.FirstPerson?.15f:0f),"perspective visual behavior during follow");
            }
            camera.transform.localPosition=neutralLocal; Apply();
            Near((camera.transform.position-anchor.position).magnitude,0f,"15cm lean -> 90deg -> neutral has no persistent drift");
            Near((visual.localPosition-baseline).magnitude,0f,"neutral mesh after repeated turns");
            camera.transform.localRotation=Quaternion.Euler(20f,63f,5f);
            var originalBirdHeading=bird.eulerAngles.y;
            Call(view,"FollowBirdTurn",false,1f/60f);
            Near(Mathf.DeltaAngle(bird.eulerAngles.y,originalBirdHeading),0f,"physical looking never steers bird");
        }
    }
    results.Add("Real anchor-pivot follow: both perspectives, 16 quarter-turns/960 steering ticks, 15cm lean -> 90deg -> neutral, no accumulated X/Z error or tracked-local-pose writes");
    // Restart/teleport yaw recovery is bounded even when normal follow is immediate.
    Set(view,"perspective",BirdLife.Flight.VRViewpoint.Perspective.FirstPerson);
    var oldAnchor=anchor.position;
    bird.position+=new Vector3(20f,0f,-10f); bird.rotation=Quaternion.Euler(0f,90f,0f);
    Call(view,"UpdateAnchor"); origin.transform.position+=anchor.position-oldAnchor;
    float beforeYaw=origin.transform.eulerAngles.y;
    Call(view,"FollowBirdTurn",true,.02f);
    if (Mathf.Abs(Mathf.DeltaAngle(beforeYaw,origin.transform.eulerAngles.y))>.5001f) throw new System.Exception("Restart yaw snapped instead of easing at 25deg/s."); checks++;
    for (int tick=0;tick<200;tick++) Call(view,"FollowBirdTurn",false,.02f);
    Near(Mathf.DeltaAngle(origin.transform.eulerAngles.y,90f),0f,"restart recovery converges");
    posture.InvalidateCalibration(); Apply();
    Near((camera.transform.position-anchor.position).magnitude,0f,"restart retains neutral geometry without lean calibration");
    var physicalPose=camera.transform.localRotation;
    Call(view,"SuspendView"); Set(view,"following",true);
    var trackingAnchor=anchor.position; bird.rotation=Quaternion.Euler(0f,180f,0f); Call(view,"UpdateAnchor"); origin.transform.position+=anchor.position-trackingAnchor;
    beforeYaw=origin.transform.eulerAngles.y; Call(view,"FollowBirdTurn",false,.02f);
    if (Mathf.Abs(Mathf.DeltaAngle(beforeYaw,origin.transform.eulerAngles.y))>.5001f) throw new System.Exception("Tracking recovery snapped."); checks++;
    for (int tick=0;tick<200;tick++) Call(view,"FollowBirdTurn",false,.02f);
    Near(Mathf.DeltaAngle(origin.transform.eulerAngles.y,180f),0f,"tracking recovery retains calibrated yaw reference");
    Near(Quaternion.Angle(camera.transform.localRotation,physicalPose),0f,"tracking recovery preserves physical head rotation");
    camera.transform.localRotation=Quaternion.identity;
    origin.MatchOriginUpCameraForward(Vector3.up,anchor.forward); origin.MoveCameraToWorldLocation(anchor.position);
    Set(view,"turnFollowYawOffset",Mathf.DeltaAngle(bird.eulerAngles.y,origin.transform.eulerAngles.y)); Set(view,"recoveringTurnFollow",false);
    Call(view,"FollowBirdTurn",false,.02f); Apply(); Near((camera.transform.position-anchor.position).magnitude,0f,"explicit recenter does not create follow residual");
    Set(view,"perspective",BirdLife.Flight.VRViewpoint.Perspective.ThirdPerson); Apply(); Near((visual.localPosition-baseline).magnitude,0f,"third-person after restart/recovery/recenter");
    Set(view,"perspective",BirdLife.Flight.VRViewpoint.Perspective.FirstPerson); Apply(); Near((visual.localPosition-baseline).magnitude,0f,"first-person after repeated switching");
    results.Add("Restart/discontinuity and suspend recovery are speed-limited, converge to preserved yaw reference, and retain explicit recenter/perspective geometry");
    // Exercise the unchanged production lean evaluator and joystick arbitration.
    Set(posture,"neutralPosition",Vector3.zero); Set(posture,"neutralRight",Vector3.right);
    float left=(float)Call(posture,"EvaluateLean",new Vector3(-.15f,0f,0f),.05f);
    Set(posture,"steering",0f);
    float right=(float)Call(posture,"EvaluateLean",new Vector3(.15f,0f,0f),.05f);
    if (!(left<0f && right>0f)) throw new System.Exception("Physical lateral lean must steer both directions."); checks++;
    Near((float)Call(posture,"EvaluateLean",Vector3.zero,.05f),0f,"neutral steering");
    var input=new GameObject("IsolatedQuestInput").AddComponent<BirdLife.Flight.QuestFlightInput>();
    Near((float)Call(input,"SelectSteering",0f,right),right,"lean steers with neutral stick");
    Near((float)Call(input,"SelectSteering",0f,left),left,"left lean needs no stick");
    Near((float)Call(input,"SelectSteering",1f,left),1f,"existing active-stick priority retained");
    results.Add("Existing lean left/right, neutral and joystick priority unchanged; no head rotation input added");
} finally {
    if (head != null && head.added) UnityEngine.InputSystem.InputSystem.RemoveDevice(head);
    UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene,true);
    if (original.IsValid() && original.isLoaded) UnityEngine.SceneManagement.SceneManager.SetActiveScene(original);
}
if (original.isDirty != originalDirty) throw new System.Exception("Source dirty state changed.");
return new {passed=checks, scenarios=results, sourceDirtyPreserved=original.isDirty==originalDirty, limitations="Editor simulated poses/reflection; no real TPD timing, X button, motor teleport, runtime lifecycle, comfort or physical headset claim"};
