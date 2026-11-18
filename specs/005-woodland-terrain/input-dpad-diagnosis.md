# Diagnostic Gamepad/Dpad — 2026-11-18

**Update:** OpenXR 1.17.0 was subsequently authorized and installed. The diagnosis below records the earlier 1.16.1 state; verification of the fix is recorded at the end of this document.

Stare: diagnostic confirmat; nicio corecție aplicată. Unity 6000.3.25f1, Input System 1.20.0, OpenXR 1.16.1, target Editor Android. Testele nu includ APK sau dispozitiv Android/Quest.

## Cauză

Coliziune de nume între controlul standard `Dpad` (`UnityEngine.InputSystem.Controls.DpadControl`, derivat din Vector2Control) și dispozitivul OpenXR `DPad` (`UnityEngine.XR.OpenXR.Features.Interactions.DPadInteraction+DPad`, derivat din XRController). Input System folosește InternedString fără distincție între majuscule/minuscule. Inspecția efectivă `InputSystem.LoadLayout("Dpad")` returnează tipul OpenXR, `isDeviceLayout=true`, baza XRController. Înregistrarea standard este în InputManager.cs:2050; OpenXR DPadInteraction.cs:282–291 înregistrează typeof(DPad) fără nume distinct. Nu există RegisterLayout personalizat în codul proiectului.

OnScreenControl.SetupInputControl extrage Gamepad din binding și apelează InputSystem.AddDevice("Gamepad"). Construirea unui Gamepad include controlul intern dpad chiar dacă binding-ul cerut este leftStick sau un buton. InputDeviceBuilder încearcă să creeze acolo dispozitivul XR greșit și refuză un InputDevice copil. Excepția nu indică un binding touch către Dpad greșit.

## Controale și reproducere

| Obiect în ambele scene | Componentă | Control Path |
| --- | --- | --- |
| TouchFlightCanvas/Steering/Stick | OnScreenStick | `<Gamepad>/leftStick` |
| TouchFlightCanvas/Wingbeat | OnScreenButton | `<Gamepad>/buttonSouth` |
| TouchFlightCanvas/Reset | OnScreenButton | `<Gamepad>/buttonNorth` |
| TouchFlightCanvas/RestartMission | OnScreenButton | `<Gamepad>/buttonWest` |

Binding-urile Touch din Flight.inputactions corespund acestor căi. Referințele acțiunilor/UI, controalele și adaptoarele au fost comparate: 26 de blocuri MonoBehaviour relevante din scena originală sunt identice în candidat; inventarele Editor ale controalelor/adaptoarelor, inclusiv JSON serializat, enabled și activeInHierarchy, sunt identice. TouchFlightInput este enabled, KeyboardFlightInput disabled; canvasul touch este salvat inactiv și este activat de FoundationMode. InputActionManager XR este enabled pe VRRig inactiv; InputSystemUIInputModule este enabled pe FlightEventSystem inactiv înainte de selectarea modului. Niciuna dintre aceste stări nu a fost modificată/salvată.

Eroarea candidatului este capturată din testul precedent al aceleiași sesiuni Editor. În acest diagnostic am deschis originalul fără salvare, pornit Play și selectat temporar QuestStandalone apoi AndroidTouch prin FoundationMode.SelectMode. În FlightPrototype toate cele patru controale au devenit active/enabled și au `control == null`; aceeași excepție a fost capturată din nou, inclusiv stack trace. Lanțul relevant este FoundationMode.SelectMode:101 → GameObject.SetActive → OnScreenControl.SetupInputControl:142 → InputSystem.AddDevice:1386 → InputDeviceBuilder.InstantiateLayout. Activarea normală inițială folosește același SelectMode. Nu este o regresie de vegetație, Terrain sau referințe ale candidatului.

## Editor versus Android

