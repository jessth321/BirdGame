using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SectionManager : MonoBehaviour
{
    public List<Section> sections = new List<Section>();
    public float speed;
    public float pipeGap;

    public Player player;

    [HideInInspector] public int score = 0;
    [HideInInspector] public int scoreRaw = 0;
    [HideInInspector] public int scoreBerry = 0;
    public TextMeshProUGUI tmpScore;
    public TextMeshProUGUI tmpHighScore;

    public GameObject berryPrefab;
    [Range(0f, 1f)] public float berrySpawnChance;
    public GameObject berryBluePrefab;
    [Range(0f, 1f)] public float berryBlueSpawnChance;
    [Range(0f, 1f)] public float waterSpawnChance;
    [Range(0f, 1f)] public float extraPipeChance;
    [Range(0f, 1f)] public float eyeSpawnChance;

    float berrySpawnMod;
    float berryBlueSpawnMod;

    public GameObject waterPrefab1;
    public GameObject waterPrefab2;
    public GameObject waterPrefab3;

    public int scoreWaterStart;

    void Start()
    {

        for (int i = 2; i < sections.Count; i++)
        {
            RandomizeSection(i);

            sections[i].isScored = false;
        }

        tmpScore.text = score.ToString();
        tmpHighScore.text = player.highScore.ToString();
    }

    void Update()
    {

        if (player.isDead)
        {
            if ((speed < Time.deltaTime * 5f && speed > -Time.deltaTime * 5f))
            {
                speed = 0f;
            }

            if (!Mathf.Approximately(speed, 0f))
            {
                if (speed > 0)
                {
                    transform.position += Vector3.forward * speed * Time.deltaTime;
                    if (player.transform.position.y < 0.1f)
                    {
                        speed -= Time.deltaTime * 8f;
                    }
                    else
                    {
                        speed -= Time.deltaTime * 0.5f;
                    }
                }
                else
                {
                    transform.position += Vector3.forward * speed * Time.deltaTime;
                    if (player.transform.position.y < 0.1f)
                    {
                        speed += Time.deltaTime * 8f;
                    }
                    else
                    {
                        speed += Time.deltaTime * 0.5f;
                    }
                }

                for (int i = 0; i < sections.Count; i++)
                {
                    if (sections[i].isScored == false && sections[i].transform.position.z < -3)
                    {
                        score += 1;
                        scoreRaw += 1;
                        player.UpdateHighScore(score, scoreRaw);
                        tmpHighScore.text = player.highScore.ToString();

                        tmpScore.text = score.ToString();

                        sections[i].isScored = true;
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < sections.Count; i++)
            {
                sections[i].transform.position += Vector3.back * speed * Time.deltaTime;

                if (sections[i].isScored == false && sections[i].transform.position.z < -3)
                {
                    score += 1;
                    scoreRaw += 1;

                    player.UpdateHighScore(score, scoreRaw);
                    tmpHighScore.text = player.highScore.ToString();

                    tmpScore.text = score.ToString();

                    sections[i].isScored = true;
                }

                if (sections[i].transform.position.z < -18)
                {
                    sections[i].transform.position += Vector3.forward * sections.Count * 6f;
                    RandomizeSection(i);

                    sections[i].isScored = false;
                }
            }
        }
    }

    public void UpdatePipeMaterials(int currentPos)
    {
        for (int i=0; i < sections.Count; i++)
        {
            sections[i].UpdatePipeMaterials(currentPos);
        }
    }

    void RandomizeSection(int sectionIndex)
    {
        Section section = sections[sectionIndex];

        if (section.berry)
        {
            Destroy(section.berry.gameObject);
            section.berry = null;
        }

        section.pipeHeadersLow.SetActive(true);
        section.pipeHeadersHigh.SetActive(true);
        section.eyes.SetActive(false);

        if (scoreRaw % 5 == 1)
        {
            section.sidePipe.SetActive(true);
            if (Random.Range(0f, 1f) < eyeSpawnChance)
            {
                section.eyes.SetActive(true);
            }
        }
        else
        {
            section.sidePipe.SetActive(false);
        }

        int validPipe = Random.Range(0, 3);

        for (int i = 0; i < section.waters.Count; i++)
        {
            Destroy(section.waters[i]);
        }
        section.waters = new List<GameObject>();
        section.waterMats = new List<Material>();

        for (int i = 0; i < 3; i++)
        {
            if (validPipe == i)
            {
                float height = Random.Range(1.5f, 4.5f);
                section.upperPipes[i].position = new Vector3(section.upperPipes[i].position.x, height + pipeGap * 0.5f, section.upperPipes[i].position.z);
                section.lowerPipes[i].position = new Vector3(section.lowerPipes[i].position.x, height - pipeGap * 0.5f, section.lowerPipes[i].position.z);
            }
            else if (Random.Range(0f, 1f) < extraPipeChance)
            {
                float height = Random.Range(1.5f, 4.5f);
                section.upperPipes[i].position = new Vector3(section.upperPipes[i].position.x, height + pipeGap * 0.5f, section.upperPipes[i].position.z);
                section.lowerPipes[i].position = new Vector3(section.lowerPipes[i].position.x, height - pipeGap * 0.5f, section.lowerPipes[i].position.z);

                if (score >= scoreWaterStart && Random.Range(0f, 1f) < waterSpawnChance)
                {
                    switch (i)
                    {
                        case 0:
                            section.waters.Add(Instantiate(waterPrefab2, section.upperPipes[i]));
                            break;
                        case 1:
                            section.waters.Add(Instantiate(waterPrefab1, section.upperPipes[i]));
                            break;
                        case 2:
                            section.waters.Add(Instantiate(waterPrefab3, section.upperPipes[i]));
                            break;
                    }
                    section.waters[section.waters.Count - 1].transform.position = section.upperPipes[i].position + Vector3.up * 5f;
                    section.waterMats.Add(section.waters[section.waters.Count - 1].GetComponentInChildren<MeshRenderer>().material);
                }
            }
            else
            {
                float height = -5;
                section.upperPipes[i].position = new Vector3(section.upperPipes[i].position.x, height + pipeGap * 0.55f, section.upperPipes[i].position.z);
                section.lowerPipes[i].position = new Vector3(section.lowerPipes[i].position.x, height - pipeGap * 0.55f, section.lowerPipes[i].position.z);
            }


        }

        if (Random.Range(0f, 1f) < berrySpawnChance + berrySpawnMod)
        {
            section.berry = Instantiate(berryPrefab, section.transform).transform;
            section.berryValue = 1;
            section.berry.localPosition = new Vector3(1 - Random.Range(1, 3) * 2, Random.Range(1.5f, 4.5f), -6f);
            berrySpawnMod = 0f;
        }
        else
        {
            berrySpawnMod += 0.03f;
            if (Random.Range(0f, 1f) < berryBlueSpawnChance + berryBlueSpawnMod)
            {
                section.berry = Instantiate(berryBluePrefab, section.transform).transform;
                section.berryValue = 3;
                section.berry.localPosition = new Vector3(1 - Random.Range(1, 3) * 2, Random.Range(1.5f, 4.5f), -6f);

                berryBlueSpawnMod = 0f;
            }
            else
            {
                berryBlueSpawnMod = 0.01f;
            }
        }
        
    }
}
