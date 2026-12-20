using UnityEngine;
namespace Lunkas {
 public class PlayerController : MonoBehaviour {
  public float moveSpeed=6f, runMultiplier=1.7f, jumpForce=7f;
  CharacterController cc; Vector3 vel;
  void Awake(){ cc=GetComponent<CharacterController>(); }
  void Update(){
   float x=Input.GetAxisRaw("Horizontal"), z=Input.GetAxisRaw("Vertical");
   Vector3 move=Camera.main.transform.TransformDirection(new Vector3(x,0,z)); move.y=0; move.Normalize();
   float speed=moveSpeed*(Input.GetKey(KeyCode.LeftShift)?runMultiplier:1f);
   if(move.sqrMagnitude>0.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),12f*Time.deltaTime);
   if(cc.isGrounded){ vel.y=-2f; if(Input.GetButtonDown("Jump")) vel.y=jumpForce; }
   vel.y-=20f*Time.deltaTime;
   cc.Move((move*speed+vel)*Time.deltaTime);
  }
 }
}