OpenXRInput.cs:121–160 înregistrează layout-uri la inițializarea Editorului. OpenXRInteractionFeature.RegisterLayouts (289–337) înregistrează în ramura UNITY_EDITOR toate profilele disponibile, chiar dezactivate. DPadInteraction verifică dacă loaderul OpenXR este configurat pentru targetul selectat, nu enabled-ul propriei funcții. D-Pad Binding are deja `m_enabled: 0` atât pentru Android, cât și Standalone; simpla debifare a funcției nu corectează acest Editor.

Ramura player (!UNITY_EDITOR) înregistrează doar feature.enabled. Cu funcția D-Pad dezactivată, acest traseu de coliziune nu este așteptat în configurația actuală. Este o concluzie din cod/configurație, nu verificare Android: dacă D-Pad este activat ulterior într-un player OpenXR 1.16.1, coliziunea poate afecta și playerul la crearea Gamepad-ului. Nu se poate declara Android validat fără test fizic.

## Corecție propusă, neaplicată

Prefer actualizarea izolată a dependenței OpenXR de la 1.16.1 la versiunea stabilă 1.17.0 care conține remedierea producătorului, după autorizare separată și verificarea compatibilității Unity/pachetelor. Aceasta evită modificarea binding-urilor, scenelor, motorului și adaptoarelor. Unity a redenumit dispozitivul XR în XRDPad; raportul UUM-131166 indică remedierea din 1.17.0-pre.2, inclusă în release-ul 1.17.0. Nu au fost găsite binding-uri `<DPad>` în Assets; binding-urile `<Gamepad>` nu necesită schimbare.

Actualizarea trebuie evaluată într-un pas separat: păstrarea tuturor schimbărilor locale, compararea manifest/lock și a setărilor XR înainte/după, păstrarea valorilor curente de rendering/foveation, reproducere în ambele scene și test touch Android/Quest. Changelog-ul 1.17 include și schimbări de defaults, deci nu propun o actualizare oarbă. Nu propun actualizarea simultană a Input System sau a Editorului.

Dacă actualizarea nu este acceptabilă, alternativa temporară ar fi un workaround exclusiv Editor, condiționat de detectarea exactă a tipului greșit, care restabilește DpadControl după înregistrarea OpenXR și doar cât timp D-Pad XR nu este folosit. Ordinea inițializării/reînregistrărilor îl face mai fragil; nu este implementat sau validat aici. Nu edita Library/PackageCache și nu schimba toate binding-urile touch ca soluție la o coliziune din pachet.

