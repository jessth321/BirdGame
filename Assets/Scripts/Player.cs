using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameManager gm;

    public int highScore;
    public int rawHighScore;

    public AnimationCurve flapCurve;
    public float flapHeight;
    public float flapTime;
    float flapTimer;
    float flapStartY;

    public float gravity;
    public float maxFallSpeed;
    public float rotationAmount;

    public float spinTime;
    float spinTimer;
    float spinStartX;

    int currentLane;

    float ySpeed;

    public Animator anim;

    [HideInInspector] public bool isDead;

    [SerializeField] SectionManager sectionManager;

    public Camera cam;
    public Transform deathCamPos;





    // Start is called before the first frame update
    void Start()
    {
        currentLane = 2;

        sectionManager.UpdatePipeMaterials(currentLane - 1);

        spinTimer = spinTime + 1f;
        flapTimer = flapTime + 1f;

        PlayerData data = SaveSystem.LoadPlayer();
        highScore = data.highScore;
        rawHighScore = data.rawHighScore;
    }

    // Update is called once per frame
    void Update()
    {

        
        float oldYPos = transform.position.y;

        if (!isDead)
        {
            if (flapTimer < flapTime)
            {
                transform.position = new Vector3(transform.position.x, flapStartY + flapCurve.Evaluate(flapTimer / flapTime) * flapHeight, transform.position.z) ;

                flapTimer += Time.deltaTime;
            }
            else
            {
                transform.position += Vector3.up * ySpeed * Time.deltaTime;

                ySpeed += gravity * Time.deltaTime;

                ySpeed = Mathf.Clamp(ySpeed, -maxFallSpeed, maxFallSpeed);
            }

            float currentYSpeed = (transform.position.y - oldYPos) / Time.deltaTime;

            transform.rotation = Quaternion.Euler(-currentYSpeed * rotationAmount, 0, 0);


            float currentLanePos = currentLane * 2 - 1;

            if (spinTimer < spinTime)
            {
                transform.position = new Vector3(Mathf.Lerp(spinStartX, currentLanePos, spinTimer / spinTime), transform.position.y, transform.position.z);

                spinTimer += Time.deltaTime;
            }
            else
            {
                transform.GetChild(0).localScale = new Vector3(0.2f, 0.2f, 0.2f);
            }

        }
        else
        {
            if (transform.position.y > 0.12f)
            {
                transform.position += Vector3.up * ySpeed * Time.deltaTime;
                transform.rotation = Quaternion.Euler(sectionManager.speed > 0 ? -90 : 90, 0, 0) * Quaternion.LookRotation(new Vector3(0, -ySpeed, sectionManager.speed));

                ySpeed += gravity * Time.deltaTime * 2f;
            }
            else
            {
                anim.SetBool("isFalling", false);
                anim.SetBool("isDazed", true);

                transform.position = new Vector3(transform.position.x, 0.099f, transform.position.z);

                transform.rotation = Quaternion.Euler(0, 0, 0);

                gm.ShowDeathCanvas();
            }

            if (!Mathf.Approximately((cam.transform.position - deathCamPos.position).magnitude, 0))
            {
                cam.transform.position = Vector3.Lerp(cam.transform.position, deathCamPos.position, Time.deltaTime * 5f);
                cam.transform.rotation = Quaternion.Lerp(cam.transform.rotation, deathCamPos.rotation, Time.deltaTime * 5f);
            }
        }

        for (int i = 0; i < sectionManager.sections.Count; i++)
        {
            if (sectionManager.sections[i].berry != null && !sectionManager.sections[i].isEaten)
            {
                if ((transform.position - sectionManager.sections[i].berry.position).magnitude < 0.5f)
                {

                    sectionManager.score += sectionManager.sections[i].berryValue;
                    sectionManager.scoreBerry += sectionManager.sections[i].berryValue;

                    UpdateHighScore(sectionManager.score, sectionManager.scoreRaw);
                    sectionManager.tmpHighScore.text = highScore.ToString();

                    sectionManager.tmpScore.text = sectionManager.score.ToString();

                    sectionManager.sections[i].EatBerry();
                }
            }
        }
    }
    private void LateUpdate()
    {

        anim.SetBool("isFlapping", false);
        anim.SetBool("isSpinning", false);
    }

    public void UpdateHighScore(int score, int raw)
    {
        bool doSave = false;
        if (score > highScore)
        {
            highScore = score;
            doSave = true;
        }
        if (raw > rawHighScore)
        {
            rawHighScore = raw;
            doSave = true;
        }
        if (doSave)
        {
            SaveSystem.SavePlayer(this);
        }
    }

    void OnFlap()
    {
        if (!isDead)
        {
            ySpeed = 0;

            flapTimer = 0f;

            flapStartY = transform.position.y;

            anim.SetBool("isFlapping", true);
        }
    }

    void OnRight()
    {
        if (!isDead)
        {
            anim.SetBool("isSpinning", true);

            currentLane += 1;

            spinTimer = 0;
            spinStartX = transform.position.x;

            currentLane = Mathf.Clamp(currentLane, 1, 3);

            transform.GetChild(0).localScale = new Vector3(-0.2f, 0.2f, 0.2f);

            sectionManager.UpdatePipeMaterials(currentLane - 1);
        }
    }

    void OnLeft()
    {

        if (!isDead)
        {
            anim.SetBool("isSpinning", true);

            currentLane -= 1;

            spinTimer = 0;
            spinStartX = transform.position.x;

            currentLane = Mathf.Clamp(currentLane, 1, 3);

            sectionManager.UpdatePipeMaterials(currentLane - 1);
        }
    }

    void OnReset()
    {
        gm.Restart();
    }

    private void OnTriggerEnter(Collider other)
    {

        Vector3 point = other.ClosestPoint(transform.position);

        transform.GetChild(0).localScale = new Vector3(0.2f, 0.2f, 0.2f);

        if (!isDead)
        {
            anim.SetBool("isFalling", true);

            isDead = true;

            if (point.y > transform.position.y - 0.01f)
            {
                ySpeed = 0;
            }
            else
            {
                ySpeed = 5;
            }

            if (transform.position.y < 0.11f)
            {
                sectionManager.speed *= 0.5f;
            }
            else
            {

                sectionManager.speed *= 1.5f;
            }

            if (point.z < transform.position.z + 0.01f)
            {
                sectionManager.speed = -sectionManager.speed;
            }

            if (transform.position.y < 0.11f)
            {
                transform.position = new Vector3(transform.position.x, 0.12f, transform.position.z);
            }

        }

        if (point.y < transform.position.y - 0.01f && transform.position.y > 0.12f)
        {
            ySpeed = 5;
        }
    }
}
