using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SelectOption : MonoBehaviour
{
    private enum SelectOptions
    {
        character,
        weapon
    }

    private Button button;
    private DataManager dataManager;

    [SerializeField]
    private SelectOptions optionType; 
    public int id;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Select);
        
        dataManager = DataManager.getInstance();
    }

    void Select() {
        if (optionType == SelectOptions.character)
        {
            dataManager.selectedCharacterId = id;

            SceneManager.LoadScene((int)SceneChanger.Scenes.WeaponSelector);
        } else if (optionType == SelectOptions.weapon)
        {
            dataManager.selectedWeaponId = id;

            SceneManager.LoadScene((int)SceneChanger.Scenes.GameScene);
        }
        
    }
}
