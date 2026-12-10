using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public enum Scenes
    {
        MainScene = 0,
        UpgradesScene = 1,
        CharacterSelecter = 3,
        WeaponSelector = 4,
        GameScene = 2,
    }

    private Button button;
    public Scenes targetScene;  
    public bool setTimeScaleTo1 = false;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ChangeScene);
    }

    void ChangeScene() {
        if (setTimeScaleTo1)
        {
            Time.timeScale = 1;
        }

        SceneManager.LoadScene((int)targetScene);
    }
}
