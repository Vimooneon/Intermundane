using Chickensoft.GoDotTest;
using Chickensoft.Log;
using Godot;
using Shouldly;
using System;

public class PlayerTest : TestClass
{
  private readonly ILog _log = new Log(nameof(ExampleTest), new TraceWriter());

  private Player player = default!;
  private Area2D attackArea = default!;
  private AnimatedSprite2D playerSprite = default!;
  //private Timer damageTimer = default!;

  public PlayerTest(Node testScene) : base(testScene) { }

  [SetupAll]
  public void SetupAll()
    {
        player = new();
        player.Name = "Player";
        attackArea = new();
        attackArea.Name = "Scratch";
        playerSprite = new();
        playerSprite.Name = "Sprite2D";
        Timer damageTimer = new();
        damageTimer.Name = "DamageCooldown";
        damageTimer.WaitTime = 0.5;
        AnimationPlayer anim = new();
        anim.Name = "AnimationPlayer";
        player.AddChild(attackArea);
        player.AddChild(playerSprite);
        player.AddChild(damageTimer);
        player.AddChild(anim);
        TestScene.AddChild(player);
    }
    
  [Test]
  public void CheckGettingDamageAndCooldown()
    {
        var global = TestScene.GetNode<Global>("/root/Global");
        global.PlayerHP.ShouldBe(100);
        player.DamageTakeCooldown.ShouldBe(false);
        global.PlayerTakeDamage(10, new Vector2(0, 0));
        global.PlayerHP.ShouldBe(90);
        player.DamageTakeCooldown.ShouldBe(true);
    }

  [CleanupAll]
  public void Cleanup()
    {
      player.QueueFree();
    }
}