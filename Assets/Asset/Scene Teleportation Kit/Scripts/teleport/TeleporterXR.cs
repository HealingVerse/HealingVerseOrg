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
            // 1. 스폰 포인트 찾기
            SpawnPoint spawnPoint = FindSpawnPoint(destSpawnName);
            if (spawnPoint != null)
            {
                // 2. PlayerMovementTeleport 기반으로 텔레포트
                XROrigin xrOrigin = teleportable.GetComponent<XROrigin>();
                if (xrOrigin != null)
                {
                    xrOrigin.MoveCameraToWorldLocation(spawnPoint.transform.position);
                }
                else
                {
                    // XR Origin이 아닐 경우 기본 transform.position 사용
                    teleportable.transform.position = spawnPoint.transform.position;
                }
            }
            else
            {
                Debug.LogError("[Teleporter] 지정된 SpawnPoint(" + destSpawnName + ")를 찾을 수 없음!");
            }

            // ✅ 기존 Teleportcontroller 신호 처리 부분 유지
            Teleportcontroller controller = FindObjectOfType<Teleportcontroller>();
            if (controller != null)
            {
                if (gameObject.name.Contains("1"))
                    controller.setIsTeleported1True();
                else
                    controller.setIsTeleported2True();
            }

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
