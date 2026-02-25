using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Water : MonoBehaviour
{
    Material waterMat;
    float height;
    public float speed;
    public List<Transform> splashes = new List<Transform>();
    List<Material> splashMats = new List<Material>();

    // Start is called before the first frame update
    void Awake()
    {
        waterMat = GetComponent<MeshRenderer>().material;
        height = Random.Range(0f, 20f);

        for (int i = 0; i < splashes.Count; i++)
        {
            splashMats.Add(splashes[i].GetComponent<MeshRenderer>().material);
        }
    }

    // Update is called once per frame
    void Update()
    {
        height += Time.deltaTime * speed;
        waterMat.SetFloat("_Height", height);

        if (transform.parent.localPosition.y >= -0.3f)
        {
            float currentTransparency = waterMat.GetFloat("_Transparency");


            for (int i = 0; i < splashMats.Count; i++)
            {
                splashes[i].gameObject.SetActive(true);
                splashes[i].localScale = Vector3.one * Mathf.Lerp(50f, 100f, Mathf.Abs(((height * 10f + i * 0.15f) % 1f) - 0.5f) * 2f);
                splashes[i].rotation = Quaternion.Euler(0, (i % 2 ==0 ? 150f : -150f) * Time.deltaTime, 0) * splashes[i].rotation;
                splashMats[i].SetFloat("_Transparency", currentTransparency);
            }

        }
        if(transform.parent.localPosition.y <= -0.3f)
        {
            transform.parent.localPosition = new Vector3(transform.parent.localPosition.x, -0.3f, transform.parent.localPosition.z);
        }
    }
}
