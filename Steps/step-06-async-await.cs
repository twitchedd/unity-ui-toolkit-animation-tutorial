using Cascade;
using UnityEngine;
using UnityEngine.UIElements;

// MainMenu.cs after STEP 6: chain steps with async/await (settings panel, toast).
// Full file: you can paste it over Assets/MenuTutorial/Scripts/MainMenu.cs.
[RequireComponent(typeof(UIDocument))]
public class MainMenu : MonoBehaviour
{
    VisualElement menuPanel, settingsPanel, playerCard, buttons, xpFill, coinIcon;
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
        coinIcon = root.Q("coin-icon");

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

        root.Query<Button>(className: "menu-button").ForEach(AddPressFeedback);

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

    void AddPressFeedback(Button button)
    {
        button.RegisterCallback<PointerDownEvent>(_ =>
            button.Animate().ScaleTo(0.95f, 0.08f).Ease(Ease.OutQuad),
            TrickleDown.TrickleDown);

        button.RegisterCallback<PointerUpEvent>(_ =>
            button.Animate().ScaleTo(1f, 0.4f).Ease(Ease.OutBack),
            TrickleDown.TrickleDown);
    }

    void OnPlay() => ShowToast("Starting the game...");

    void OnLocked()
    {
        onlineButton.Animate().Shake(8f, 0.4f);
        ShowToast("Online play unlocks at level 10");
    }

    void OnClaimReward()
    {
        float oldCoins = coins;
        float oldXp = xp;
        coins += 250;
        xp += 150f;
        if (xp >= XpPerLevel)
        {
            xp -= XpPerLevel;
            level++;
            oldXp = 0f;
            levelLabel.text = $"Level {level}";
            levelLabel.Animate().Punch(new Vector2(0f, -8f), 0.35f);
        }

        coinsLabel.Animate()
            .Value(oldCoins, coins, 0.8f, SetCoins).Ease(Ease.OutCubic)
            .Punch(new Vector2(0f, -6f), 0.3f);

        xpFill.Animate()
            .Value(oldXp, xp, 0.8f, SetXp).Ease(Ease.OutCubic);

        // The coin pops and spins
        coinIcon.Animate()
            .ScaleTo(1.3f, 0.15f).Ease(Ease.OutQuad)
            .Rotate(360f, 0.6f).From(0f).Ease(Ease.OutCubic)
            .Then()
            .ScaleTo(1f, 0.4f).Ease(Ease.OutBack);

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

    async void OpenSettings()
    {
        // The buttons leave to the side, one after another
        float delay = 0f;
        foreach (var button in buttons.Children())
        {
            button.Animate()
                .MoveX(-80f, 0.3f).Delay(delay).Ease(Ease.OutCubic)
                .Fade(0f, 0.3f).Delay(delay).Ease(Ease.InQuad);
            delay += 0.05f;
        }

        // The panel and title fade out with the last button
        bool hidden = await menuPanel.Animate()
            .Fade(0f, 0.3f).Delay(0.15f).Ease(Ease.InQuad);
        if (!hidden) return; // something else took over: stop here

        menuPanel.style.display = DisplayStyle.None;
        settingsPanel.style.display = DisplayStyle.Flex;

        await settingsPanel.Animate()
            .SlideIn(Edge.Right, 0.45f, 120f).Ease(Ease.OutBack)
            .Fade(1f, 0.15f).From(0f);
    }

    async void CloseSettings()
    {
        bool hidden = await settingsPanel.Animate()
            .MoveX(80f, 0.3f).Ease(Ease.OutCubic)
            .Fade(0f, 0.3f).Ease(Ease.InQuad);
        if (!hidden) return;

        settingsPanel.style.display = DisplayStyle.None;
        menuPanel.style.display = DisplayStyle.Flex;
        menuPanel.Animate().Fade(1f, 0.2f);

        // The buttons come back from where they left, one after another
        float delay = 0f;
        foreach (var button in buttons.Children())
        {
            button.Animate()
                .Fade(1f, 0.25f).Delay(delay)
                .MoveX(0f, 0.4f).Delay(delay).Ease(Ease.OutBack);
            delay += 0.05f;
        }
    }

    async void ShowToast(string message)
    {
        toast.text = message;
        toast.style.display = DisplayStyle.Flex;

        bool finished = await toast.Animate()
            .SlideIn(Edge.Bottom, 0.35f).Ease(Ease.OutCubic)
            .Fade(1f, 0.35f).From(0f)
            .Then()
            .Fade(0f, 0.3f).Delay(2f);

        if (finished) toast.style.display = DisplayStyle.None;
    }
}
