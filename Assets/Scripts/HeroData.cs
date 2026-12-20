using UnityEngine;
namespace Lunkas {
 [CreateAssetMenu(menuName="Lunkas/Hero")]
 public class HeroData : ScriptableObject {
  public string heroName; public string title; public int str,intel,vit,agi,def;
  public string[] skills=new string[4];
 }
}
