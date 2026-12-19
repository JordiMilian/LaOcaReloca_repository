using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static StringTools;
[System.Serializable]
public abstract class TileInfo
{
     [HideInInspector] public string _configId;
    public float BaseDamage = 10;
    public string Title = "NO TITLE";
    public Color tileColor = Color.gray;
    public Rarity rarity = Rarity.none;
    public TileSize tileSize = TileSize.Medium;
    public int uniquePrice = 0; //IF rarity is Unique, use this value.
    public TileTags[] tileTags;
    public List<GenericSkills> genericSkills = new();
    [HideInInspector] public TileController _Controller;
    protected TileSharedVisuals tileMovement;
    [Space(5)]
    protected Board_Controller_simple BoardController;
    protected GameController_Simple GameController;
    public int StepsToCross = 1;
    [ShowInInspector, ReadOnly, MultiLineProperty(10)]

    public string DescriptionPreview => GetGenericSkillsText() + GetTooltipText();
    public void SetStepsToCross(int newSteps)
    {
        StepsToCross = newSteps; 
        restartRemainingSteps();
        if(newSteps == 1) { tileSize = TileSize.Medium; }
        else if(newSteps > 1) { tileSize = TileSize.Big; }
        else {  tileSize = TileSize.Small; }
        BoardController.UpdateStructData();
        BoardController.MoveTiles_ToTfData(true);
    }
    [HideInInspector] public int remainingSteps = 1;
    
    public void Initialize()
    {
        BoardController = Board_Controller_simple.Instance;
        GameController = GameController_Simple.Instance;
        tileMovement = _Controller.tileMovement;
    }
    #region VIRTUAL LOGIC
    public virtual IEnumerator OnPlayerStepped()
    {
        yield return GameController.OnCrossed_CardEffects.C_ActivateEffects(_Controller);

        if (!genericSkills.Contains(GenericSkills.DisabledDmg_temporal)) { _Controller.DamagesToDeal.Add(_Controller.GetModifiedBaseDamage()); }
        _Controller.DamagesToDeal.Reverse();        
    }
    public virtual IEnumerator OnPlayerLanded()
    {
        if (genericSkills.Contains(GenericSkills.FreeDiceRollOnLanded)) { GameController.SetRemainingRolls(GameController.RollsRemaining +1); }
        yield break;

    }
    public virtual IEnumerator OnTileFinished() //Triggered just before stepping out of a tile or after landing. 
    {
        yield return _Controller.C_DealAllDamageToDeal();

        if(genericSkills.Contains(GenericSkills.Golden))
        {
            GameController.AddMoney(1);
        }
        if (genericSkills.Contains(GenericSkills.Fragile) || genericSkills.Contains(GenericSkills.Disposable))
        {
            yield return BoardController.C_RemoveTile(_Controller.indexInBoard);
        }
    }
    public virtual void OnSteppedOut()
    {
        restartRemainingSteps();
    }
    void restartRemainingSteps()
    {
        if (genericSkills.Contains(GenericSkills.Disposable)) { remainingSteps = 0; }
        else { remainingSteps = StepsToCross; }
    }
    public virtual IEnumerator OnPlacedInBoard() { restartRemainingSteps(); EnableExtraLogic(); yield break; }
    public virtual IEnumerator OnRemovedFromBoard() { DisableExtraLogic(); yield break; }
    public virtual void EnableExtraLogic() { }
    public virtual void DisableExtraLogic() { }
    #endregion
    #region TOOLTIP TEXT
    public virtual string GetGenericSkillsText()
    {
        List<string> skillStrings = new();

        string stepsString = "";
        if (StepsToCross == 0 && !genericSkills.Contains(GenericSkills.Disposable)) { stepsString = "Free step"; }
        else if (StepsToCross > 1) { stepsString = $"{StepsToCross} steps"; }
        if(stepsString.Length > 0) { skillStrings.Add(CustomSkill(stepsString)); }
        
        foreach (GenericSkills skill in genericSkills) { skillStrings.Add(CustomSkill(skill.ToString())); }

        string finalString = "";
        for (int i = 0; i < skillStrings.Count; i++)
        {
            finalString += skillStrings[i];
            if (i < skillStrings.Count - 1) { finalString += ", "; }
        }
        if (skillStrings.Count > 0) { finalString += "\n"; }

        return finalString;
    }
    public virtual string GetTooltipText() 
    {
        return "";
    }
    #region TOOLTIP INTRO
    protected const string OnCrossed = "<b>- ON CROSSED:</b>";
    protected const string OnLanded = "<b>- ON LANDED:</b>";
    protected const string OnRolledDice = "<b>- ON ROLLED DICES:</b>";
    protected const string OnReachedEnd = "<b>- ON REACHED END TILE:</b>";
    protected const string OnReached = "<b>- ON REACHED:</b>";
    protected const string OnAddedDamage = "<b>- ON ADDED DAMAGE TO THIS TILE:</b>";
    protected const string OnAddedNewTileToBoard = "<b>- ON ADDED NEW TILE TO BOARD:</b>";
    protected const string OnEnterInBoard = "<b>- ON ENTER BOARD:</b>";
    protected string OnLandedOnTag(TileTags tag) { return $"<b>- ON LANDED ON AN {tag.ToString().ToUpper()} TILE:</b>"; }
    protected string OnCrossedOnTag(TileTags tag) { return $"<b>- ON CROSSED A {tag.ToString().ToUpper()} TILE:</b>"; }
    #endregion
    #endregion
    #region DAMAGE MODIFIERS 
    //Separated the logic of modifying in case we want to Override the logic and not the visuals
    //DO NOT CALL THESE FROM THE TILE LOGIC, THIS IS FOR OVERRIDING ONLY (Look at Tile_Creatine for a good examples)
    //IF YOU WANT TO MULTIPLY DAMAGE CALL IT FROM Tile.MultiplyBaseDamage()
    public virtual float IncreaseBaseDamage(float addedDamage)
    {
        _Controller.SetBaseDamage(BaseDamage + addedDamage);
        return addedDamage;
    }
    public virtual float RemoveBaseDamage(float removedDamage)
    {
        if (removedDamage > BaseDamage)
        {
            removedDamage = BaseDamage;
        }
        _Controller.SetBaseDamage(BaseDamage - removedDamage);
        return removedDamage;
    }
    public virtual void MultiplyBaseDamage(float mult)
    {
        _Controller.SetBaseDamage(BaseDamage * mult);
    }
    #endregion
    #region COPYING
    

