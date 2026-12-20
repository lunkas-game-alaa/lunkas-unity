using UnityEngine;
namespace Lunkas {
 // Builds the first playable village slice procedurally until authored art replaces it.
 public class WorldBootstrap : MonoBehaviour {
  void Start(){
   var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);
   ground.name="GoldenSandVillage_Plaza"; ground.transform.localScale=new Vector3(12,1,12);
   for(int i=0;i<24;i++){ float a=i/24f*Mathf.PI*2f;
    var col=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
    col.name="TempleColumn"; col.transform.position=new Vector3(Mathf.Cos(a)*34f,5f,Mathf.Sin(a)*34f);
    col.transform.localScale=new Vector3(1.6f,10f,1.6f); }
   var pyr=GameObject.CreatePrimitive(PrimitiveType.Cube);
   pyr.name="PyramidSilhouette"; pyr.transform.position=new Vector3(-55,10,-70);
   pyr.transform.localScale=new Vector3(35,20,35); pyr.transform.rotation=Quaternion.Euler(0,45,0);
  }
 }
}
