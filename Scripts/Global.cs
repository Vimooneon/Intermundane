using Godot;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;

public partial class Global : Node
{
    private CanvasLayer _fader;
    private AnimationPlayer _faderAnim;
    private TextureProgressBar hpbar;
    private TextureProgressBar energybar;
    private AttackChoiceUI attackUI;
    private PauseMenuUI pauseUI;
    private CanvasLayer HPUI;
    private bool SlowDown = false;

    public int PlayerMaxHP = 100;
    public int PlayerHP = 100;
    public double MaxEnergy = 100;
    public double Energy = 100;
    public string currentSkill = "Fire";

    public Node CurrentScene { get; set; }

    public Dictionary<string, Item> Inventory = new Dictionary<string, Item>();
    public Dictionary<string, Skill> Skills = new Dictionary<string, Skill>();

    public Dictionary<string, bool> RemoveOnMap = new Dictionary<string, bool>();

    public Dictionary<string, bool> DefeatedEnemies = new Dictionary<string, bool>();

    public override void _Ready()
    {
        Viewport root = GetTree().Root;
        // Using a negative index counts from the end, so this gets the last child node of `root`.
        CurrentScene = root.GetChild(-1);
        InitialiseGame();
        HideGameOverlays();
        ShowGameOverlays(); //for testing purposes
    }

    public void InitialiseGame()
    {
        InitFader();
        InitHP();
        InitAttack();
        InitInventory();
        InitSkills();
        InitPause();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (SlowDown && Engine.TimeScale>0.1)
        {
            Engine.TimeScale -= delta*3;
        }
        if (Input.IsActionJustPressed("pause") && ((String)CurrentScene.Name).Contains("Level"))
        {
            Pause();
        }
    }

    private void InitFader()
    {
        var faderScene = (PackedScene)ResourceLoader.Load("res://Scenes/Fader.tscn");
        _fader = (CanvasLayer)faderScene.Instantiate();

        AddChild(_fader);
        _faderAnim = _fader.GetNode<AnimationPlayer>("AnimationPlayer");

        _fader.Visible = false; // Hide fader in beginning
    }

    private void InitHP()
    {
        var hpScene = (PackedScene)ResourceLoader.Load("res://Scenes/PapercutHP.tscn");
        HPUI = (CanvasLayer)hpScene.Instantiate();
        AddChild(HPUI);
        hpbar = HPUI.GetNode<TextureProgressBar>("hpProgressBar");
        energybar = HPUI.GetNode<TextureProgressBar>("energyProgressBar");
    }

    private void InitAttack()
    {
        var attackScene = (PackedScene)ResourceLoader.Load("res://Scenes/AttackChoiceUI.tscn");
        attackUI = (AttackChoiceUI)attackScene.Instantiate();
        AddChild(attackUI);
        SlowDown = false;
        attackUI.Visible = false;
		attackUI.ProcessMode = ProcessModeEnum.Disabled;
    }

    public void ShowAttack()
    {
        SlowDown = true;
        attackUI.ShowUp();
    }

    public void ResetAttack()
    {
        SlowDown = false;
        attackUI.Visible = false;
		attackUI.ProcessMode = ProcessModeEnum.Disabled;
        Engine.TimeScale = 1;
        Player player = GetPlayer();
        player.choosingAnAttack = false;
    }

    private void InitPause()
    {
        var pauseScene = (PackedScene)ResourceLoader.Load("res://Scenes/PauseMenuUI.tscn");
        pauseUI = (PauseMenuUI)pauseScene.Instantiate();
        AddChild(pauseUI);
        pauseUI.Visible = false;
		pauseUI.ProcessMode = ProcessModeEnum.WhenPaused;
    }

    public void Pause()
    {
        CurrentScene.GetTree().Paused=true;
        pauseUI.ShowUp();
    }

    public void Unpause()
    {
        pauseUI.Visible = false;
        CurrentScene.GetTree().Paused = false;
    }

    public void GotoMenuScene(string path) //Global function of changing scenes for menu
    {        
        CallDeferred(MethodName.DeferredGotoScene, path, false);
    }

    public void GotoGameScene(string path, bool fade) //Global function of changing game scenes called from other functions, has FadeIn on new scene option
    {        
        if (fade)
        {
            GotoSceneFader(path);
        }
        else
        {
            CallDeferred(MethodName.DeferredGotoScene, path, true);
        }
    }

    //The current scene may still be active so the scene deletion is deferred
    public void DeferredGotoScene(string path, bool hasPlayer)
    {
        var name = CurrentScene.Name;

        CurrentScene.Free();
        // Load, Instance, Add new scene.
        var nextScene = GD.Load<PackedScene>(path);
        CurrentScene = nextScene.Instantiate();
        GetTree().Root.AddChild(CurrentScene);

        if (hasPlayer)
        {
            //Set player location to level entrance if possible (for either side view or topdown view)
            Player player = GetPlayer();
            Marker2D Pos = CurrentScene.GetNodeOrNull<Marker2D>(name + "Entrance");
            if (GodotObject.IsInstanceValid(Pos))
            {
                player.GlobalPosition = Pos.GlobalPosition;
            }
            ShowGameOverlays();
        }
        else
        {
            HideGameOverlays();
        }
    }