    protected TileInfo CopyBaseStatsIntoOther(TileInfo otherState)
    {
        otherState._configId = _configId;
        otherState.BaseDamage = BaseDamage;
        otherState.Title = Title;
        otherState.tileColor = tileColor;
        //otherState.tileTexture = tileTexture;
        otherState.rarity = rarity;
        otherState.tileSize = tileSize;
        otherState.uniquePrice = uniquePrice;
        otherState.tileTags = tileTags;
        otherState.genericSkills = genericSkills;
        otherState.StepsToCross = StepsToCross;
        otherState.genericSkills = new();
        otherState.genericSkills.AddRange(genericSkills);
        List<TileTags> tags = new List<TileTags>();
        tags.AddRange(tileTags);
        otherState.tileTags = tags.ToArray();
        return otherState;
    }
    
    public virtual TileInfo GetCopy()
    {
        TileInfo newInfo = (TileInfo)Activator.CreateInstance(GetType());
        CopyBaseStatsIntoOther(newInfo);
        
        return newInfo;
    }
    
    #endregion

    public bool AddGenericSkill(GenericSkills skill)
    {
        if (genericSkills.Contains(skill)) { return false; }

        genericSkills.Add(skill);
        return true;
        
    }
    public bool RemoveGenericSkill(GenericSkills skill)
    {
        bool returner = genericSkills.Contains(skill);
        while (genericSkills.Contains(skill))
        {
            genericSkills.Remove(skill);
        }
        return returner;
    }
    //TO DO, PERMANENTLY DISABLED
    public void DisableTile(bool logic, bool dmg, bool temporal = true)
    {
        if (logic)
        {
            if (AddGenericSkill(GenericSkills.DisabledLogic_temporal))
            {
                DisableExtraLogic();
            }
        }
        if(dmg)
        {
            AddGenericSkill(GenericSkills.DisabledDmg_temporal);
        }
        _Controller.UpdateTileDisabledState();

    }
    public void EnableTile(bool logic, bool dmg)
    {
        if (logic)
        {
            if (RemoveGenericSkill(GenericSkills.DisabledLogic_temporal))
            {
                EnableExtraLogic();
            }
        }
        if (dmg) 
        {
            RemoveGenericSkill(GenericSkills.DisabledDmg_temporal);
        }
        _Controller.UpdateTileDisabledState();

    }
}
