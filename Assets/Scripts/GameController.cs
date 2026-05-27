using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public GameObject sixTargetPrefab;
    public GameObject sevenTargetPrefab;
    public GameObject iTargetPrefab;
    public GameObject genialReactionImageGuiPrefab;
    public GameObject rinceReactionImageGuiPrefab;
    public GameObject wowReactionImageGuiPrefab;
    public GameObject outImageGuiPrefab;
    public Transform guiCanvasTransform;
    public TextMeshProUGUI scoreText;
    public Image whiteScreenImage;
    public Image[] heartsGui;
    public GameObject loseLifeReactionPrefab;

    public float moveSpeed = 6f;
    public float spawnMinDelay = 0.6f;
    public float spawnMaxDelay = 1.8f;
    public float spawnZ = 6f;
    [Range(0f, 1f)] public float iTargetSpawnChance = 0.1f;

    public int score = 0;
    public int lives = 3;
    private Coroutine reactionCoroutine;
    private GameObject reactionInstance;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnRandomCube();
            float waitTime = Random.Range(spawnMinDelay, spawnMaxDelay);
            yield return new WaitForSeconds(waitTime);
        }
    }

    private void SpawnRandomCube()
    {
        GameObject prefabToSpawn;
        bool isITarget = iTargetPrefab != null && Random.value < iTargetSpawnChance;
        if (isITarget)
        {
            prefabToSpawn = iTargetPrefab;
        }
        else
        {
            prefabToSpawn = Random.value < 0.5f ? sixTargetPrefab : sevenTargetPrefab;
        }

        float spawnX = Random.value < 0.5f ? -3f : 3f;
        Vector3 spawnPos = new Vector3(spawnX, 0f, spawnZ);

        GameObject spawned = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        CubeController cube = spawned.GetComponent<CubeController>();

        if (cube != null)
        {
            cube.moveSpeed = moveSpeed;
            if (isITarget)
            {
                cube.cubeType = "I";
            }
        }
    }

    public void AddScore(int amount, bool wowReaction = false)
    {
        score += amount;
        scoreText.text = score.ToString();
        ShowReaction(wowReaction ? wowReactionImageGuiPrefab : genialReactionImageGuiPrefab);
    }

    public void LoseLife(int amount)
    {
        lives -= amount;
        if (lives < 0)
        {
            lives = 0;
        }
        RenderLifestate();
        ShowReaction(rinceReactionImageGuiPrefab);

        if (loseLifeReactionPrefab != null && guiCanvasTransform != null)
        {
            GameObject loseLifeInstance = Instantiate(loseLifeReactionPrefab, guiCanvasTransform);
            loseLifeInstance.transform.SetAsLastSibling();
            Destroy(loseLifeInstance, 1.0f);
        }

        if (lives == 0)
        {
            GoToHiScoreScene();
        }
    }

    public void ShowReaction(GameObject reaction)
    {
        if (reactionCoroutine != null)
        {
            StopCoroutine(reactionCoroutine);
        }

        if (reactionInstance != null)
        {
            Destroy(reactionInstance);
            reactionInstance = null;
        }

        reactionCoroutine = StartCoroutine(ShowReactionTemporarily(reaction));
    }

    public void RenderLifestate()
    {
        for (int i = 0; i < heartsGui.Length; i++)
        {
            heartsGui[i].enabled = i < lives;
        }
    }

    public IEnumerator ShowReactionTemporarily(GameObject reaction)
    {
        if (reaction != null && guiCanvasTransform != null)
        {
            reactionInstance = Instantiate(reaction, guiCanvasTransform);
        }

        yield return new WaitForSeconds(0.5f);
        if (reactionInstance != null)
        {
            Destroy(reactionInstance);
            reactionInstance = null;
        }
        reactionCoroutine = null;
    }

    public void GoToHiScoreScene()
    {
        // spawn white screen in canvas
        if (whiteScreenImage != null && guiCanvasTransform != null)
        {
            Image whiteScreenInstance = Instantiate(whiteScreenImage, guiCanvasTransform);
            whiteScreenInstance.rectTransform.SetAsLastSibling();
        }
        StartCoroutine(GoToHiScoreSceneAfterDelay(0.5f));
    }

    private IEnumerator GoToHiScoreSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        PlayerPrefs.SetInt("LastScore", score);
        PlayerPrefs.Save();
        SceneManager.LoadScene("HiScoreScene");
    }
}
