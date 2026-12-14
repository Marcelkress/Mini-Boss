using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerAttackManager : MonoBehaviour
{
    public enum AttackID
    {
        LightOne,
        LightTwo,
        LightThree,
        HeavyOne,
        HeavyTwo,
        HeavyThree,
        Special
    }
    
    [Header("Attack colliders")] 
    public Collider2D defaultCollider;
    public Collider2D lightThreeCollider;
    public Collider2D specialCollider;
    
    [Header("Attack damage")] 
    public int lightOne;
    public int lightTwo, lightThree;
    public int heavyOne, heavyTwo, heavyThree;
    public int special;

    [Header("Attack Sounds")] 
    public AudioClip lightMiss;
    public AudioClip lightHit, lightFinalHit;
    public AudioClip heavyMiss, heavyHit, heavyFinalHit, specialAtk1, specialAtk2;

    private List<Collider2D> colResults = new();
    private AudioSource source;

    private void Start()
    {
        source = GetComponent<AudioSource>();
    }

    public void Attack(AttackID id)
    {
        Collider2D dmgCol;
        int dmg;
        AudioClip clip;

        switch (id)
        {
            default:
                dmgCol = defaultCollider;
                dmg = lightOne;
                clip = lightMiss;
                break;
            case AttackID.LightOne:
                dmg = lightOne;
                dmgCol = lightThreeCollider;
                clip = lightMiss;
                break;
            case AttackID.LightTwo:
                dmg = lightTwo;
                dmgCol = defaultCollider;
                clip = lightMiss;
                break;
            case AttackID.LightThree:
                dmg = lightThree;
                dmgCol = lightThreeCollider;
                clip = lightMiss;
                break;
            case AttackID.HeavyOne:
                dmg = heavyOne;
                dmgCol = defaultCollider;
                clip = heavyMiss;
                break;
            case AttackID.HeavyTwo:
                dmg = heavyTwo;
                dmgCol = defaultCollider;
                clip = heavyMiss;
                break;
            case AttackID.HeavyThree:
                dmg = heavyThree;
                dmgCol = defaultCollider;
                clip = heavyMiss;
                break;
            case AttackID.Special:
                dmgCol = specialCollider;
                dmg = special;
                clip = heavyMiss;
                break;
        }

        Physics2D.OverlapCollider(dmgCol, colResults);
        

        foreach (var col in colResults)
        {
            if (col.TryGetComponent(out BossHealth health))
            {
                health.TakeDamage(dmg);

                if (id == AttackID.HeavyOne || id == AttackID.HeavyTwo)
                    clip = heavyHit;
                else if (id == AttackID.HeavyThree)
                    clip = heavyFinalHit;
                else if (id == AttackID.LightOne || id == AttackID.LightTwo)
                    clip = lightHit;
                else if (id == AttackID.LightThree)
                    clip = lightFinalHit;
                else if (id == AttackID.Special)
                {
                    AudioClip[] s = new[] { specialAtk1, specialAtk2};
                    clip = s[Random.Range(0, s.Length)];
                }
            }
        }

        source.PlayOneShot(clip);
    }
}
