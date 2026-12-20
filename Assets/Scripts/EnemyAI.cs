using UnityEngine;
namespace Lunkas {
 public class EnemyAI : MonoBehaviour {
  public float detectRange=18f, attackRange=2.2f, speed=3.2f; public int damage=8;
  Transform player; float cooldown;
  void Start(){ var p=FindObjectOfType<PlayerController>(); if(p) player=p.transform; }
  void Update(){ if(!player) return; float d=Vector3.Distance(transform.position,player.position);
   if(d<detectRange && d>attackRange){ Vector3 dir=(player.position-transform.position); dir.y=0;
    transform.position+=dir.normalized*speed*Time.deltaTime;
    transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),8f*Time.deltaTime); }
   cooldown-=Time.deltaTime;
   if(d<=attackRange && cooldown<=0){ cooldown=1.4f; Debug.Log(name+" attacks for "+damage); } }
 }
}
