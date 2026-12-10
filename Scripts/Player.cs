using Godot;
using System;

public partial class Player : CharacterBody2D
{
    protected bool attacking = false;
    public bool choosingAnAttack = false;

    private int attackDamage = 34;
    private float paralysisDuration = 0.4f;

    public void OnScratchInAttackRange(Node2D obj)
    {
        try
        {
            if (attacking)
            {
                string name = obj.Name;
                if (name.Contains("Enemy") || name.Contains("enemy"))
                {
                    Enemy enmy = (Enemy)obj;
                    enmy.EnemyTakeDamage(attackDamage, paralysisDuration);
                }
            }

        }
        catch (Exception e)
        {
            GD.Print("Wrong collider " + e);
        }
    }

    public void DamageCooldownTimerEnd()
    {
        var global = GetNode<Global>("/root/Global");
        global.DamageTakeCooldown = false;
        SetCollisionLayerValue(2, true);
        SetCollisionMaskValue(2, true);
    }
}