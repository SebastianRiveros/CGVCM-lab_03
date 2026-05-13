using UnityEngine;

public class CatMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;

    [Header("Cámara Orbital")]
    public Transform cameraTransform;
    public float mouseSensitivity = 200f;
    public float cameraDistance = 5f;
    public float cameraHeight = 2f;

    private float yaw = 0f;
    private float pitch = 20f;

    [Header("Salto")]
    public float jumpForce = 5f;

    [Header("Escala")]
    public float scaleSpeed = 1f;
    public float minScale = 0.5f;
    public float maxScale = 2f;

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start(){
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update() {
        Move();
        Jump();
        ScaleObject();
    }

    void LateUpdate() {
        CameraOrbit();
    }

    void Move() {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 forward = cameraTransform.forward; // frente de la camara
        Vector3 right = cameraTransform.right; // derecha de la camara
        forward.y = 0f; // limitar a xz
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        Vector3 moveDirection = forward * vertical + right * horizontal;
        transform.position += moveDirection.normalized * moveSpeed * Time.deltaTime; // mover
        if (horizontal != 0 || vertical != 0) { // se esta moviendo
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            targetRotation *= Quaternion.Euler(0, 90f, 0); // corregir modelo
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime // suavizar giro
            );
        }
    }

    void CameraOrbit() {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime; // rotacion en del mouse en x
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime; // rotacion en del mouse en y
        pitch = Mathf.Clamp(pitch, -20f, 80f); //limites en y
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = rotation * new Vector3(0f, cameraHeight, -cameraDistance); // rotacion
        cameraTransform.position = transform.position + offset; // posicion
        cameraTransform.LookAt(transform.position + Vector3.up * 1.5f);
    }

    void Jump(){
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void ScaleObject() {
        Vector3 scale = transform.localScale;
        // Grande
        if (Input.GetKey(KeyCode.E)) scale += Vector3.one * scaleSpeed * Time.deltaTime;
        // Pequeño
        if (Input.GetKey(KeyCode.Q)) scale -= Vector3.one * scaleSpeed * Time.deltaTime;
        // Limitar escala
        scale.x = Mathf.Clamp(scale.x, minScale, maxScale);
        scale.y = Mathf.Clamp(scale.y, minScale, maxScale);
        scale.z = Mathf.Clamp(scale.z, minScale, maxScale);
        transform.localScale = scale;
    }

    private void OnCollisionEnter(Collision collision) {
        isGrounded = true;
    }
}