using UnityEngine;
namespace Lunkas {
 public class CombatSystem : MonoBehaviour {
  public int comboStep; float lastHit; public float comboWindow=1.2f;
  public void BasicAttack(EnemyHealth enemy){
   if(Time.time-lastHit>comboWindow) comboStep=0;
   comboStep=(comboStep%4)+1; lastHit=Time.time;
   int[] dmg={12,14,18,28}; bool crit=Random.value<0.15f;
   int final=Mathf.RoundToInt(dmg[comboStep-1]*(crit?1.8f:1f));
   if(enemy) enemy.TakeDamage(final,crit);
   Debug.Log($"Combo {comboStep} damage {final} crit={crit}");
  }
 }
 public class EnemyHealth : MonoBehaviour {
  public int hp=100; public void TakeDamage(int d,bool crit){ hp-=d; if(hp<=0) Destroy(gameObject); }
 }
}
