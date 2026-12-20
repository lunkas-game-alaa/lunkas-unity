using UnityEngine;
namespace Lunkas {
 public class MMOCamera : MonoBehaviour {
  public Transform target; public Vector3 offset=new Vector3(0,18,-16); public float smooth=6f;
  void LateUpdate(){ if(!target) return; Vector3 want=target.position+offset;
   transform.position=Vector3.Lerp(transform.position,want,smooth*Time.deltaTime);
   transform.LookAt(target.position+Vector3.up*1.5f); }
 }
}
