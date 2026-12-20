using UnityEngine;
namespace Lunkas {
 public static class AutoBootstrap {
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  static void Boot(){
   if(Object.FindObjectOfType<PlayerController>()) return;
   var world=new GameObject("LunkasWorld"); world.AddComponent<WorldBootstrap>();
   var player=GameObject.CreatePrimitive(PrimitiveType.Capsule); player.name="Player";
   player.transform.position=new Vector3(0,1,0);
   player.AddComponent<CharacterController>(); player.AddComponent<PlayerController>(); player.AddComponent<CombatSystem>();
   var cam=Camera.main; if(!cam){ var c=new GameObject("Main Camera"); cam=c.AddComponent<Camera>(); c.tag="MainCamera"; }
   var mmo=cam.gameObject.AddComponent<MMOCamera>(); mmo.target=player.transform;
   var sun=new GameObject("Sun"); var light=sun.AddComponent<Light>(); light.type=LightType.Directional;
   sun.transform.rotation=Quaternion.Euler(50,-30,0);
   Debug.Log("Lunkas auto bootstrap ready: WASD move, Shift run, Space jump");
  }
 }
}
