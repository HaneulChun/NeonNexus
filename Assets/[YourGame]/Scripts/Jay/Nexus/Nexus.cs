// using FMODUnity;
// using UnityEngine;
// using UnityEngine.InputSystem;
// using UnityEngine.UI;
// using UnityEngine.VFX;
// using Slider = UnityEngine.UI.Slider;
//
// [RequireComponent(typeof(PlayerInput))]
// public class Nexus : MonoBehaviour
// {
//     [SerializeField] private CanvasGroup wrenchIcon;
//     [SerializeField] private CanvasGroup eIcon;
//     [SerializeField] private Image eIconBG;
//     
//     [SerializeField] Transform door;
//     [SerializeField] VisualEffect repairSparksVFX;
//     [SerializeField] VisualEffect[] cableSparksVFX;
//     // [SerializeField] public Slider uiProgressBar; // Reference to the Slider (progress bar)
//     [SerializeField] public CanvasGroup canvasGroup;
//     
//     // [Header("Interaction Settings")]
//     // [SerializeField] public Vector3 interactionPoint = Vector3.zero; // The customizable interaction point (relative to the PowerBox)
//     // [SerializeField] public float interactionDistance = 3f;  // Distance to interact with the elevator box
//     // [SerializeField] public float interactionTime = 5f;  // Time to fill the progress bar
//     
//     public float interactionTimer = 0f;
//     public float showDuration = 1f;
//     private bool isActivated = false;
//     private float lastUpdateTime = 100f;
//
//     [SerializeField] EventReference RepairSFX;
//     private FMOD.Studio.EventInstance repairSound;
//     [SerializeField] EventReference RepairCompleteSFX;
//
//     private Transform player;
//     // private RectTransform sliderRectTransform; // The RectTransform of the slider
//     private RectTransform eIconBGTransform; // The RectTransform of the slider
//
//     bool playerInRange;
//     private bool _inputSwitch = false;
//     private bool _switch = false;
//
//     void Start()
//     {
//         eIconBGTransform = eIconBG.GetComponent<RectTransform>(); // Get the RectTransform of the Slider
//         player = GameObject.FindWithTag("Player").transform;
//
//         foreach (VisualEffect vfx in cableSparksVFX)
//         {
//             vfx.SetBool("Powered", false);
//         }
//         repairSparksVFX.SetBool("Sparks", true);
//     }
//
//     void Update()
//     {
//         OnInteract();
//         if (player == null) return;
//
//         PositionAllAboveBox();
//
//         // The interaction point is now based on the interactionPoint variable
//         Vector3 interactionPosition = transform.position;
//
//         playerInRange = Vector3.Distance(player.position, interactionPosition);
//
//         if (_inputSwitch)
//         {
//             if (!isActivated && playerInRange && _switch)
//             {
//                 interactionTimer += Time.deltaTime;
//                 lastUpdateTime = Time.time;
//             }
//
//             if (!playerInRange)
//             {
//                 repairSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
//                 repairSound.release();
//             }
//         }
//
//         if (!isActivated && interactionTimer >= interactionTime)
//         {
//             ActivateBox();
//         }
//
//         float timeSinceUpdate = Mathf.Abs(Time.time - lastUpdateTime);
//         float eIconAlpha = timeSinceUpdate / showDuration;
//         eIconAlpha = 1f - Mathf.Clamp01(eIconAlpha);
//         canvasGroup.alpha = eIconAlpha;
//         wrenchIcon.alpha = playerInRange ? 0f : 1f;
//         
//         if (!playerInRange)
//         {
//             eIcon.alpha = 0f;
//             eIconBG.GetComponent<Image>().color = Color.clear;
//         }
//         else
//         {
//             eIcon.alpha = 1f;
//             eIconBG.GetComponent<Image>().color = Color.white;
//         }
//         
//         wrenchIcon.transform.localScale = Vector3.one * (1f + Mathf.Cos(Time.time * 4f) * 0.2f);
//
//         float fill = interactionTimer / interactionTime;
//         eIconBG.fillAmount = fill;
//
//         Debug.Log(fill);
//         
//         if (isActivated == true)
//         {
//             wrenchIcon.alpha = 0f;
//             eIcon.alpha = 0f;
//             eIconBG.GetComponent<Image>().color = Color.clear;
//             
//         }
//
//         if (interactionTimer > 0 && !isActivated)
//         {
//             open();
//         }
//
//         if (isActivated)
//         {
//             close();
//         }
//     }
//
//     private void open()
//     {
//         if (door.localRotation.eulerAngles.y < 130f)
//         {
//             door.Rotate(new Vector3(0f, 100f, 0f) * Time.deltaTime);
//         };
//     }
//
//     private void close()
//     {
//         if (door.localRotation.eulerAngles.y > 2f)
//         {
//             door.Rotate(new Vector3(0f, -100f, 0f) * Time.deltaTime);
//
//             foreach (VisualEffect vfx in cableSparksVFX)
//             {
//                 vfx.SetBool("Powered", true);
//             }
//         }
//     }
//
//     private void OnInteract()
//     {
//         if (Input.GetKey(KeyCode.E))
//         {
//             _inputSwitch = !_inputSwitch;
//
//             if (isActivated || !playerInRange)
//             {
//                 return;
//             }
//
//             if (_inputSwitch == true)
//             {
//                 if (!repairSound.isValid())
//                 {
//                     repairSound = RuntimeManager.CreateInstance(RepairSFX);
//                     repairSound.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position));
//                     repairSound.start();
//                     _switch = true;
//                 }
//             }
//             else
//             {
//                 repairSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
//                 repairSound.release();
//                 _switch = false;
//             }
//         }
//         else if (Input.GetKeyUp(KeyCode.E))
//         {}
//     }
//
//     private void ActivateBox()
//     {
//         repairSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
//         repairSound.release();
//         Debug.Log("end sound");
//
//         if (!RepairCompleteSFX.IsNull) RuntimeManager.PlayOneShot(RepairCompleteSFX, transform.position);
//
//         isActivated = true;
//
//         foreach (VisualEffect vfx in cableSparksVFX)
//         {
//             vfx.SetBool("Powered", true);
//         }
//
//         repairSparksVFX.SetBool("Sparks", false);
//
//         GameManager.Instance.ActivateElevatorBox();  // Notify the GameManager that a box has been activated
//     }
//
//     // Convert the ElevatorBox world position to screen space for UI elements
//     private void PositionAllAboveBox()
//     {
//         Vector3 worldPosition = transform.position + interactionPoint; // Apply the interaction offset
//         Vector3 offset = Vector3.up * 2f; // Adjust height for icons
//         Vector3 iconWorldPosition = worldPosition + offset;
//
//         Vector3 screenPosition = Camera.main.WorldToScreenPoint(iconWorldPosition);
//
//         if (screenPosition.z > 0) // This checks if the icon is in front of the camera
//         {
//             wrenchIcon.transform.position = screenPosition;
//             eIcon.transform.position = screenPosition;
//
//             eIconBG.transform.position = screenPosition;
//         }
//         else
//         {
//             wrenchIcon.alpha = 0f;
//             eIcon.alpha = 0f;
//             eIconBG.GetComponent<Image>().color = Color.clear;
//         }
//     }
//
//     #if UNITY_EDITOR
//     // Display sphere in the editor to visualize the interaction range
//     private void OnDrawGizmos()
//     {
//         Gizmos.color = Color.green;
//         Vector3 interactionPosition = transform.position + interactionPoint;
//         Gizmos.DrawWireSphere(interactionPosition, interactionDistance); // Show interaction range
//     }
//     #endif
// }