    //Adds FadeOut and FadeIn effects upon switching scenes
    private async void GotoSceneFader(string path)
    {
        // Fade out current screen
        _fader.Visible = true;
        _faderAnim.Play("FadeOut");
        // Wait for fade-out animation to finish
        await ToSignal(_faderAnim, "animation_finished");

        // Change scene
        CallDeferred(MethodName.DeferredGotoScene, path, true);

        _faderAnim.Play("FadeIn");
        await ToSignal(_faderAnim, "animation_finished");
        _fader.Visible = false; // Hide fader after fade in
    }

    public void PlayerTakeDamage(int amount, Godot.Vector2 force)
    {
        Player player = GetPlayer();
        if (player.ImmuneToDamage)
        {
            return;
        }
        player.ImmuneToDamage = true;

        PlayerHP -= amount;

        if (PlayerHP <= 0)
        {
            PlayerHP = 0;
            RestartGame();
            return;
        }
        hpbar.Value = PlayerHP;
        hpbar.GetNode<AnimationPlayer>("AnimationPlayer").Play("TakeDamage");

        player.ApplyKnockback(force);
        player.DamageCooldown();
    }

    public void PlayerUseSkill()
    {
        Skill skill = Skills[currentSkill];
        Player player = GetPlayer();
        if (!skill.skillActive && !player.reloadingSkill && skill.ActivateCondition(Energy))
        {
            if (skill.relativeCost)
            {
                skill.DurationOnEnergy(Energy);
                Energy = 0;
            }
            else
            {
                Energy -= skill.cost;
            }
            energybar.Value = Energy;
            skill.Activate(player);
        }
    }
    
    public void PlayerHeal(int amount)
    {

        if (PlayerHP + amount < PlayerMaxHP)
        {
            PlayerHP += amount;
        }
        else
        {
            PlayerHP = PlayerMaxHP;
        }
        hpbar.Value = PlayerHP;
        hpbar.GetNode<AnimationPlayer>("AnimationPlayer").Play("Heal");
    }

    public async void RestartGame()
    {
        var gameOver = _fader.GetNode<Label>("Label");
        gameOver.Visible = true;
        GotoMenuScene("res://Scenes/TitleScreen.tscn");
        await ToSignal(_faderAnim, "animation_finished");
        gameOver.Visible = false;
        PlayerHP = 100;
        hpbar.Value = PlayerHP;
    }

    public Player GetPlayer()
    {
        Player player = CurrentScene.GetNodeOrNull<Player>("Player");
        Player playerTD = CurrentScene.GetNodeOrNull<Player>("PlayerTopDown");
        if (GodotObject.IsInstanceValid(player))
        {
            return player;
        }
        else if (GodotObject.IsInstanceValid(playerTD))
        {
            return playerTD;
        }
        throw new ArgumentException("Parameter cannot be null", nameof(player));
    }

    //initialises player inventory, default amount of each item is set to 0
    private void InitInventory()
    {
        Item key = new Item("KeyGreen", "Opens the green lock");
        Inventory["KeyGreen"] = key;

    }

    private void InitSkills()
    {
        SkillFireDash fire = new SkillFireDash("Fire Dash", "Gives a movement boost to facing direction");
        Skills["Fire"] = fire;
        SkillShield shield = new SkillShield("Magic shield", "Blocks incoming damage");
        Skills["Shield"] = shield;
    }

    public void PlayerRegainEnergy(double amount)
    {
        if (Energy + amount < MaxEnergy)
        {
            Energy += amount;
        }
        else
        {
            Energy = MaxEnergy;
        }
        energybar.Value = Energy;
    }

    public void HideGameOverlays()
    {
        HPUI.Visible = false;
    }
    public void ShowGameOverlays()
    {
        HPUI.Visible = true;
    }

    public void Save()
    {
        using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);

        var gameData = SaveData();
        var jsonString = Json.Stringify(gameData);

        saveFile.StoreLine(jsonString);
    }

    private Godot.Collections.Dictionary<string, Variant> SaveData()
    {
        Player player = GetPlayer();
        return new Godot.Collections.Dictionary<string, Variant>()
        {
            { "Scene", CurrentScene.Name },
            { "CurrentHealth", PlayerHP },
            { "MaxHealth", PlayerMaxHP },
            { "Energy", Energy },
            { "MaxEnergy", MaxEnergy },
            { "CurrentSkill", currentSkill }
        };
    }

    public async Task LoadSave()
    {
        if (!FileAccess.FileExists("user://savegame.save"))
        {
            return; // Error! We don't have a save to load.
        }

        // Load the file line by line and process that dictionary to restore the object it represents.
        using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Read);

        while (saveFile.GetPosition() < saveFile.GetLength())
        {
            var jsonString = saveFile.GetLine();

            // Creates the helper class to interact with JSON.
            var json = new Json();
            var parseResult = json.Parse(jsonString);
            if (parseResult != Error.Ok)
            {
                GD.Print($"JSON Parse Error: {json.GetErrorMessage()} in {jsonString} at line {json.GetErrorLine()}");
                continue;
            }

            // Get the data from the JSON object.
            var gameData = new Godot.Collections.Dictionary<string, Variant>((Godot.Collections.Dictionary)json.Data);
            GotoGameScene("res://Scenes/"+(string)gameData["Scene"]+".tscn",true);
            PlayerHP = (int)gameData["CurrentHealth"];
            PlayerMaxHP = (int)gameData["MaxHealth"];
            Energy = (double)gameData["Energy"];
            MaxEnergy = (double)gameData["MaxEnergy"];
            currentSkill = (string)gameData["CurrentSkill"];
        }
    }
}