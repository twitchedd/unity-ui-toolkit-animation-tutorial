// MainMenu.cs after STEP 7: cancelling and interrupting safely.
// New in this step: keep handles (toastTween, coinsTween, xpTween), Cancel() the old one before
// starting a new one, start the count from the value on screen (shownCoins, shownXp),
// and a "Reduce motion" toggle (MotionSettings.Mode).
// Full file: you can paste it over Assets/MenuTutorial/Scripts/MainMenu.cs.
using Cascade;
using UnityEngine;
using UnityEngine.UIElements;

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

    // Step 7: what the screen shows right now, and the animations we may need to stop.
    float shownCoins, shownXp;
    TweenSequence toastTween, coinsTween, xpTween;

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

        // Step 3: press feedback on every menu button
        root.Query<Button>(className: "menu-button").ForEach(AddPressFeedback);

        // Step 7: let the player turn motion down
        var reduceMotion = root.Q<Toggle>("reduce-motion-toggle");
        reduceMotion.value = MotionSettings.Mode != MotionMode.Full;
        reduceMotion.RegisterValueChangedCallback(evt =>
            MotionSettings.Mode = evt.newValue ? MotionMode.Reduced : MotionMode.Full);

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

    // Step 1 + 2: the panel comes in, then the title, then each button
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

    // Step 3: squash on press, spring back on release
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
        // Step 3: "no" feedback
        onlineButton.Animate().Shake(8f, 0.4f);
        ShowToast("Online play unlocks at level 10");
    }

    // Step 4 + 7: count the coins up and fill the XP bar, from what is on screen now
    void OnClaimReward()
    {
        coins += 250;
        xp += 150f;
        float xpStart = shownXp;
        if (xp >= XpPerLevel)
        {
            xp -= XpPerLevel;
            level++;
            xpStart = 0f;
            levelLabel.text = $"Level {level}";
            levelLabel.Animate().Punch(new Vector2(0f, -8f), 0.35f);
        }

        coinsTween?.Cancel();
        coinsTween = coinsLabel.Animate()
            .Value(shownCoins, coins, 0.8f, SetCoins).Ease(Ease.OutCubic)
            .Punch(new Vector2(0f, -6f), 0.3f);

        xpTween?.Cancel();
        xpTween = xpFill.Animate()
            .Value(xpStart, xp, 0.8f, SetXp).Ease(Ease.OutCubic);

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
        shownCoins = value;
        coinsLabel.text = ((int)value).ToString("N0");
    }

    void SetXp(float value)
    {
        shownXp = value;
        xpFill.style.width = Length.Percent(value / XpPerLevel * 100f);
        xpLabel.text = $"{(int)value} / {(int)XpPerLevel} XP";
    }

    // Step 6: one thing after another with await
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


    // Step 5 + 6 + 7: a toast that comes and goes, and never hides the next one
    async void ShowToast(string message)
    {
        toastTween?.Cancel();

        toast.text = message;
        toast.style.display = DisplayStyle.Flex;

        toastTween = toast.Animate()
            .SlideIn(Edge.Bottom, 0.35f).Ease(Ease.OutCubic)
            .Fade(1f, 0.35f).From(0f)
            .Then()
            .Fade(0f, 0.3f).Delay(2f);

        bool finished = await toastTween;
        if (finished) toast.style.display = DisplayStyle.None;
    }
}
