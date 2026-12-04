using UnityEngine;

public class MapEnvironmentController : MonoBehaviour
{
    [Header("Map Grids (0: Meadow, 1: Desert, 2: Volcano)")]
    [SerializeField] private GameObject[] mapGrids;
    [SerializeField] private Camera targetCamera;

    /// <summary>
    /// Bật Grid riêng của Map được chọn và tắt các Map còn lại, đồng thời cập nhật màu nền Camera.
    /// </summary>
    public void ApplyEnvironment(MapDataSO mapData, int mapIndex)
    {
        if (mapGrids != null && mapGrids.Length > 0)
        {
            int activeIndex = Mathf.Clamp(mapIndex, 0, mapGrids.Length - 1);
            for (int i = 0; i < mapGrids.Length; i++)
            {
                if (mapGrids[i] != null)
                {
                    mapGrids[i].SetActive(i == activeIndex);
                }
            }
        }

        Camera cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam != null && mapData != null)
        {
            cam.backgroundColor = mapData.cameraBackgroundColor;
        }
    }
}
