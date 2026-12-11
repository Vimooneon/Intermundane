using Godot;

#if DEBUG
using System.Reflection;
using Chickensoft.GoDotTest;
#endif

public partial class TestScene : Node2D
{
#if DEBUG
  public TestEnvironment Environment = default!;
#endif

  public override void _Ready()
  {
#if DEBUG
    // If this is a debug build, use GoDotTest to examine the
    // command line arguments and determine if we should run tests.
    Environment = TestEnvironment.From(OS.GetCmdlineArgs());
    if (Environment.ShouldRunTests)
    {
      CallDeferred("RunTests");
      return;
    }
#endif
    // If we don't need to run tests, we can just switch to the game scene.
    var global = GetNode<Global>("/root/Global");
    global.GotoScene("res://Scenes/Side_level_1.tscn", false);
  }

#if DEBUG
  private void RunTests()
    => _ = GoTest.RunTests(Assembly.GetExecutingAssembly(), this, Environment);
#endif
}
