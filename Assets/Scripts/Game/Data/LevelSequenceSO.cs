using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelSequence", menuName = "Level/Level Sequence")]
public class LevelSequenceSO : ScriptableObject
{
    [Header("Level Playlist")]
    [SerializeField] private List<LevelRoom> levelPrefabs = new List<LevelRoom>();

    [Header("Settings")]
    [SerializeField] private float intermissionDuration = 10f;

    [Header("End Scene")]
    [SerializeField] private SceneReference victoryScene;

    [Header("Default Loadout")]
    [SerializeField] private AttackSpell defaultPrimarySpell;
    [SerializeField] private AttackSpell defaultSecondarySpell;
    [SerializeField] private PassiveSpell defaultPassive1;
    [SerializeField] private PassiveSpell defaultPassive2;

    public IReadOnlyList<LevelRoom> LevelPrefabs => levelPrefabs;
    public float IntermissionDuration => intermissionDuration;
    public SceneReference VictoryScene => victoryScene;
    public AttackSpell DefaultPrimarySpell => defaultPrimarySpell;
    public AttackSpell DefaultSecondarySpell => defaultSecondarySpell;
    public PassiveSpell DefaultPassive1 => defaultPassive1;
    public PassiveSpell DefaultPassive2 => defaultPassive2;
}