using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.XR.CoreUtils;

namespace Scene_Teleportation_Kit.Scripts.teleport
{
    public class TeleporterXR : MonoBehaviour {
        public Object destinationScene;
        public string destSpawnName;

        void OnTriggerEnter(Collider collider) {
            Debug.Log("[Teleporter] Trigger entered by: " + collider.name);
            Teleportable teleportable = collider.GetComponent<Teleportable>();
            if (teleportable != null) {
                OnEnter(teleportable);
            }
        }

        public void OnEnter(Teleportable teleportable) {
            if (!teleportable.canTeleport) {
                return;
            }
            teleportable.canTeleport = false;

            if (SceneManager.GetActiveScene().name == destinationScene.name) {
                Teleport(teleportable);
            } else {
                StartCoroutine(TeleportToNewScene(destinationScene.name, teleportable));
            }
        }

        private IEnumerator TeleportToNewScene(string sceneName, Teleportable teleportable) {
            Scene currentScene = SceneManager.GetActiveScene();
            AsyncOperation newSceneAsyncLoad = SceneManager.LoadSceneAsync(destinationScene.name, LoadSceneMode.Additive);

            while (!newSceneAsyncLoad.isDone) {
                yield return null;
            }

            SceneManager.MoveGameObjectToScene(teleportable.gameObject, SceneManager.GetSceneByName(sceneName));
            Teleport(teleportable);

            SceneManager.UnloadSceneAsync(currentScene);
        }

        private void Teleport(Teleportable teleportable)
        {
            // 1. SpawnPoint 찾기
            SpawnPoint spawnPoint = FindSpawnPoint(destSpawnName);
            if (spawnPoint == null)
            {
                Debug.LogError("[TeleporterXR] SpawnPoint(" + destSpawnName + ") 찾을 수 없음!");
                return;
            }

            // 2. XR Origin 가져오기
            XROrigin xrOrigin = teleportable.GetComponent<XROrigin>();
            if (xrOrigin != null)
            {
                // ✅ (a) 카메라 오프셋 계산
                Vector3 cameraOffset = xrOrigin.Camera.transform.position - xrOrigin.transform.position;

                // ✅ (b) SpawnPoint에서 offset을 빼서 새로운 XR Origin 위치 계산
                Vector3 newOriginPos = spawnPoint.transform.position - cameraOffset;

                // ✅ (c) XR Origin을 새 위치로 이동
                xrOrigin.MoveCameraToWorldLocation(newOriginPos);

                Debug.Log("[DEBUG] XR Origin Teleported → " + newOriginPos);
            }
            else
            {
                // XR Origin이 아닐 경우 transform.position으로 이동
                teleportable.transform.position = spawnPoint.transform.position;
            }

            // 3. TeleportController 신호 유지
            Teleportcontroller controller = FindObjectOfType<Teleportcontroller>();
            if (controller != null)
            {
                if (gameObject.name.Contains("1"))
                    controller.setIsTeleported1True();
                else
                    controller.setIsTeleported2True();
            }

            // 4. 텔레포트 가능 상태 복구
            teleportable.canTeleport = true;
        }


        private SpawnPoint FindSpawnPoint(string spawnName) {
            SpawnPoint[] spawnPoints = FindObjectsOfType<SpawnPoint>();
            foreach (SpawnPoint spawn in spawnPoints) {
                SpawnPoint spawnPoint = spawn.GetComponent<SpawnPoint>();
                if (spawnPoint.spawnName == spawnName) {
                    return spawnPoint;
                }
            }
            return null;
        }
    }
}
