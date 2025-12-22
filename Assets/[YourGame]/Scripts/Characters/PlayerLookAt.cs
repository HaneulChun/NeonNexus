using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using TMPro;

public class PlayerLookAt : MonoBehaviour
{
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private GameObject _stun;
    [SerializeField] private float _stunWidth = 0.6f;
    [SerializeField] private float _stunLength = 2.2f;
    [SerializeField] private float _stunDuration = 1;
    [SerializeField] private float _stunCoolDown = 2;
    [SerializeField] EventReference AttackSFX;
    [SerializeField] private Image _stunGun_Img;
    [SerializeField] private TextMeshProUGUI _stunGun_num;
    [SerializeField] private CanvasGroup _stunGun_offCD;
    [SerializeField] private CanvasGroup _stunGun_offCDShine;
    [SerializeField] EventReference stunChargeMix;
    [SerializeField] private Image _fadeInImage;  // The image that fades in first
    [SerializeField] private Image _fadeOutImage; // The image that fades out and spins

    private Vector3 hitPoint;
    private float _stunHitBoxTimer = 0.1f;
    private bool _stunUsed = false;
    private float _stunOnCoolDown;
    private Stun Stun;

    private Rigidbody _rb;
    private PlayerMovement playerMovement;

    public void Start()
    {
        _stunGun_Img = GameObject.Find("stunGun_Img").GetComponent<Image>();
        _stunGun_num = GameObject.Find("stunGun_num").GetComponent<TextMeshProUGUI>();
        playerMovement = GetComponentInParent<PlayerMovement>();
        _rb = GetComponent<Rigidbody>();
        _stunOnCoolDown = _stunCoolDown;
        Stun = _stun.GetComponent<Stun>();
        Stun.stun = _stunDuration;

        // Set images to be invisible initially
        SetImageAlpha(_fadeInImage, 0f);
        SetImageAlpha(_fadeOutImage, 0f);
    }

    private float previousFillAmount = 1f; // Track previous fill amount

    private void Update()
    {
        if (playerMovement._canMove == false) return;

        // Update the fill amount based on the cooldown
        _stunGun_Img.fillAmount = 1 - (_stunOnCoolDown / _stunCoolDown);
        _stunGun_num.text = (Mathf.Round(_stunOnCoolDown * 100) / 100).ToString();

        if (_stunOnCoolDown == _stunCoolDown)
        {
            _stunGun_Img.fillAmount = 1;
            _stunGun_num.text = "";
        }

        // Play sound effect when the fill amount hits 0.8
        if (_stunGun_Img.fillAmount >= 0.8f && previousFillAmount < 0.8f)
        {
            if (!stunChargeMix.IsNull) RuntimeManager.PlayOneShot(stunChargeMix, transform.position);
        }

        previousFillAmount = _stunGun_Img.fillAmount; // Update previous fill amount

        if (_stunUsed == true)
        {
            _stunOnCoolDown -= Time.deltaTime;
            if (_stunOnCoolDown <= 0)
            {
                _stunUsed = false;
                _stunOnCoolDown = _stunCoolDown;

                // Do not play the sound effect here, as it's already handled at 0.8
                StartCoroutine(PlayFadeEffect());
            }
        }

        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;

        if (Physics.Raycast(mouseRay, out hitInfo, Mathf.Infinity, _groundMask))
        {
            hitPoint = hitInfo.point;
        }

        // Calculate what direction the player will look at
        Vector3 direction = hitPoint - transform.position;
        direction.y = 0; // Don't look up or down
        transform.forward = direction; // Look forward
    }



    public void OnStun()
    {
        if (playerMovement._canMove == false) return;

        if (_stunUsed == false)
        {
            if (!AttackSFX.IsNull) RuntimeManager.PlayOneShot(AttackSFX, transform.position);

            Vector3 offSet = transform.forward * (_stunLength * 0.5f);
            Vector3 spawnPosition = transform.position + offSet;

            GameObject clone = (GameObject)Instantiate(_stun, spawnPosition, transform.rotation);
            clone.transform.localScale = new Vector3(_stunWidth, clone.transform.localScale.x, _stunLength);
            clone.transform.forward = transform.forward;

            Destroy(clone, _stunHitBoxTimer);

            _stunUsed = true;
        }
    }

    // Helper method to set image alpha
    private void SetImageAlpha(Image image, float alpha)
    {
        Color tempColor = image.color;
        tempColor.a = alpha;
        image.color = tempColor;
    }

    // Coroutine for fade effect with spinning second image
    private IEnumerator PlayFadeEffect()
    {
        // Fade in the first image quickly
        SetImageAlpha(_fadeInImage, 1f);
        yield return new WaitForSeconds(0.2f); // Image stays visible for a short time
        SetImageAlpha(_fadeInImage, 0f); // Fade out the first image

        // Fade in the second image and start spinning
        SetImageAlpha(_fadeOutImage, 1f);
        float rotationSpeed = 200f; // Adjust the speed of rotation (degrees per second)

        // Rotate and fade out the second image
        float fadeOutTime = 0.4f; // The time it will take to fade out
        float elapsedTime = 0f;

        while (elapsedTime < fadeOutTime)
        {
            // Rotate the image
            _fadeOutImage.transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

            // Fade out
            SetImageAlpha(_fadeOutImage, Mathf.Lerp(1f, 0f, elapsedTime / fadeOutTime));

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the second image is fully faded out
        SetImageAlpha(_fadeOutImage, 0f);
    }
}