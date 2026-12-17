using UnityEngine;

public class Player : MonoBehaviour
{
    //public float moveSpeed = 7f; //public makes it accessible from unity's editor (in the Player object) so it can be modified while playing
    //Note: but that's not a good idea because any class can change it, perhaps, unknowingly.
    [SerializeField] private float moveSpeed = 7f; //[SerializeField] means it's still private but, now, also, appears in the editor ie is ONLY editable by this class and the editor ie the best of both worlds


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

    }

    // Update is called once per frame
    private void Update()
    {
        Vector2 inputVector = new(0, 0);

        if (Input.GetKey(KeyCode.W)) //GetKey for continuous read (true for as long as the key's held down). GetKeyDown for one-time read (eg for a jump).
            inputVector.y = +1;
        if (Input.GetKey(KeyCode.S))
            inputVector.y = -1;
        if (Input.GetKey(KeyCode.A))
            inputVector.x = -1;
        if (Input.GetKey(KeyCode.D))
            inputVector.x = +1;

        inputVector = inputVector.normalized; //normalise diagonal movement (from 1:1 to 0.71:0.71)

        //transform.position += inputVector; //error as trying to assign a Vector2 to a Vector3.
        //transform.position += (Vector3)inputVector; //movement along the x and y axis
        Vector3 moveDir = new(inputVector.x, 0f, inputVector.y); //move the y axis to the z axis
        //transform.position += moveDir;
        //transform.position += moveDir * Time.deltaTime; //make allowance for the frame rate
        transform.position += moveDir * Time.deltaTime * moveSpeed; //...but it's a bit slow so adding a multiplier

        //rotate Player accordingly
        //transform.rotation //cm confused working with Quaternion
        //or
        //transform.eulerAngles
        //or
        //transform.LookAt (async point in front of the object)
        //so instead uses...
        if (moveDir != Vector3.zero) //chatgpt gave this to me as my player's, initially, facing backwards
        {
            //transform.forward = moveDir; //if jerky...
            //transform.forward = Vector3.Lerp //movement with interpolation

            float rotationSpeed = 9f; //increase the rotation speed
            //transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime); //movement with spherical interpolation
            transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotationSpeed); //(as above) with normalised rotation
        }
        
        //Debug.Log(inputVector);
        //Debug.Log(Time.deltaTime);
    }
}
