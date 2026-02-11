using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewUnit", menuName = "Echoes/Unit Data")]
public class UnitDataSO : ScriptableObject
{
    [Header("基本信息 (Identity)")]
    public int unitID;              // 编号 
    public string unitName;         // 名称 
    public Sprite icon;             // 卡牌图标
    public Sprite unitSprite;       // 战场上的棋子图片
    
    [Header("部署信息 (Deployment)")]
    public int cost;                // 招募价格
    public int maxStackSize = 1;    // 堆叠上限 （集团）

    [Header("战斗数值 (Stats)")]
    public int maxHealth;           // 生命值
    public int attackDamage;        // 攻击力
    public int attackRange = 1;     // 射程 (1=近战)
    public DamageType damageType;   // 伤害类型 (物理/魔法)

    [Header("防御属性 (Defense)")]
    public int armor;               // 护甲
    public int magicResist;         // 魔抗

    [Header("词条百科 (Encyclopedia)")]
    // 这里直接调用你刚才写的 GameEnums
    public List<UnitTag> tags;           // 种族标签
    public List<AbilityType> abilities;  // 特殊能力

    [Header("描述 (Description)")]
    [TextArea(3, 10)] 
    public string description;
}