Surse primare: [Unity UUM-131166](https://issuetracker.unity.com/issues/17744/connecting-a-controller-causes-a-could-not-create-a-device-error-when-xr-is-set-up-in-the-project), [OpenXR 1.17 changelog](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.17/changelog/CHANGELOG.html), plus sursele pachetelor locale instalate. Compatibilitatea efectivă a actualizării rămâne de verificat înainte de aplicare.

## Păstrare și limite

Play oprit; candidatul inițial redeschis curat. SHA-256 pentru toate cele 1.321 fișiere preexistente Assets/Packages/ProjectSettings: zero modificări. Au fost create numai acest raport și fișiere de diagnostic ignorate în local-notes/input-diagnosis; taskul SDD este actualizat separat. Nicio schimbare în scene, scripturi, actions, XR, profile sau pachete. Fără APK, commit sau push. Nu se pretinde validare de control fizic ori frame timing.

## Excepție și stack trace capturate

Mesajul însoțitor este `Could not create device with layout 'Gamepad' used in 'OnScreenStick' component`, respectiv OnScreenButton. Urmează captura completă a excepției din reproducerea pe scena originală (inclusiv infrastructura Pipeline care a declanșat selectarea temporară a modului).

```text
InvalidOperationException: Cannot instantiate device layout 'Dpad' as child of '/Gamepad'; devices must be added at root
UnityEngine.InputSystem.Layouts.InputDeviceBuilder.InstantiateLayout (UnityEngine.InputSystem.Layouts.InputControlLayout layout, UnityEngine.InputSystem.Utilities.InternedString variants, UnityEngine.InputSystem.Utilities.InternedString name, UnityEngine.InputSystem.InputControl parent) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Devices/InputDeviceBuilder.cs:249)
UnityEngine.InputSystem.Layouts.InputDeviceBuilder.InstantiateLayout (UnityEngine.InputSystem.Utilities.InternedString layout, UnityEngine.InputSystem.Utilities.InternedString variants, UnityEngine.InputSystem.Utilities.InternedString name, UnityEngine.InputSystem.InputControl parent) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Devices/InputDeviceBuilder.cs:121)
UnityEngine.InputSystem.Layouts.InputDeviceBuilder.AddChildControl (UnityEngine.InputSystem.Layouts.InputControlLayout layout, UnityEngine.InputSystem.Utilities.InternedString variants, UnityEngine.InputSystem.InputControl parent, System.Boolean& haveChildrenUsingStateFromOtherControls, UnityEngine.InputSystem.Layouts.InputControlLayout+ControlItem controlItem, System.Int32 childIndex, System.String nameOverride) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Devices/InputDeviceBuilder.cs:407)
UnityEngine.InputSystem.Layouts.InputDeviceBuilder.AddChildControls (UnityEngine.InputSystem.Layouts.InputControlLayout layout, UnityEngine.InputSystem.Utilities.InternedString variants, UnityEngine.InputSystem.InputControl parent, System.Boolean& haveChildrenUsingStateFromOtherControls) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Devices/InputDeviceBuilder.cs:345)
UnityEngine.InputSystem.Layouts.InputDeviceBuilder.InstantiateLayout (UnityEngine.InputSystem.Layouts.InputControlLayout layout, UnityEngine.InputSystem.Utilities.InternedString variants, UnityEngine.InputSystem.Utilities.InternedString name, UnityEngine.InputSystem.InputControl parent) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Devices/InputDeviceBuilder.cs:229)
UnityEngine.InputSystem.Layouts.InputDeviceBuilder.InstantiateLayout (UnityEngine.InputSystem.Utilities.InternedString layout, UnityEngine.InputSystem.Utilities.InternedString variants, UnityEngine.InputSystem.Utilities.InternedString name, UnityEngine.InputSystem.InputControl parent) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Devices/InputDeviceBuilder.cs:121)
UnityEngine.InputSystem.Layouts.InputDeviceBuilder.Setup (UnityEngine.InputSystem.Utilities.InternedString layout, UnityEngine.InputSystem.Utilities.InternedString variants, UnityEngine.InputSystem.Layouts.InputDeviceDescription deviceDescription) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Devices/InputDeviceBuilder.cs:52)
UnityEngine.InputSystem.InputDevice.Build[TDevice] (System.String layoutName, System.String layoutVariants, UnityEngine.InputSystem.Layouts.InputDeviceDescription deviceDescription, System.Boolean noPrecompiledLayouts) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Devices/InputDevice.cs:1017)
UnityEngine.InputSystem.InputManager.AddDevice (System.String layout, System.String name, UnityEngine.InputSystem.Utilities.InternedString variants) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/InputManager.cs:1351)
UnityEngine.InputSystem.InputSystem.AddDevice (System.String layout, System.String name, System.String variants) (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/InputSystem.cs:1386)
UnityEngine.InputSystem.OnScreen.OnScreenControl.SetupInputControl () (at ./Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Runtime/Plugins/OnScreen/OnScreenControl.cs:142)
UnityEngine.GameObject:SetActive(Boolean)
BirdLife.Foundation.FoundationMode:SelectMode(ModeId) (at Assets/Foundation/Runtime/FoundationMode.cs:101)
PipelineEvaluation.PipelineEval_acbca72f:Execute()
System.Reflection.MethodBase:Invoke(Object, Object[])
Unity.Pipeline.Compilation.EvalCodeCompiler:ExecuteCompiledAssembly(Assembly) (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/Compilation/EvalCodeCompiler.cs:190)
Unity.Pipeline.Compilation.EvalCodeCompiler:CompileAndExecuteOnMainThread(String, TimeSpan, Stopwatch) (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/Compilation/EvalCodeCompiler.cs:54)
Unity.Pipeline.Runtime.Commands.CodeEvalCommand:EvaluateSource(String, TimeSpan, String) (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/Commands/CodeEvalCommand.cs:97)
Unity.Pipeline.Runtime.Commands.CodeEvalCommand:Eval(String, Double) (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/Commands/CodeEvalCommand.cs:26)
System.Reflection.MethodBase:Invoke(Object, Object[])
Unity.Pipeline.Commands.DefaultCommandQueue:InvokeDirect(CommandContext, CommandInfo, Object[]) (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/CommandExecution/CommandQueue/DefaultCommandQueue.cs:487)
Unity.Pipeline.Commands.<>c__DisplayClass19_0:<Invoke>b__1() (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/CommandExecution/CommandQueue/DefaultCommandQueue.cs:409)
Unity.Pipeline.Threading.WorkItem`1:ExecuteCore() (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/Common/Dispatcher.cs:342)
Unity.Pipeline.Threading.WorkItem:Execute() (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/Common/Dispatcher.cs:285)
Unity.Pipeline.Threading.Dispatcher:ProcessWorkQueue(Int32) (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/Common/Dispatcher.cs:251)
Unity.Pipeline.Threading.Dispatcher:ProcessWorkQueue() (at ./Library/PackageCache/com.unity.pipeline@363b8bb9e91d/Runtime/Common/Dispatcher.cs:266)
UnityEditor.EditorApplication:Internal_CallUpdateFunctions()
```


## Actualizare autorizată și verificare — 2026-11-18

Unity Package Manager a rezolvat OpenXR 1.17.0. Pachetul declară Unity 2022.3 și dependențe minime Input System 1.6.3, XR Core Utils 2.3.0 și XR Management 4.4.0; proiectul rămâne pe Unity 6000.3.25f1, Input System 1.20.0 și XR Interaction Toolkit 3.3.2. Dintre pachetele rezolvate, numai OpenXR și-a schimbat versiunea (1.16.1 → 1.17.0). Compilarea Unity a reușit, fără indicator de eroare de compilare.

Unity a migrat automat Assets/XR/Settings/OpenXR Package Settings.asset: toate cele 41 obiecte serializate existente își păstrează identificatorii, profilele și stările enabled; cinci obiecte noi de pachet sunt dezactivate. Câmpul vechi MetaQuest m_foveatedRenderingApi a fost mutat în OpenXRSettings cu valoarea 0; FoveatedRenderingFeature rămâne dezactivat. Câmpurile noi sunt cele generate de pachet. XRGeneralSettings, profilele de build, acțiunile, scenele, URP și scripturile rămân identice cu amprentele inițiale. Copiile locale ale setărilor și fișierelor de pachete preexistente se află în local-notes/openxr-117.

După actualizare, LoadLayout("Dpad") returnează DpadControl, iar XRDPad returnează dispozitivul XR. În Play Mode, am selectat QuestStandalone apoi AndroidTouch în WoodlandHabitat_Playable și FlightPrototype: cele patru controale leftStick/buttonSouth/buttonNorth/buttonWest au fost active, rezolvate pe Gamepad și fără erori capturate în timpul comutării; fiecare mod a avut o cameră activă. Testul a rulat în Editor cu cadre în avans; nu verifică gesturi touch fizice sau tracking Quest. Consola păstrează intrări istorice dinaintea actualizării. Play a fost oprit fără salvarea scenelor.

Rămân de testat pe dispozitive: joystick, batere din aripi, reset și restart pe Android Touch; inițializare Quest 2, tracking/recentrare și butoanele controllerelor; misiunea completă și comportamentul după suspendare/reluare. Nu a fost construit APK; nu s-a făcut commit sau push.
