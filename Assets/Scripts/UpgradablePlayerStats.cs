using System.ComponentModel;

public enum UpgradablePlayerStats{
    moveSpeed,
    firerate,
    reloadSpeed,
    damage,
    health,
    heal,
    dodge,
    xpGain,
    luck,
    abilityCd,
    xpPickupRange,
    projectileCapacity,
    projectileRange,
    projectilePen        
}  
static class UpgradableStatsMethods
{
    public static UpgradablePlayerStats MatchToUpgradableStats(this string name)
    {
        name = name.ToLower().Replace(" ", "");

        switch(name)
        {
            case "damage":
                return UpgradablePlayerStats.damage;
            case "movespeed":
                return UpgradablePlayerStats.moveSpeed;
            case "firerate":
                return UpgradablePlayerStats.firerate;
            case "reloadspeed":
                return UpgradablePlayerStats.reloadSpeed;
            case "health":
                return UpgradablePlayerStats.health;
            case "heal":
                return UpgradablePlayerStats.heal;
            case "dodge":
                return UpgradablePlayerStats.dodge;
            case "xpgain":
                return UpgradablePlayerStats.xpGain;
            case "luck":
                return UpgradablePlayerStats.luck;
            case "abilitycd":
                return UpgradablePlayerStats.abilityCd;
            case "xppickuprange":
                return UpgradablePlayerStats.xpPickupRange;
            case "projectilecapacity":
                return UpgradablePlayerStats.projectileCapacity;
            case "projectilerange":
                return UpgradablePlayerStats.projectileRange;
            case "projectilepen":
                return UpgradablePlayerStats.projectilePen;
            default:
                throw new InvalidEnumArgumentException($"Enum argument {name} not found");
        }
    }
}
