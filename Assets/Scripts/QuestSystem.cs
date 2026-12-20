using System.Collections.Generic; using UnityEngine;
namespace Lunkas {
 public class QuestSystem : MonoBehaviour {
  public class Quest{ public string title,objective; public int target,progress,gold,xp; public bool done=>progress>=target; }
  public List<Quest> quests=new(){
   new Quest{title="رمال مشتعلة",objective="دمر بقع النار",target=5,gold=150,xp=40},
   new Quest{title="قطعان مذعورة",objective="اقتل وحوش ابن آوى",target=4,gold=120,xp=35},
   new Quest{title="صياد الرمال",objective="اصطد العقارب",target=3,gold=350,xp=60}};
  public void AddProgress(int i,int n=1){ if(i<quests.Count) quests[i].progress=Mathf.Min(quests[i].target,quests[i].progress+n); }
 }
}
