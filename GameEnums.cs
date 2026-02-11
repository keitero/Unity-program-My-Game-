// GameEnums.cs

// Attack Element
public enum DamageType
{
    Physical,   // 物理
    Magical,    // 魔法
    Holy,       // 神圣 The damage ignors Armor and MagicResist
    Fire,       // 火
    Darkness,   // 暗
    Poison,     // 毒
    Electric,   // 电
    Siege       // 攻城 The damage to buildings
}

// Races
public enum UnitTag
{
    Human,          // 人类
    Machine,        // 器械
    Dragon,         // 龙
    Undead,         // 亡灵
    Religious,      // 宗教单位
    Archer,         // 弓兵
    Cavalry,        // 骑兵
    Building,       // 建筑物
    Hero,           // 英雄
    Basic           // 基础单位
}

// Passive Ability
public enum AbilityType
{
    // --- 移动类 (A) ---
    Agile,          // 灵敏 
    Swift,          // 迅捷
    Flying,         // 飞行
    Recon,          // 侦察
    Teleport,       // 传送
    
    // --- 种族特性类 (B) ---
    Group,          // 集团 The Units can group up
    EvilImmune,     // 邪恶免疫
    
    // --- 防御类 (C) ---
    Armor,          // 护甲 
    MagicResist,    // 魔抗
    PhysicalImmune, // 物理免疫
    MagicImmune,    // 魔法免疫
    Unstoppable,    // 霸体 Cannot be controlled or trapped
    Counter,        // 反击
    InfiniteCounter,// 无限反击
    RangedResist,   // 远程抵抗
    
    // --- 攻击类 (D) ---
    Pierce,         // 穿甲 Ignore Armor
    AOE,            // 范围伤害
    TrueStrike,     // 必中
    Stun,           // 击晕
    SiegeDamage,    // 攻城
    Sharp,          // 尖锐 
    Blast,          // 爆破/自爆
    Execution,      // 处决/死触
    
    // --- 部署类 (E) ---
    Heavy,          // 重型 
    Light,          // 轻型
    Elite,          // 精英 Can only have 1 at the field one time
    Sentinel        // 警戒 
}