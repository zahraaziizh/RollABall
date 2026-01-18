using UnityEngine;
using UnityEngine.InputSystem;

public class AC_CameraController : MonoBehaviour
{
    public Transform player; //buat target kameranya
    public float followSpeed = 5f; //buat kecepatan mengikutinya
    public float rotateSpeed = 50f; //buat kecepatan rotasi manualnya

    private Vector3 offset = new Vector3(0, 5, -7); //posisi kamera relatif ke player

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
   void LateUpdate()
    {
        //ikuti posisi playernya
        Vector3 targetPos = player.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        //rotasi manual kamera pakai WASD
        float horizontal = Keyboard.current.dKey.isPressed ? 1f : (Keyboard.current.aKey.isPressed ? -1f : 0f);
        float vertical = Keyboard.current.wKey.isPressed ? 1f : (Keyboard.current.sKey.isPressed ? -1f : 0f);

        transform.Rotate(Vector3.up, horizontal * rotateSpeed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.right, -vertical * rotateSpeed * Time.deltaTime, Space.Self);
    }
}
