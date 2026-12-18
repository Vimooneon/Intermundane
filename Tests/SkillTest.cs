using Chickensoft.GoDotTest;
using Chickensoft.Log;
using Godot;
using Moq;
using Shouldly;
using System;

public class SkillTest : TestClass
{
  private readonly ILog _log = new Log(nameof(ExampleTest), new TraceWriter());
  private Skill skill = default!;
  //private SkillFireDash fire = default!;
  //private SkillShield shield = default!;
  private Mock<Player> player = default!;
  private Node2D node = default!;
  private Timer skillTimer = default!;
  private Timer cooldownTimer = default!;

  public SkillTest(Node testScene) : base(testScene) {}

  [SetupAll]
  public void SetupAll()
  {
    player = new();
  }

  [Setup]
  public void Setup()
    {
        //fire = new SkillFireDash("Fire Dash", "Gives a movement boost to facing direction");
        //shield = new SkillShield("Magic shield", "Blocks incoming damage");
        skill = new SkillShield("Magic shield", "Blocks incoming damage");
        node = new Node2D();
        TestScene.AddChild(node);
        skillTimer = new Timer();
        skillTimer.Name = "SkillTimer";
        TestScene.AddChild(skillTimer);
        cooldownTimer = new Timer();
        cooldownTimer.Name = "SkillReload";
        TestScene.AddChild(cooldownTimer);
        player.Setup(p => p.getNode("SkillShield")).Returns(node);
        player.Setup(p => p.getNode("SkillFire")).Returns(node);
        player.Setup(p => p.getNode("SkillTimer")).Returns(skillTimer);
        player.Setup(p => p.getNode("SkillReload")).Returns(cooldownTimer);
    }

  [Test]
  public void CheckSkillSufficientActivationCondition()
    {
      skill.ActivateCondition(skill.cost).ShouldBe(true);
    }

  [Test]
  public void CheckSkillInufficientActivationCondition()
    {
      skill.ActivateCondition(skill.cost-1).ShouldBe(false);
    }

  [Test]
  public void CheckSkillActive()
    {
      
      skill.duration = 1;
      skill.skillActive.ShouldBe(false);
      skill.Activate(player.Object);
      skill.skillActive.ShouldBe(true);
      
    }

  [Test]
  public void CheckSkillInactive()
    {
      skill.duration = 1;
      skill.skillActive = true;
      skill.Deactivate(player.Object);
      skill.skillActive.ShouldBe(false);
    }

  [Test]
  public void CheckSkillActivateTimer()
    {
      skill.duration = 1;
      skillTimer.IsStopped().ShouldBe(true);
      skill.Activate(player.Object);
      skillTimer.IsStopped().ShouldBe(false);
    }


  [Test]
  public void CheckSkillActivateCooldown()
    {
      skill.duration = 1;
      skill.skillActive = true;
      cooldownTimer.IsStopped().ShouldBe(true);
      skill.Deactivate(player.Object);
      cooldownTimer.IsStopped().ShouldBe(false);
    }

  [Cleanup]
  public void Cleanup()
    {
        skill = null;
        node.QueueFree();
        skillTimer.QueueFree();
        cooldownTimer.QueueFree();
    }

  [CleanupAll]
  public void CleanupAll()
  {
    player.Object.Dispose();
    player = null;
  }
}