using Cascade;
using UnityEngine;
using UnityEngine.UIElements;

// MainMenu.cs after STEP 2: bring in the card, the title and each button one after another.
// Full file: you can paste it over Assets/MenuTutorial/Scripts/MainMenu.cs.
[RequireComponent(typeof(UIDocument))]
public class MainMenu : MonoBehaviour
{
    VisualElement menuPanel, settingsPanel, playerCard, buttons, xpFill;
    Label title, subtitle, levelLabel, xpLabel, coinsLabel, toast;
    Button playButton, rewardButton, settingsButton, onlineButton, backButton;

    int coins = 1250;
    int level = 7;
    float xp = 320f;
    const float XpPerLevel = 1000f;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        menuPanel = root.Q("menu-panel");
        settingsPanel = root.Q("settings-panel");
        playerCard = root.Q("player-card");
        buttons = root.Q("buttons");
        xpFill = root.Q("xp-fill");

        title = root.Q<Label>("title");
        subtitle = root.Q<Label>("subtitle");
        levelLabel = root.Q<Label>("level-label");
        xpLabel = root.Q<Label>("xp-label");
        coinsLabel = root.Q<Label>("coins-label");
        toast = root.Q<Label>("toast");

        playButton = root.Q<Button>("play-button");
        rewardButton = root.Q<Button>("reward-button");
        settingsButton = root.Q<Button>("settings-button");
        onlineButton = root.Q<Button>("online-button");
        backButton = root.Q<Button>("back-button");

        playButton.clicked += OnPlay;
        rewardButton.clicked += OnClaimReward;
        settingsButton.clicked += OpenSettings;
        onlineButton.clicked += OnLocked;
        backButton.clicked += CloseSettings;

        UpdateStats();
        PlayIntro();
    }

    void OnDisable()
    {
        playButton.clicked -= OnPlay;
        rewardButton.clicked -= OnClaimReward;
        settingsButton.clicked -= OpenSettings;
        onlineButton.clicked -= OnLocked;
        backButton.clicked -= CloseSettings;
    }

    void PlayIntro()
    {
        menuPanel.Animate()
            .Fade(1f, 0.4f).From(0f)
            .MoveY(0f, 0.5f).From(60f).Ease(Ease.OutCubic);

        playerCard.Animate()
            .Fade(1f, 0.4f).From(0f).Delay(0.15f)
            .MoveX(0f, 0.5f).From(60f).Delay(0.15f).Ease(Ease.OutCubic);

        title.Animate()
            .Fade(1f, 0.3f).From(0f).Delay(0.2f)
            .MoveY(0f, 0.4f).From(-24f).Delay(0.2f).Ease(Ease.OutCubic);

        subtitle.Animate()
            .Fade(1f, 0.3f).From(0f).Delay(0.3f);

        float delay = 0.35f;
        foreach (var button in buttons.Children())
        {
            button.Animate()
                .Fade(1f, 0.3f).From(0f).Delay(delay)
                .MoveX(0f, 0.4f).From(-60f).Delay(delay).Ease(Ease.OutCubic);
            delay += 0.06f;
        }
    }

    void OnPlay() => ShowToast("Starting the game...");

    void OnLocked() => ShowToast("Online play unlocks at level 10");

    void OnClaimReward()
    {
        coins += 250;
        xp += 150f;
        if (xp >= XpPerLevel)
        {
            xp -= XpPerLevel;
            level++;
        }
        UpdateStats();
        ShowToast("+250 coins, +150 XP");
    }

    void UpdateStats()
    {
        SetCoins(coins);
        SetXp(xp);
        levelLabel.text = $"Level {level}";
    }

    void SetCoins(float value)
    {
        coinsLabel.text = ((int)value).ToString("N0");
    }

    void SetXp(float value)
    {
        xpFill.style.width = Length.Percent(value / XpPerLevel * 100f);
        xpLabel.text = $"{(int)value} / {(int)XpPerLevel} XP";
    }

    void OpenSettings()
    {
        menuPanel.style.display = DisplayStyle.None;
        settingsPanel.style.display = DisplayStyle.Flex;
    }

    void CloseSettings()
    {
        settingsPanel.style.display = DisplayStyle.None;
        menuPanel.style.display = DisplayStyle.Flex;
    }

    void ShowToast(string message)
    {
        toast.text = message;
        toast.style.display = DisplayStyle.Flex;
    }
}
