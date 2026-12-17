using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem.OSX;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] float sensitivity = 300f;
    [SerializeField] float minPitch = -80f;
    [SerializeField] float maxPitch = 80f;

    private float _pitch;
    private float _yaw;
    [SerializeField] Transform camera;
    Rigidbody rb;
    [SerializeField] float speed;
    [SerializeField] float runspeed;
    [SerializeField] float jumpforce;
    [SerializeField] Transform decorationsocket;
    [SerializeField] Slider staminaslider;
    [SerializeField] minigame mg;
    [SerializeField] GameObject minigamecheckbutton;
    private bool forceshiftrelease;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        _yaw += mouseX;
        _pitch = Mathf.Clamp(_pitch - mouseY, minPitch, maxPitch);

        transform.localRotation = Quaternion.Euler(0f, _yaw, 0f);
        camera.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

        Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        if (movement.magnitude > 0)
        {
            movement.Normalize();
            if (Input.GetKey(KeyCode.LeftShift))
            {
                if (staminaslider.value <= 0)
                {
                    forceshiftrelease = true;
                }
                if (!forceshiftrelease)
                {
                    movement *= runspeed;
                    staminaslider.value -= Time.deltaTime;
                }
                else 
                {
                    movement*=speed;
                    staminaslider.value += Time.deltaTime/2;
                }
            }
            else
            {
                forceshiftrelease = false;
                movement*=speed;
                staminaslider.value += Time.deltaTime/2;
            }
        }
        movement = transform.localRotation * movement;
        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.linearVelocity.y) < 0.001f)
        {
            rb.AddForce(Vector3.up * jumpforce);
        }
        if(Input.GetKeyDown(KeyCode.E))
        {
            RaycastHit hit;
            if (Physics.Raycast(camera.position + camera.forward * 0.26f, camera.forward, out hit, 3f))
            {
                if (hit.collider.gameObject.tag == "decoration" && decorationsocket.childCount == 0 && hit.collider.gameObject.name != "placed")
                {
                    hit.collider.transform.SetParent(decorationsocket);
                    hit.collider.transform.localPosition = Vector3.zero;
                    hit.collider.transform.localRotation = Quaternion.identity;
                }
                if (hit.collider.gameObject.tag == "placement" && decorationsocket.childCount > 0)
                {
                    Transform decoration = decorationsocket.GetChild(0);
                    decoration.SetParent(hit.collider.transform.parent);
                    decoration.gameObject.name = "placed";
                    decoration.localPosition = hit.collider.transform.localPosition;
                    decoration.localRotation = hit.collider.transform.localRotation;
                    Destroy(hit.collider.gameObject);
                    mg.activedecoration = decoration.GetComponent<decoration>();
                    mg.startgame();
                    mg.gameObject.SetActive(true);
                    gameObject.SetActive(false);
                    Cursor.lockState = CursorLockMode.None;
                    minigamecheckbutton.SetActive(true);
                }
                if (hit.collider.GetComponent<TimeBuff>()!=null)
                {
                    hit.collider.GetComponent<TimeBuff>().Use();
                }
            }
        }
    }
}