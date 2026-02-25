using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using TMPro;

public class Section : MonoBehaviour
{
    public List<Transform> upperPipes = new List<Transform>();
    public List<Transform> lowerPipes = new List<Transform>();


    List<Material> pipeMaterialsMid = new List<Material>();
    List<Material> pipeMaterialsFront = new List<Material>();

    public List<MeshRenderer> pipesMid = new List<MeshRenderer>();
    public List<MeshRenderer> pipesFront = new List<MeshRenderer>();

    //[Range(0f, 1f)] public float pipeTransparency;
    public AnimationCurve pipeFadeCurve;
    public float fadeDist;
    public float fadeDistStart;

    public bool isScored;

    public Transform berry;
    public int berryValue;

    public bool isEaten;

    public AnimationCurve berryLightCurve;
    public AnimationCurve berryTextPosCurve;
    public AnimationCurve berryTextScaleCurve;

    GameObject berryObj;
    Light berryLight;
    GameObject berryParticles;

    public TextMeshProUGUI berryPointTMP;

    int currentPos;
    int tmpCurrentPos;

    public List<GameObject> waters = new List<GameObject>();
    public List<Material> waterMats = new List<Material>();

    public float waterStartDist;

    public GameObject eyes;
    public GameObject pipeHeadersLow;
    public GameObject pipeHeadersHigh;
    public GameObject sidePipe;

    private void Awake()
    {
        isScored = true;

        for (int i = 0; i < pipesMid.Count; i++)
        {
            pipeMaterialsMid.Add(pipesMid[i].material);
            pipeMaterialsFront.Add(pipesFront[i].material);
        }
    }

    private void Update()
    {
        if (berry != null && !isEaten)
        {
            berry.rotation = Quaternion.Euler(new Vector3(0, Time.deltaTime * 25f, 0)) * berry.rotation;
        }

        if (transform.position.z < waterStartDist)
        {

            for (int i = 0; i < waters.Count; i++)
            {
                if (waters[i].transform.localPosition.y < -0.3f)
                {
                    waters[i].transform.localPosition = waters[i].transform.localPosition + Vector3.up * Time.deltaTime * 35f;
                }
            }
        }

        if (transform.position.z < fadeDistStart)
        {
            float currentTransparency = pipeFadeCurve.Evaluate(1 - Mathf.Abs((transform.position.z - fadeDistStart + fadeDist) / (fadeDist)));

            int tempPos;
            if (transform.position.z < -fadeDist)
            {
                tempPos = tmpCurrentPos;
            }
            else
            {
                tempPos = currentPos;
            }

            for (int i = 0; i < pipeMaterialsMid.Count; i++)
            {
                if (tempPos < 1)
                {
                    pipeMaterialsFront[i].SetFloat("_Transparency", currentTransparency);
                    pipeMaterialsMid[i].SetFloat("_Transparency", currentTransparency);
                }
                else if (tempPos < 2)
                {
                    pipeMaterialsFront[i].SetFloat("_Transparency", currentTransparency);
                    pipeMaterialsMid[i].SetFloat("_Transparency", 1f);
                }
                else
                {
                    pipeMaterialsFront[i].SetFloat("_Transparency", 1f);
                    pipeMaterialsMid[i].SetFloat("_Transparency", 1f);
                }
            }

            for (int i = 0; i < waters.Count; i++)
            {
                if (tempPos < -1 + waters[i].transform.position.x * 0.5f)
                {
                    waterMats[i].SetFloat("_Transparency", (currentTransparency * currentTransparency) * 0.85f);
                }
                else
                {
                    waterMats[i].SetFloat("_Transparency", 0.85f);
                }
            }

            if (transform.position.z >= - fadeDist)
            {
                tmpCurrentPos = currentPos;
            }
        }
    }

    public void UpdatePipeMaterials(int lanePos)
    {
        currentPos = lanePos;
    }

    public async void EatBerry()
    {
        float berryTimer;
        if (berry != null)
        {
            isEaten = true;
            berryObj = berry.GetChild(0).gameObject;
            berryLight = berry.GetChild(1).GetComponent<Light>();
            berryParticles = berry.GetChild(2).gameObject;

            berryPointTMP.text = "+" + berryValue.ToString();
            berryPointTMP.transform.parent.position = berry.position;
            berryPointTMP.gameObject.SetActive(true);
            berryPointTMP.transform.parent.SetParent(transform);
            berryPointTMP.transform.parent.localScale = Vector3.one;

            berryTimer = 0;
            berryObj.SetActive(false);
            berryParticles.SetActive(true);

            while (berryTimer < 1f)
            {
                berryLight.intensity = berryLightCurve.Evaluate(berryTimer);

                berryPointTMP.transform.parent.position = new Vector3(berryPointTMP.transform.parent.position.x, berry.position.y + berryTextPosCurve.Evaluate(berryTimer) * 0.6f, berryPointTMP.transform.parent.position.z);
                berryPointTMP.transform.parent.localScale = Vector3.one * berryTextScaleCurve.Evaluate(berryTimer);


                berryTimer += Time.deltaTime;
                await Task.Yield();
            }

            berryPointTMP.gameObject.SetActive(false);

            Destroy(berry.gameObject);
            berry = null;
            berryObj = null;
            berryLight = null;
            berryParticles = null;
            isEaten = false;
        }
    }

}
