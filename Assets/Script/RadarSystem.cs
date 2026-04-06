using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class RadarSystem : MonoBehaviour
{
    public Transform player;
    public RectTransform radarUI;
    public GameObject dotPrefab;

    public float radarRange = 4000f;

    private List<GameObject> dots = new List<GameObject>();

    void Update()
    {
        UpdateRadar();
    }

    void UpdateRadar()
    {
        // xoá dot cũ
        foreach (var d in dots)
            Destroy(d);

        dots.Clear();

        GameObject[] asteroids = GameObject.FindGameObjectsWithTag("Asteroid");

        foreach (var ast in asteroids)
        {
            Vector3 dir = ast.transform.position - player.position;

            // bỏ trục Y (top-down)
            dir.y = 0;

            float distance = dir.magnitude;
            if (distance > radarRange) continue;

            // 👉 CHUẨN HOÁ vị trí
            Vector2 radarPos = new Vector2(dir.x, dir.z) / radarRange;

            // 👉 XOAY THEO HƯỚNG TÀU
            float angle = -player.eulerAngles.y * Mathf.Deg2Rad;

            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            float x = radarPos.x * cos - radarPos.y * sin;
            float y = radarPos.x * sin + radarPos.y * cos;

            radarPos = new Vector2(x, y);

            // scale theo UI
            radarPos *= radarUI.sizeDelta / 2;

            GameObject dot = Instantiate(dotPrefab, radarUI);
            dot.GetComponent<RectTransform>().anchoredPosition = radarPos;

            dots.Add(dot);
        }
    }
}