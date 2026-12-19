using System;
using System.Collections;
using UnityEngine;

public class InterfacesStorage
{
}
public interface IBuyable
{
    public int GetBuyingPrice();
    public void OnAppearInShop(ShopItem_Controller shopItemController);
    public void OnEnablePurchase();
    public void OnDisablePurchase();
   
}
public interface IEncounter
{
    public IEnumerator OnEncounterEnter();
    public IEnumerator OnEncounterExit();

    public bool MeetsRequirementsToSpawn();
}
public interface ITooltip
{
    public string GetTooltipDescription();
    public string GetTooltipTitle();
    public Texture GetTooltipTexture();
    
}
public enum Intensity
{
    empty, low, mid, large
}
public enum TileState
{
    none, InShop, InBoard, FreePick
}
public enum Rarity
{
    none, Common, Rare, Legendary, Unique, Deprecated
}
public enum TileTags
{
    NoTag, Empty, Oca, Rat, Curse, Token,
    Plant, Food
}
public enum GenericSkills
{
   Fragile, Unmovable, FreeDiceRollOnLanded, Golden, DisabledDmg_temporal, DisabledLogic_temporal, Disposable
}
public enum TileSize
{
    Small, Medium, Big,Large
}
public enum TileMessageType
{
    Neutral, DealDamage, AddMultiplier, AddBaseDamage
}
