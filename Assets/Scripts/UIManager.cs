using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject levelUpContainer, dropboxContainer, pauseMenu, gameoverScreen;
    public List<GameObject> levelUpCards;
    public List<GameObject> dropboxCards;
    public bool paused = false;
    public int killCounter, abilityCounter = 0;
    public int killCoinValue, LevelupCoinValue, abilityCoinValue, bossCoinValue;
    [SerializeField] private float hpBarMoveSpeed, hpBarGhostMoveSpeed, hpBarGhostDelay;

    private UIManager instance;
    private GenericPlayer player;
    private DataManager dataManager;
    private GameObject timer, powerUpIcon;
    private RectTransform xpBar, hpBar, hpBarGhost, hpBarBg;
    private TextMeshProUGUI currentLevelText, damageText, mSpeedText, fRateText, rSpeedText, hpText, healText, dodgeText, luckText, xpText;
    private GameObject dropboxToBeDestroyed;
    private WaitForSeconds _hpBarGhostDelay;

    private int elapsedTime = 0;    //Kor kezdete eltelt ido masodpercben
    public int GetElapsedTime()
    {
        return elapsedTime;
    }

    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }

        dataManager = DataManager.getInstance();

        _hpBarGhostDelay = new WaitForSeconds(hpBarGhostDelay);

        //Kijelzo tetejen levo ui elemek
        currentLevelText = GameObject.Find("PlayerLevel").GetComponent<TextMeshProUGUI>();
        xpBar = GameObject.Find("XpProgressBar").GetComponent<RectTransform>();
        hpBar = GameObject.Find("CurrentHp").GetComponent<RectTransform>();
        hpBarGhost = GameObject.Find("CurrentHpGhost").GetComponent<RectTransform>();
        hpBarBg = GameObject.Find("HpProgressBar").GetComponent<RectTransform>();
        timer = GameObject.Find("Timer");
        powerUpIcon = GameObject.Find("PowerUpIcon");

        GenericPlayer.HpChange += UpdateHpBar;

        Cursor.visible = false;

        InvokeRepeating(nameof(UpdateTimer), 1f, 1f);
    }

    void OnDestroy()
    {
        GenericPlayer.HpChange -= UpdateHpBar;
    }

    void Update()
    {
        if (player)
        {
            UpdateUI();
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            OpenClosePauseMenu();
        }
    }

    public UIManager GetInstance()
    {
        return instance;
    }

    public void SetPlayer(GenericPlayer player)
    {
        this.player = player;
    }

    public void OpenClosePauseMenu()
    {
        if (levelUpContainer.activeSelf)
        {
            return;
        }

        if (!paused)
        {
            PauseGame();

            //muszaly a frissites elott megjelenitei mert kulonben a Find fuggvenyek nem talaljak meg a szovegeket es nem lehet oket frissiteni
            pauseMenu.SetActive(true);

            if (damageText == null)
            {
                GetStatsPanelTexts();
            }


            damageText.text = $"{player.GetDamageBonus()}%";
            mSpeedText.text = $"{player.GetSpeedBonus()}%";
            fRateText.text = $"{100 - player.GetFirerateBonus() + 100}%";
            rSpeedText.text = $"{100 - player.GetReloadBonus() + 100}%";
            hpText.text = $"{player.GetHpBonus()}%";
            healText.text = $"{player.GetHealBonus()}%";
            dodgeText.text = $"{player.GetDodge()}%";
            luckText.text = $"{player.GetLuck()}%";
            xpText.text = $"{player.GetXpGain() * 100}%";
        } else
        {
            UnpauseGame();
            pauseMenu.SetActive(false);
        }
    }

    //Jatekos statisztikajanak kiirasaert felelos ui elemek elmentesi kesobbi hasznalatert
    private void GetStatsPanelTexts()
    {
        damageText = GameObject.Find("Stat field").GetComponent<TextMeshProUGUI>();
        mSpeedText = GameObject.Find("Stat field (2)").GetComponent<TextMeshProUGUI>();
        fRateText = GameObject.Find("Stat field (3)").GetComponent<TextMeshProUGUI>();
        rSpeedText = GameObject.Find("Stat field (4)").GetComponent<TextMeshProUGUI>();
        hpText = GameObject.Find("Stat field (5)").GetComponent<TextMeshProUGUI>();
        healText = GameObject.Find("Stat field (6)").GetComponent<TextMeshProUGUI>();
        dodgeText = GameObject.Find("Stat field (7)").GetComponent<TextMeshProUGUI>();
        luckText = GameObject.Find("Stat field (8)").GetComponent<TextMeshProUGUI>();
        xpText = GameObject.Find("Stat field (9)").GetComponent<TextMeshProUGUI>();
    }

    void UpdateUI()
    {
        //A jatekos jelenlegi tapasztalati pontjainak megjelenitese
        float xpRatio = player.currentXp / player.XpNeededForLvlUp();
        xpBar.localScale = new Vector2(xpRatio , 1);

        //Ability toltottseg jelzes
        powerUpIcon.SetActive(!player.abilityOnCd); // TODO ez is lehetne event alapu es csak akkor lenne frissitva ha tenyleges valtozas lenne
    }

    void UpdateHpBar()
    {
        float hpMaxWidth = 1.2f * player.GetHpBonus();
        float hpRatio = player.currentHp / player.GetHp();
        hpRatio = Math.Clamp(hpRatio, 0, 1);

        hpBarBg.sizeDelta = new Vector2(hpMaxWidth, hpBarBg.sizeDelta.y);

        StartCoroutine(AnimateBar(hpBar, hpMaxWidth * hpRatio, hpBarMoveSpeed, null));

        StartCoroutine(AnimateBar(hpBarGhost, hpMaxWidth * hpRatio, hpBarGhostMoveSpeed, _hpBarGhostDelay));
    }

    IEnumerator AnimateBar(RectTransform rectTransform, float targetWidth, float speed, WaitForSeconds startDelay)
    {
        if (startDelay != null)
            yield return startDelay;

        while(Mathf.Abs(rectTransform.sizeDelta.x - targetWidth) > 0.5f)
        {
            Vector2 size = rectTransform.sizeDelta;

            size.x = Mathf.MoveTowards(
                size.x,
                targetWidth,
                speed * Time.deltaTime
            );

            rectTransform.sizeDelta = size;

            yield return null;
        }
    }

    void UpdateTimer()
    {
        int minute = elapsedTime / 60;
        int sec = elapsedTime % 60;
        
        string timerStr = "";
        if (minute < 10)
            timerStr += "0";
        timerStr += minute;

        timerStr += ":";

        if (sec < 10)
            timerStr += "0";
        timerStr += sec;

        timer.GetComponent<TextMeshProUGUI>().text = timerStr;
        elapsedTime++;
    }

    public void LevelUpScreen()
    {
        PauseGame();

        //A jatekos jelenlegi szintjenek megjelenitese
        currentLevelText.text = player.currentLevel.ToString();

        int stop = levelUpCards.Count;
        if (player.GetLuck() < 20)
            stop--;

        levelUpContainer.SetActive(true); // TODO ez jobb lenne a for után
        for (int i = 0; i < stop; i++)
        {
            levelUpCards[i].GetComponent<LevelupCardController>().RefreshCard();
        }
    }

    public void LevelUpScreenEnd()
    {
        levelUpContainer.SetActive(false);
        UnpauseGame();
    }

    public void DropboxScreen(GameObject dropboxToBeDestroyed)
    {
        PauseGame();
        dropboxContainer.SetActive(true); // TODO ez jobb lenne a for után
        for (int i = 0; i < dropboxCards.Count; i++)
        {
            dropboxCards[i].GetComponent<DropboxCardController>().RefreshCard();
        }
        this.dropboxToBeDestroyed = dropboxToBeDestroyed; 
    }

    public void DropboxScreenEnd()
    {
        dropboxContainer.SetActive(false);
        if(dropboxToBeDestroyed)
        {
            Destroy(dropboxToBeDestroyed);
            dropboxToBeDestroyed = null;
        }
        UnpauseGame();
    }

    public void GameoverScreen(bool isBossDead)
    {
        PauseGame();

        gameoverScreen.SetActive(true);

        GameObject.Find("KillCounterText").GetComponent<TextMeshProUGUI>().text = killCounter.ToString();
        GameObject.Find("PlayerLevelText").GetComponent<TextMeshProUGUI>().text = player.currentLevel.ToString();
        GameObject.Find("AbilityUsedText").GetComponent<TextMeshProUGUI>().text = abilityCounter.ToString();
        GameObject.Find("BossKilledText").GetComponent<TextMeshProUGUI>().text = isBossDead ? "1" : "0";

        int coinsEarned = killCounter * killCoinValue + player.currentLevel * LevelupCoinValue + abilityCounter * abilityCoinValue + (isBossDead ? bossCoinValue : 0);
        GameObject.Find("CoinsEarnedText").GetComponent<TextMeshProUGUI>().text = coinsEarned.ToString();

        dataManager.SetCoins(dataManager.GetCoins() + coinsEarned);
    }

    void PauseGame()
    {
        Time.timeScale = 0;
        paused = true;

        Cursor.visible = true;
    }

    void UnpauseGame()
    {
        Time.timeScale = 1;
        paused = false;

        Cursor.visible = false;
    }
}
