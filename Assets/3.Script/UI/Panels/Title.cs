using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Title : MonoBehaviour
{
    [SerializeField] private TurnManager manager;
    [SerializeField] private GameObject titlePage;
    [SerializeField] private CanvasGroup hud;

    [SerializeField] private Text highscoreNum;
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [Header("타이틀 카메라")]
    [SerializeField] private Camera cam;
    [SerializeField] private Vector2 titleCamPos;
    [SerializeField] private float titleCamSize = 3f;

    private Vector3 gameCamPos;
    private float gameCamSize;

    private void Awake()
    {
        gameCamPos = cam.transform.position;
        gameCamSize = cam.orthographicSize;
        manager.OnReturnToTitle += ReturnToTitle;
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void OnDestroy()
    {
        manager.OnReturnToTitle -= ReturnToTitle;
        startButton.onClick.RemoveListener(StartGame);
        quitButton.onClick.RemoveListener(QuitGame);
    }

    private void Start()
    {
        BuildStartScene();
        SetHud(false);
    }

    public void BuildStartScene()
    {
        highscoreNum.text = manager.HighScoreNow.ToString();
    }

    public void StartGame()
    {
        titlePage.SetActive(false);
        SetHud(true);
        manager.InitGame();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ReturnToTitle()
    {
        BuildStartScene();
        titlePage.SetActive(true);
        SetHud(false);
    }

    private void SetHud(bool isOn)
    {
        hud.alpha = isOn ? 1f : 0f;
        hud.interactable = isOn;
        hud.blocksRaycasts = isOn;
        SetCamera(!isOn);
    }

    private void SetCamera(bool isTitle)
    {
        cam.transform.position = isTitle
            ? new Vector3(titleCamPos.x, titleCamPos.y, gameCamPos.z)
            : gameCamPos;
        cam.orthographicSize = isTitle ? titleCamSize : gameCamSize;
    }
}
