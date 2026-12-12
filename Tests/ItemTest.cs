using Chickensoft.GoDotTest;
using Chickensoft.Log;
using Godot;
using Shouldly;
using System;

public class ItemTest : TestClass
{
  private readonly ILog _log = new Log(nameof(ExampleTest), new TraceWriter());

  private Item item = default!;

  public ItemTest(Node testScene) : base(testScene) { }

  [Setup]
  public void Setup()
    {
        item = new Item("name", "description");
    }

  [Test]
  public void CheckInitialAmount()
    {
        item.getAmount().ShouldBe(0);
    }

  [Test]
  public void CheckSetItem()
    {
        item.setAmount(1);
        item.getAmount().ShouldBe(1);
    }

  [Test]
  public void CheckAddItem()
    {
        item.add();
        item.getAmount().ShouldBe(1);
    }

  [Test]
  public void CheckRemoveItem()
    {
        item.setAmount(1);
        item.remove().ShouldBe(true);
        item.getAmount().ShouldBe(0);
    }

  [Test]
  public void CheckRemoveItemIfZero()
    {
        item.remove().ShouldBe(false);
        item.getAmount().ShouldBe(0);
    }

  [Cleanup]
  public void Cleanup()
    {
        
    }
}